"""Isolated fixtures only: never connect to GitHub or create test PRs."""
import copy
import io
import json
import unittest
import urllib.error
from unittest.mock import Mock, patch
from contextlib import redirect_stdout

import pr_triage as t

SHA = 'a' * 40
OLD = 'b' * 40


def review(state='APPROVED', sha=SHA, who=t.LEAD, ident=1):
    return {'id': ident, 'state': state, 'commit_id': sha, 'user': {'login': who},
            'submitted_at': '2026-12-06T00:00:00Z', 'body': ''}


def fixture():
    return {'pr': {'number': 1, 'state': 'open', 'draft': False,
            'head': {'sha': SHA}, 'base': {'sha': OLD, 'ref': 'main'},
            'mergeable': True, 'mergeable_state': 'clean', 'labels': [], 'body': ''},
            'reviews': [], 'comments': [], 'threads': [], 'review_decision': 'REVIEW_REQUIRED',
            'checks': 'pass', 'check_reasons': ['Lightweight checks: pass'],
            'strict': True, 'base_integrated': True, 'dependency': 'met',
            'dependency_reasons': [], 'dependency_evidence': [], 'check_runs': [], 'statuses': []}


def ready():
    s = fixture()
    s['reviews'] = [review()]
    s['review_decision'] = 'APPROVED'
    s['comments'] = [{'id': 10, 'user': {'login': t.LEAD},
        'body': '<!-- pr-triage:accepted sha=' + SHA + ' -->', 'updated_at': '2026-12-06'}]
    return s


