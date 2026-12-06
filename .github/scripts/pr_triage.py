"""Metadata-only review queue. Never approves, merges, dismisses or closes anything."""
import argparse
import hashlib
import json
import os
import re
import time
import urllib.error
import urllib.parse
import urllib.request

LEAD = 'Trug-Kin'
STATES = ('pr:needs-review', 'pr:changes-requested', 'pr:ready-for-merge',
          'pr:waiting-dependency', 'pr:blocked')
COLORS = ('1d76db', 'd93f0b', '0e8a16', 'fbca04', 'b60205')
MARKER = '<!-- conroi-pr-triage:v1 -->'


class APIError(RuntimeError):
    pass


class API:
    def __init__(self, repo, token, sleep=time.sleep, opener=urllib.request.urlopen):
        if not re.fullmatch(r'[\w.-]+/[\w.-]+', repo):
            raise ValueError('Invalid repository')
        self.repo, self.token, self.sleep, self.opener = repo, token, sleep, opener

    def call(self, method, path, payload=None, graphql=False):
        prefix = 'https://api.github.com' if graphql else 'https://api.github.com/repos/' + self.repo
        if not path.startswith('/') or path.startswith('//'):
            raise ValueError('API path must be local')
        request = urllib.request.Request(prefix + path, method=method,
            data=None if payload is None else json.dumps(payload).encode(),
            headers={'Authorization': 'Bearer ' + self.token, 'Accept': 'application/vnd.github+json',
                     'X-GitHub-Api-Version': '2022-11-28', 'Content-Type': 'application/json',
                     'User-Agent': 'ConRoi-PR-Triage'})
        for attempt in range(3):
            try:
                with self.opener(request, timeout=30) as response:
                    raw = response.read()
                    return json.loads(raw) if raw else None
            except urllib.error.HTTPError as exc:
                limited = exc.code == 429 or (exc.code == 403 and
                    (exc.headers.get('X-RateLimit-Remaining') == '0' or exc.headers.get('Retry-After')))
                if not (limited or exc.code >= 500) or attempt == 2:
                    required = exc.headers.get('X-Accepted-GitHub-Permissions', '')
                    detail = '; endpoint permissions: ' + required if re.fullmatch(r'[\w=;,: -]{1,400}', required) else ''
                    raise APIError('GitHub HTTP ' + str(exc.code) + ' at ' + path.split('?')[0] + detail) from None
                delay = max(2 ** attempt, int(exc.headers.get('Retry-After', '0')))
                if delay > 30:
                    raise APIError('Rate limited; defer to next reconciliation') from None
                self.sleep(delay)
            except (urllib.error.URLError, TimeoutError, json.JSONDecodeError):
                if attempt == 2:
                    raise APIError('GitHub unavailable or invalid response at ' + path.split('?')[0]) from None
                self.sleep(2 ** attempt)

    def pages(self, path, key=None):
        result = []
        for page in range(1, 101):
            value = self.call('GET', path + ('&' if '?' in path else '?') +
                              'per_page=100&page=' + str(page))
            rows = value[key] if key else value
            if not isinstance(rows, list):
                raise APIError('Invalid pagination response')
            result.extend(rows)
            if len(rows) < 100:
                return result
        raise APIError('Pagination limit reached; incomplete metadata')

    def conversations(self, number):
        owner, name = self.repo.split('/')
        result, cursor, decision = [], None, None
        query = '''query($owner:String!,$name:String!,$number:Int!,$cursor:String){
          repository(owner:$owner,name:$name){pullRequest(number:$number){reviewDecision
            reviewThreads(first:100,after:$cursor){nodes{isResolved}
              pageInfo{hasNextPage endCursor}}}}}'''
        for _ in range(100):
            value = self.call('POST', '/graphql', {'query': query, 'variables': {
                'owner': owner, 'name': name, 'number': number, 'cursor': cursor}}, graphql=True)
            if value.get('errors'):
                raise APIError('Review conversation metadata unavailable')
            pr = value['data']['repository']['pullRequest']
            if pr is None:
                raise APIError('PR unavailable')
            decision = pr['reviewDecision']
            block = pr['reviewThreads']
            result.extend(block['nodes'])
            if not block['pageInfo']['hasNextPage']:
                return result, decision
            cursor = block['pageInfo']['endCursor']
        raise APIError('Conversation pagination incomplete')