class Classification(unittest.TestCase):
    def check(self, s, expected):
        self.assertEqual(t.classify(s)[0], 'pr:' + expected)

    def test_01_new_pr(self):
        self.check(fixture(), 'needs-review')

    def test_02_request_changes(self):
        s = fixture(); s['reviews'] = [review('CHANGES_REQUESTED')]
        self.check(s, 'changes-requested')

    def test_03_same_head_no_repeated_review(self):
        s = fixture(); s['reviews'] = [review('CHANGES_REQUESTED'), review('COMMENTED', ident=2)]
        self.check(s, 'changes-requested')

    def test_04_new_fix_head(self):
        s = fixture(); s['reviews'] = [review('CHANGES_REQUESTED', OLD)]
        self.check(s, 'needs-review')
        self.assertEqual(s['reviews'][0]['state'], 'CHANGES_REQUESTED')

    def test_05_merge_main_is_not_finding_acceptance(self):
        s = fixture(); s['reviews'] = [review('CHANGES_REQUESTED', OLD)]
        s['pr']['body'] = 'Only merged main, no finding fixes'
        self.check(s, 'needs-review')

    def test_06_approval_exact_head_and_acceptance(self):
        self.check(ready(), 'ready-for-merge')

    def test_07_stale_approval(self):
        s = ready(); s['reviews'][0]['commit_id'] = OLD
        self.check(s, 'needs-review')

    def test_08_dismissed_approval(self):
        s = ready(); s['reviews'].append(review('DISMISSED', ident=2))
        self.check(s, 'needs-review')

    def test_09_wrong_reviewer(self):
        s = ready(); s['reviews'][0]['user']['login'] = 'MeDoon33'
        self.check(s, 'needs-review')

    def test_10_checks_fail(self):
        s = ready(); s['checks'] = 'fail'
        self.check(s, 'blocked')

    def test_11_checks_pending(self):
        s = ready(); s['checks'] = 'pending'
        self.check(s, 'needs-review')

    def test_12_checks_pass_after_failure(self):
        s = ready(); s['checks'] = 'fail'; self.check(s, 'blocked')
        s['checks'] = 'pass'; self.check(s, 'ready-for-merge')

    def test_13_conflict(self):
        s = ready(); s['pr']['mergeable'] = False
        self.check(s, 'blocked')

    def test_14_mergeability_unknown(self):
        s = ready(); s['pr']['mergeable'] = None; s['pr']['mergeable_state'] = 'unknown'
        self.check(s, 'needs-review')
        for state in ('blocked', 'unstable', 'behind'):
            s = ready(); s['pr']['mergeable_state'] = state
            self.check(s, 'needs-review')

    def test_15_draft_in_progress_never_review_queue(self):
        s = ready(); s['pr']['draft'] = True
        self.check(s, 'waiting-dependency')

    def test_16_waiting_dependency(self):
        s = ready(); s['dependency'] = 'waiting'; s['dependency_reasons'] = ['Dependency #95 not accepted']
        self.check(s, 'waiting-dependency')

    def test_17_dependency_released_does_not_approve_or_undraft(self):
        s = fixture(); s['dependency'] = 'met'
        self.check(s, 'needs-review')
        s['pr']['draft'] = True; self.check(s, 'waiting-dependency')

    def test_18_closed_and_merged_excluded(self):
        for merged in (False, True):
            s = ready(); s['pr'].update(state='closed', merged=merged)
            self.assertIsNone(t.classify(s)[0])
            self.assertEqual(t.label_plan([], None), ([], []))

    def test_21_shell_metadata_is_only_data(self):
        s = fixture(); s['pr']['body'] = '$(touch /tmp/pwn); `echo SECRET` <script>\n'
        s['pr']['title'] = '; rm -rf / #95'
        self.check(s, 'needs-review')
        self.assertEqual(t.dependency_spec(s['pr']['body']), ([], None))

    def test_23_unlabelled_pr(self):
        self.assertEqual(t.label_plan(['ui-ux'], 'pr:needs-review'), (['pr:needs-review'], []))

    def test_24_no_acceptance_no_ready(self):
        s = ready(); s['comments'] = []; self.check(s, 'needs-review')
        s['pr']['body'] = '<!-- pr-triage:accepted sha=' + SHA + ' -->'
        self.check(s, 'needs-review')

    def test_25_forged_or_old_acceptance(self):
        s = ready(); s['comments'][0]['user']['login'] = 'anvodangiu'
        self.check(s, 'needs-review')
        s = ready(); s['comments'][0]['body'] = s['comments'][0]['body'].replace(SHA, OLD)
        self.check(s, 'needs-review')

    def test_26_conversations_and_base(self):
        s = ready(); s['threads'] = [{'isResolved': False}]; self.check(s, 'needs-review')
        s = ready(); s['base_integrated'] = False; self.check(s, 'needs-review')

    def test_27_unknown_dependency_fails_safe(self):
        s = ready(); s['dependency'] = 'unknown'; self.check(s, 'waiting-dependency')

    def test_28_acceptance_revocation(self):
        s = ready(); s['comments'].append({'id': 11, 'user': {'login': t.LEAD},
            'body': '<!-- pr-triage:acceptance-revoked sha=' + SHA + ' -->', 'updated_at': '2026-12-07'})
        self.check(s, 'needs-review')