def latest_reviews(reviews):
    latest = {}
    for review in sorted(reviews, key=lambda r: (r.get('submitted_at') or '', r['id'])):
        if review['state'] in ('APPROVED', 'CHANGES_REQUESTED', 'DISMISSED'):
            latest[review['user']['login'].casefold()] = review
    return list(latest.values())


def accepted(pr, reviews, comments):
    """A body checkbox, author assertion or Actions success is never acceptance."""
    pattern = re.compile(r'<!--\s*pr-triage:(accepted|acceptance-revoked)\s+sha=' +
                         re.escape(pr['head']['sha']) + r'\s*-->')
    proof = []
    for item in reviews + comments:
        if item['user']['login'].casefold() != LEAD.casefold():
            continue
        if item.get('state') == 'DISMISSED':
            continue
        for match in pattern.finditer(item.get('body') or ''):
            proof.append((item.get('updated_at') or item.get('submitted_at') or
                          item.get('created_at') or '', item['id'], match.group(1)))
    return bool(proof and sorted(proof)[-1][2] == 'accepted')


def required_checks(rules, runs, statuses, head):
    required = {}
    strict = False
    for rule in rules:
        if rule['type'] == 'required_status_checks':
            p = rule['parameters']
            strict |= p.get('strict_required_status_checks_policy', False)
            for c in p['required_status_checks']:
                required[(c['context'], c.get('integration_id'))] = c
    if not required or not any(name == 'Lightweight checks' for name, app in required):
        return 'unknown', strict, ['Required Lightweight rules not confirmed']
    result, reasons = [], []
    for name, app in required:
        candidates = [c for c in runs if c['name'] == name and c.get('head_sha') == head and
                      (app in (None, -1) or c.get('app', {}).get('id') == app)]
        if candidates:
            latest = max(candidates, key=lambda c: c['id'])
            if latest['status'] != 'completed':
                state = 'pending'
            elif latest['conclusion'] == 'success':
                state = 'pass'
            elif latest['conclusion'] in ('failure', 'timed_out', 'action_required', 'startup_failure'):
                state = 'fail'
            else:
                state = 'pending'  # cancelled/skipped/neutral do not prove required PASS
        elif app in (None, -1):
            matches = [s for s in statuses if s['context'] == name]
            latest = max(matches, key=lambda s: s['id']) if matches else None
            state = ('pass' if latest['state'] == 'success' else
                     'fail' if latest['state'] in ('failure', 'error') else 'pending') if latest else 'pending'
        else:
            state = 'pending'
        result.append(state)
        reasons.append(name + ': ' + state)
    return ('fail' if 'fail' in result else 'pending' if 'pending' in result else 'pass'), strict, reasons


def dependency_spec(body):
    """Only declared metadata and explicitly named hard dependencies; never title inference."""
    blocks = re.findall(r'<!--\s*pr-triage\s+(\{.*?\})\s*-->', body or '', re.S)
    if blocks:
        if len(blocks) != 1:
            return [], 'Multiple dependency declarations'
        try:
            value = json.loads(blocks[0])
            deps = value['dependencies']
            if not isinstance(deps, list) or len(deps) > 30:
                raise ValueError()
            for d in deps:
                if set(d) != {'kind', 'number'} or d['kind'] not in ('issue', 'pr') or \
                   type(d['number']) is not int or not 0 < d['number'] < 10000000:
                    raise ValueError()
            return deps, None
        except (ValueError, TypeError, KeyError):
            return [], 'Invalid dependency declaration'
    deps = []
    for line in (body or '').splitlines():
        clean = line.replace('*', '').replace('`', '')
        if re.search(r'(?i)hard dependency|depends on:', clean):
            if re.search(r'(?i)không có|none\b', clean):
                continue
            ids = re.findall(r'(?<!\w)#(\d+)\b', clean)
            if not ids:
                return [], 'Hard dependency declared without a resolvable number'
            deps.extend({'kind': 'issue', 'number': int(n)} for n in ids)
    return [dict(t) for t in sorted({tuple(sorted(d.items())) for d in deps})], None