class SideEffects(unittest.TestCase):
    def test_38_incomplete_verification_downgrades_old_ready(self):
        api = Mock(); s = ready(); s['pr']['labels'] = [{'name': 'pr:ready-for-merge'}, {'name': 'ui-ux'}]
        api.call.return_value = s['pr']
        t.invalidate_ready(api, s['pr'])
        self.assertEqual(api.call.call_args_list[1].args[2]['labels'], ['pr:needs-review'])
        self.assertTrue(api.call.call_args_list[2].args[1].endswith('pr%3Aready-for-merge'))

    def test_37_event_scope_uses_only_numeric_pr_metadata(self):
        api = Mock()
        self.assertEqual(t.event_numbers({'workflow_run': {'pull_requests': [{'number': 3}, {'number': '$(touch bad)'}]}}, api), [3])
        api.pages.assert_not_called()
        self.assertEqual(t.event_numbers({'issue': {'number': 4, 'pull_request': { 'url': 'ignored' }}}, api), [4])

    def test_19_idempotent_labels_and_comment(self):
        s = fixture(); s['pr']['labels'] = [{'name': 'ui-ux'}, {'name': 'pr:needs-review'}]
        api = Mock(); collector = Mock(); collector.snapshot.return_value = s
        t.reconcile(api, collector, 1, apply=True)
        api.call.assert_not_called()
        report = {'state': 'pr:needs-review', 'head': SHA, 'reasons': ['No acceptance']}
        api.pages.return_value = []
        t.update_comment(api, 1, report, s)
        body = api.call.call_args.args[2]['body']
        api.reset_mock(); api.pages.return_value = [{'id': 3, 'user': {'login': 'github-actions[bot]'}, 'body': body}]
        t.update_comment(api, 1, report, s)
        api.call.assert_not_called()

    def test_20_concurrent_push_recollects(self):
        a = fixture(); b = ready(); b['pr']['head']['sha'] = OLD
        b['reviews'][0]['commit_id'] = OLD
        b['comments'][0]['body'] = b['comments'][0]['body'].replace(SHA, OLD)
        collector = Mock(); collector.snapshot.side_effect = [a, b, b, b, b]
        api = Mock()
        report = t.reconcile(api, collector, 1, apply=True)
        self.assertEqual(report['head'], OLD)
        self.assertEqual(api.call.call_args.args[2]['labels'], ['pr:ready-for-merge'])

    def test_29_business_labels_preserved_and_duplicate_states_removed(self):
        s = fixture(); s['pr']['labels'] = [{'name': n} for n in ['ui-ux', 'pr:blocked', 'pr:ready-for-merge']]
        api = Mock(); collector = Mock(); collector.snapshot.return_value = s
        t.reconcile(api, collector, 1, apply=True)
        self.assertEqual(api.call.call_args_list[0].args[0], 'POST')
        deletes = [x.args[1] for x in api.call.call_args_list[1:]]
        self.assertEqual(len(deletes), 2)
        self.assertTrue(all('/pr%3A' in x for x in deletes))
        self.assertFalse(any('ui-ux' in x for x in deletes))

    def test_30_continuous_race_does_not_claim_success(self):
        rows = []
        for i in range(6):
            s = fixture(); s['pr']['head']['sha'] = str(i) * 40; rows.append(s)
        collector = Mock(); collector.snapshot.side_effect = rows; api = Mock()
        with self.assertRaises(t.APIError):
            t.reconcile(api, collector, 1, apply=True)
        api.call.assert_not_called()


class CheckAndDependency(unittest.TestCase):
    def rules(self):
        return [{'type': 'required_status_checks', 'parameters': {
            'strict_required_status_checks_policy': True,
            'required_status_checks': [{'context': 'Lightweight checks', 'integration_id': 15368}]}}]

    def run_row(self, ident, result='success', app=15368):
        return {'id': ident, 'name': 'Lightweight checks', 'head_sha': SHA, 'app': {'id': app},
                'status': 'completed', 'conclusion': result}

    def test_31_only_latest_required_result_and_correct_app(self):
        self.assertEqual(t.required_checks(self.rules(), [self.run_row(1, 'failure'), self.run_row(2)], [], SHA)[0], 'pass')
        self.assertEqual(t.required_checks(self.rules(), [self.run_row(1, app=123)], [], SHA)[0], 'pending')
        self.assertEqual(t.required_checks([], [], [], SHA)[0], 'unknown')
        for result in ['cancelled', 'neutral', 'skipped']:
            self.assertEqual(t.required_checks(self.rules(), [self.run_row(1, result)], [], SHA)[0], 'pending')

    def test_32_declared_dependencies_not_titles_or_soft(self):
        self.assertEqual(t.dependency_spec('Soft dependency còn chờ: #95')[0], [])
        self.assertEqual(t.dependency_spec('- **HARD DEPENDENCY:** Không có.')[0], [])
        self.assertEqual(t.dependency_spec('- Hard dependency: `#17`')[0], [{'kind': 'issue', 'number': 17}])
        text = '<!-- pr-triage {"dependencies":[{"kind":"issue","number":95}]} -->'
        self.assertEqual(t.dependency_spec(text)[0][0]['number'], 95)
        self.assertTrue(t.dependency_spec('<!-- pr-triage {"dependencies":"oops"} -->')[1])

    def test_33_closed_issue_without_human_acceptance_not_met(self):
        api = Mock(); api.call.return_value = {'state': 'closed', 'state_reason': 'not_planned',
            'closed_by': {'login': t.LEAD}, 'updated_at': 'now'}
        pr = {'body': '- Hard dependency: #95'}
        self.assertEqual(t.Collector(api).dependencies(pr)[0], 'waiting')
        api.call.return_value['state_reason'] = 'completed'
        self.assertEqual(t.Collector(api).dependencies(pr)[0], 'met')