class Collector:
    def __init__(self, api):
        self.api = api

    def dependencies(self, pr):
        body = pr.get('body') or ''
        deps, error = dependency_spec(body)
        # Read the official Issue dependency declaration as well as the PR description.
        related = sorted(set(int(n) for n in re.findall(
            r'(?im)^\s*(?:related to|closes|fixes|resolves)\s+#(\d+)\b', body)))
        if len(related) > 30:
            return 'unknown', ['Too many related Issues'], []
        for n in related:
            issue = self.api.call('GET', '/issues/' + str(n))
            if 'pull_request' in issue:
                continue
            more, err = dependency_spec(issue.get('body'))
            deps.extend(more)
            error = error or err
        if error:
            return 'unknown', [error], deps
        deps = [dict(t) for t in sorted({tuple(sorted(d.items())) for d in deps})]
        reasons, evidence = [], []
        for dep in deps:
            n = dep['number']
            item = self.api.call('GET', '/issues/' + str(n))
            if 'pull_request' in item:
                target = self.api.call('GET', '/pulls/' + str(n))
                reviews = self.api.pages('/pulls/' + str(n) + '/reviews')
                comments = self.api.pages('/issues/' + str(n) + '/comments')
                done = bool(target.get('merged') and accepted(target, reviews, comments))
            else:
                done = item['state'] == 'closed' and item.get('state_reason') == 'completed' and \
                    (item.get('closed_by') or {}).get('login', '').casefold() == LEAD.casefold()
            evidence.append({'kind': dep['kind'], 'number': n, 'accepted': done,
                             'updated_at': item.get('updated_at'), 'state': item['state']})
            if not done:
                reasons.append('Dependency #' + str(n) + ' has no completed acceptance')
        return ('waiting' if reasons else 'met'), reasons, evidence

    def snapshot(self, number):
        pr = self.api.call('GET', '/pulls/' + str(number))
        if pr['state'] != 'open':
            return {'pr': pr}
        reviews = self.api.pages('/pulls/' + str(number) + '/reviews')
        comments = self.api.pages('/issues/' + str(number) + '/comments')
        # Ignore the bot's managed status comment in acceptance/race fingerprints.
        comments = [c for c in comments if not (c['user']['login'] == 'github-actions[bot]' and
                                                (c.get('body') or '').startswith(MARKER))]
        threads, decision = self.api.conversations(number)
        sha, base = pr['head']['sha'], pr['base']['sha']
        rules = self.api.call('GET', '/rules/branches/' + urllib.parse.quote(pr['base']['ref'], safe=''))
        runs = self.api.pages('/commits/' + sha + '/check-runs', 'check_runs')
        statuses = self.api.pages('/commits/' + sha + '/statuses')
        check, strict, check_reasons = required_checks(rules, runs, statuses, sha)
        compare = self.api.call('GET', '/compare/' + base + '...' + sha)
        dep, dep_reasons, evidence = self.dependencies(pr)
        draft_reasons = []
        if pr['draft']:
            # Preserve a declared soft waiting gate as information, never convert it
            # into a new hard dependency for non-Draft integration.
            soft = set()
            for line in (pr.get('body') or '').splitlines():
                if re.search(r'(?i)soft dependency', line) and re.search(r'(?i)chờ|chưa|waiting', line):
                    soft.update(int(n) for n in re.findall(r'#(\d+)\b', line))
            if len(soft) > 30:
                raise APIError('Too many soft dependency references')
            for n in sorted(soft):
                issue = self.api.call('GET', '/issues/' + str(n))
                done = issue['state'] == 'closed' and issue.get('state_reason') == 'completed' and \
                    (issue.get('closed_by') or {}).get('login', '').casefold() == LEAD.casefold()
                evidence.append({'kind': 'soft-issue', 'number': n, 'accepted': done,
                                 'updated_at': issue.get('updated_at'), 'state': issue['state']})
                draft_reasons.append('Draft soft wait #' + str(n) + (': accepted; owner decides Ready' if done else ': acceptance not confirmed'))
        return {'pr': pr, 'reviews': reviews, 'comments': comments, 'threads': threads,
                'review_decision': decision, 'checks': check, 'check_reasons': check_reasons,
                'strict': strict, 'base_integrated': compare['status'] in ('ahead', 'identical'),
                'dependency': dep, 'dependency_reasons': dep_reasons, 'dependency_evidence': evidence,
                'draft_reasons': draft_reasons,
                'check_runs': runs, 'statuses': statuses}


def classify(s):
    pr = s['pr']
    if pr['state'] != 'open':
        return None, ['Closed/merged; excluded from Open queue']
    if pr.get('mergeable') is False or pr.get('mergeable_state') == 'dirty':
        return 'pr:blocked', ['Merge conflict; original reviews preserved']
    if s['checks'] == 'fail':
        return 'pr:blocked', s['check_reasons']
    if pr['draft']:
        return 'pr:waiting-dependency', (s.get('draft_reasons') or ['Draft: not in review queue; still in development']) + s['dependency_reasons']
    if s['dependency'] != 'met':
        return 'pr:waiting-dependency', s['dependency_reasons'] or ['Dependency is being verified']
    reviews = latest_reviews(s['reviews'])
    requests = [r for r in reviews if r['state'] == 'CHANGES_REQUESTED']
    if any(r.get('commit_id') == pr['head']['sha'] for r in requests):
        return 'pr:changes-requested', ['Request changes at current HEAD; do not repeat review']
    if requests:
        return 'pr:needs-review', ['HEAD changed after request changes; fixes NOT automatically accepted']
    approved = any(r['state'] == 'APPROVED' and r['user']['login'].casefold() == LEAD.casefold()
                   and r.get('commit_id') == pr['head']['sha'] for r in reviews)
    proof = accepted(pr, s['reviews'], s['comments'])
    reasons = []
    if s['checks'] != 'pass':
        reasons.append('Required checks pending/unknown; verifying, not FAIL')
    if pr.get('mergeable') is not True or pr.get('mergeable_state') != 'clean':
        reasons.append('Mergeability not confirmed; retry reconciliation')
    if s['strict'] and not s['base_integrated']:
        reasons.append('Latest base must be integrated before ready')
    if any(not t['isResolved'] for t in s['threads']):
        reasons.append('Unresolved review conversations')
    if not approved or s['review_decision'] != 'APPROVED':
        reasons.append('No effective Technical Lead approval at exact HEAD')
    if not proof:
        reasons.append('No Technical Lead acceptance proof for exact HEAD')
    return ('pr:needs-review', reasons) if reasons else ('pr:ready-for-merge', ['Technical Lead acceptance and technical gates confirmed; manual merge only'])


def fingerprint(s):
    value = json.loads(json.dumps(s))
    # Label/comment updates can change updated_at, but must not hide a new review or HEAD.
    value['pr'].pop('updated_at', None)
    value['pr']['labels'] = [x for x in value['pr'].get('labels', []) if x['name'] not in STATES]
    return hashlib.sha256(json.dumps(value, sort_keys=True).encode()).hexdigest()


def label_plan(current, wanted):
    if wanted is None:
        return [], []
    return ([wanted] if wanted not in current else []), sorted((set(current) & set(STATES)) - {wanted})


def event_numbers(event, api):
    """Event data selects numeric PRs only; it never supplies code or shell text."""
    if event.get('issue', {}).get('pull_request'):
        return [int(event['issue']['number'])]
    run = event.get('workflow_run', {})
    numbers = [p['number'] for p in run.get('pull_requests', [])
               if type(p.get('number')) is int and p['number'] > 0]
    sha = run.get('head_sha', '')
    if not numbers and re.fullmatch(r'[0-9a-f]{40}', sha):
        numbers = [p['number'] for p in api.pages('/commits/' + sha + '/pulls')
                   if p['state'] == 'open']
    return sorted(set(numbers))


def reconcile(api, collector, number, apply=False, notify=False):
    wrote = False
    for attempt in range(3):
        snap = collector.snapshot(number)
        wanted, reasons = classify(snap)
        pr = snap['pr']
        current = [x['name'] for x in pr.get('labels', [])]
        add, remove = label_plan(current, wanted)
        report = {'number': number, 'head': pr['head']['sha'], 'state': wanted,
                  'reasons': reasons, 'add': add, 'remove': remove}
        if not apply or wanted is None:
            return report
        fresh = collector.snapshot(number)
        if fingerprint(snap) != fingerprint(fresh):
            continue
        # Re-read labels to preserve unrelated business labels changed concurrently.
        current = [x['name'] for x in fresh['pr'].get('labels', [])]
        add, remove = label_plan(current, wanted)
        if add:
            api.call('POST', '/issues/' + str(number) + '/labels', {'labels': add})
            wrote = True
        for label in remove:
            api.call('DELETE', '/issues/' + str(number) + '/labels/' + urllib.parse.quote(label, safe=''))
        after = collector.snapshot(number)
        if fingerprint(fresh) != fingerprint(after):
            continue
        if notify:
            update_comment(api, number, report, after)
        return report
    if wrote:
        invalidate_ready(api, {'number': number})
    raise APIError('PR #' + str(number) + ' changed during reconciliation; defer, do not claim ready')