class Transport(unittest.TestCase):
    def test_40_permission_failure_identifies_endpoint_scope_without_token(self):
        opener = Mock(side_effect=urllib.error.HTTPError('url', 403, 'denied',
            {'X-Accepted-GitHub-Permissions': 'pull_requests=write; issues=write'}, None))
        api = t.API('Trug-Kin/Game', 'TOKEN_MUST_NOT_LOG', opener=opener)
        with self.assertRaises(t.APIError) as error:
            api.call('POST', '/issues/143/labels', {'labels': ['pr:needs-review']})
        self.assertIn('endpoint permissions: pull_requests=write', str(error.exception))
        self.assertNotIn('TOKEN_MUST_NOT_LOG', str(error.exception))

    def test_39_metadata_failure_has_safe_diagnostic(self):
        api = Mock(); api.pages.return_value = [fixture()['pr']]
        collector = Mock(); collector.snapshot.side_effect = t.APIError('GitHub HTTP 403 at /rules/branches/main')
        output = io.StringIO()
        with patch.object(t, 'API', return_value=api), patch.object(t, 'Collector', return_value=collector), \
             patch('sys.argv', ['test']), patch.dict(t.os.environ, {'GITHUB_TOKEN': 'TOKEN_MUST_NOT_LOG',
                 'GITHUB_EVENT_NAME': 'workflow_dispatch', 'GITHUB_STEP_SUMMARY': ''}), redirect_stdout(output):
            self.assertEqual(t.main(), 1)
        self.assertIn('APIError: GitHub HTTP 403 at /rules/branches/main', output.getvalue())
        self.assertNotIn('TOKEN_MUST_NOT_LOG', output.getvalue())

    def test_22_api_error_rate_limit_no_infinite_retry(self):
        opener = Mock(side_effect=urllib.error.HTTPError('https://api.github.com', 429, 'rate', {'Retry-After': '120'}, None))
        sleep = Mock(); api = t.API('Trug-Kin/Game', 'fake', sleep, opener)
        with self.assertRaises(t.APIError): api.call('GET', '/pulls')
        self.assertEqual(opener.call_count, 1); sleep.assert_not_called()

    def test_34_pagination(self):
        api = t.API('Trug-Kin/Game', 'fake'); api.call = Mock(side_effect=[list(range(100)), [100]])
        self.assertEqual(len(api.pages('/pulls')), 101)
        self.assertIn('page=2', api.call.call_args.args[1])

    def test_35_transient_api_failure_recovers(self):
        response = Mock(); response.read.return_value = b'{"ok":true}'; response.__enter__ = Mock(return_value=response); response.__exit__ = Mock(return_value=False)
        opener = Mock(side_effect=[urllib.error.HTTPError('url', 502, 'bad', {}, None), response]); sleep = Mock()
        api = t.API('Trug-Kin/Game', 'fake', sleep, opener)
        self.assertEqual(api.call('GET', '/pulls'), {'ok': True})
        sleep.assert_called_once()

    def test_36_api_paths_cannot_redirect_token(self):
        api = t.API('Trug-Kin/Game', 'fake')
        for path in ['https://evil.invalid', '//evil.invalid']:
            with self.assertRaises(ValueError): api.call('GET', path)


if __name__ == '__main__':
    unittest.main(verbosity=2)