def invalidate_ready(api, pr):
    """Fail-safe downgrade after an incomplete verification, never a false checks FAIL."""
    current = api.call('GET', '/pulls/' + str(pr['number']))
    labels = [x['name'] for x in current.get('labels', [])]
    if current['state'] != 'open' or 'pr:ready-for-merge' not in labels:
        return
    wanted = 'pr:waiting-dependency' if current['draft'] else 'pr:needs-review'
    add, remove = label_plan(labels, wanted)
    if add:
        api.call('POST', '/issues/' + str(pr['number']) + '/labels', {'labels': add})
    for label in remove:
        api.call('DELETE', '/issues/' + str(pr['number']) + '/labels/' + urllib.parse.quote(label, safe=''))


def update_comment(api, number, report, snap):
    # One managed comment, changed only when HEAD/classification/reasons change.
    # No mentions; use GitHub's normal PR/review subscriptions, not scheduled pings.
    body = MARKER + '\n' + report['state'] + '\nHEAD: `' + report['head'] + '`\n\n' + \
        '\n'.join('- ' + r for r in report['reasons']) + \
        '\n\nMetadata triage only; not content/Unity acceptance. Trug-Kin decides review and merge.'
    comments = api.pages('/issues/' + str(number) + '/comments')
    managed = [c for c in comments if c['user']['login'] == 'github-actions[bot]' and
               (c.get('body') or '').startswith(MARKER)]
    if managed:
        item = min(managed, key=lambda c: c['id'])
        if item['body'] != body:
            api.call('PATCH', '/issues/comments/' + str(item['id']), {'body': body})
    else:
        api.call('POST', '/issues/' + str(number) + '/comments', {'body': body})


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--apply', action='store_true')
    parser.add_argument('--notify', action='store_true', help='Maintain one bot comment, never mentions')
    parser.add_argument('--repo', default=os.environ.get('GITHUB_REPOSITORY', 'Trug-Kin/Game'))
    parser.add_argument('--number', type=int)
    parser.add_argument('--output')
    args = parser.parse_args()
    api = API(args.repo, os.environ['GITHUB_TOKEN'])
    # No contents:write, PAT, local database or downloaded PR artifacts.
    numbers = [args.number] if args.number else []
    if not numbers and os.environ.get('GITHUB_EVENT_NAME') in ('workflow_run', 'issue_comment'):
        with open(os.environ['GITHUB_EVENT_PATH'], encoding='utf-8') as file:
            numbers = event_numbers(json.load(file), api)
    prs = [api.call('GET', '/pulls/' + str(n)) for n in numbers] if numbers else api.pages('/pulls?state=open')
    if args.apply:
        labels = {x['name'] for x in api.pages('/labels')}
        for name, color in zip(STATES, COLORS):
            if name not in labels:
                api.call('POST', '/labels', {'name': name, 'color': color,
                         'description': 'PR review queue only; metadata, never acceptance'})
    reports, errors = [], []
    collector = Collector(api)
    for pr in prs:
        try:
            report = reconcile(api, collector, pr['number'], args.apply, args.notify)
            reports.append(report)
            print(json.dumps(report, ensure_ascii=False))
        except (APIError, KeyError, TypeError, ValueError) as exc:
            errors.append({'number': pr['number'], 'error': str(exc)})
            print('PR reconciliation incomplete for #' + str(pr['number']) + '; no readiness asserted')
            print('Metadata diagnostic: ' + type(exc).__name__ + ': ' + str(exc), flush=True)
            if args.apply:
                try:
                    invalidate_ready(api, pr)
                except (APIError, KeyError, TypeError, ValueError):
                    print('Could not invalidate cached label; live verification mandatory, retry later')
    value = {'mode': 'apply' if args.apply else 'dry-run', 'reports': reports, 'errors': errors}
    if args.output:
        with open(args.output, 'w', encoding='utf-8') as file:
            json.dump(value, file, ensure_ascii=False, indent=2)
    summary = os.environ.get('GITHUB_STEP_SUMMARY')
    if summary:
        with open(summary, 'a', encoding='utf-8') as file:
            file.write('## PR triage — ' + value['mode'] + '\n\nPR | Queue | Reason\n---|---|---\n')
            for row in reports:
                # Summary contains only fixed classifier text and numeric IDs, no PR title/body.
                file.write('#' + str(row['number']) + ' | ' + str(row['state']) + ' | ' +
                           '; '.join(row['reasons']).replace('|', '/') + '\n')
            file.write('\nMetadata errors: ' + str(len(errors)) + '. No automatic approvals/merges/Issue closures.\n')
            for error in errors:
                file.write('\n- #' + str(error['number']) + ': ' +
                           error['error'].replace('\n', ' ').replace('|', '/') + '\n')
    return 1 if errors else 0


if __name__ == '__main__':
    raise SystemExit(main())
