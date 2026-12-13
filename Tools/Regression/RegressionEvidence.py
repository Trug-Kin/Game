"""Source-bound evidence packaging. No Unity authoring, gameplay mutation or profile IO.

The existing Unity menu produces T9/B4/RAM. The existing read-only diagnostic
protocol produces UI16 in Play Mode. This module preserves their original bytes
and checks provenance; it never treats those fixtures as native gameplay.
"""
import argparse
import datetime as dt
import hashlib
import json
from pathlib import Path
import re
import shutil
import subprocess
import sys
import uuid
import xml.etree.ElementTree as ET

SCHEMA = 'conroi-regression-evidence/v1'
NATIVE_SCHEMA = 'conroi-native-evidence/v1'
EXPECTED = {'T9': 30, 'B4': 15, 'RAM': 4, 'UI': 16}
ARTIFACTS = ('start.json', 'baseline-receipt.json', 'baseline/T9.json', 'baseline/B4.json',
             'baseline/ram-summary.json', 'baseline/ram.xml', 'ui-request.json', 'ui-receipt.json',
             'ui/result.json', 'ui/producer-ack.json')


class EvidenceError(ValueError):
    pass


def require(condition, message):
    if not condition:
        raise EvidenceError(message)


def utc():
    return dt.datetime.now(dt.timezone.utc).isoformat()


def digest(data):
    return hashlib.sha256(data).hexdigest()


def read_json(path):
    return json.loads(Path(path).read_text(encoding='utf-8-sig'))


def write_new(path, data):
    """All receipts are immutable. A duplicate nonce is an error, never a retry."""
    path = Path(path)
    path.parent.mkdir(parents=True, exist_ok=True)
    with path.open('xb') as stream:
        stream.write(data)


def json_new(path, value):
    write_new(path, json.dumps(value, ensure_ascii=False, indent=2).encode('utf-8'))


def inside(root, relative):
    root = Path(root).resolve()
    require(isinstance(relative, str) and relative and not Path(relative).is_absolute(), 'Expected relative artifact path')
    result = (root / relative).resolve()
    require(result != root and root in result.parents, 'Artifact escapes its evidence directory')
    return result


def git_source(project):
    project = Path(project).resolve()

    def git(*args):
        return subprocess.check_output(['git', *args], cwd=project, stderr=subprocess.PIPE)

    head = git('rev-parse', 'HEAD').decode().strip()
    require(re.fullmatch('[0-9a-f]{40}', head), 'Invalid source HEAD')
    status = git('status', '--porcelain', '--untracked-files=all', '--', 'Assets', 'Packages', 'ProjectSettings', 'Tools/Regression').decode()
    # Git blob identities include LFS pointers without fetching LFS payloads.
    inputs = git('ls-tree', '-r', '-z', 'HEAD', '--', 'Assets', 'Packages', 'ProjectSettings', 'Tools/Regression')
    compiled = {}
    for name in ('Assembly-CSharp.dll', 'Assembly-CSharp-Editor.dll'):
        path = project / 'Library/ScriptAssemblies' / name
        if path.is_file():
            compiled[name] = digest(path.read_bytes())
    require(len(compiled) == 2, 'Open/compile this Unity project before starting regression')
    version = (project / 'ProjectSettings/ProjectVersion.txt').read_text(encoding='utf-8-sig')
    match = re.search(r'^m_EditorVersion: (\S+)', version, re.M)
    require(match is not None, 'Unity project version unavailable')
    return {'head': head, 'inputsSha256': digest(inputs), 'dirtyInputs': status,
            'compiledSha256': compiled, 'unityVersion': match.group(1), 'capturedUtc': utc()}


def clean_source(value):
    require(not value.get('dirtyInputs'), 'Uncommitted Assets/Packages/ProjectSettings; commit or preserve changes before a new run')
    require(bool(value.get('inputsSha256')) and bool(value.get('head')), 'Source identity missing')


def same_inputs(start, current):
    clean_source(current)
    require(start['inputsSha256'] == current['inputsSha256'], 'Source inputs changed during/after the run')
    require(start.get('compiledSha256') == current.get('compiledSha256'), 'Loaded test/runtime assembly files changed')


def checked_rows(value, count, key):
    rows = value.get('checks')
    require(value.get('status') == 'PASS' and isinstance(rows, list) and len(rows) == count,
            'Producer status/count does not match required regression gate')
    require(all(row.get(key) is True for row in rows), 'A producer assertion failed')
    ids = [row.get('id') for row in rows]
    require(all(isinstance(item, str) and item for item in ids) and len(set(ids)) == count, 'Missing/duplicate assertion IDs')


class EvidenceRun:
    def __init__(self, project, directory, source=None):
        self.project = Path(project).resolve()
        self.root = Path(directory).resolve()
        runs = self.project / 'LocalPreviewEvidence/RegressionRuns'
        require(self.root.parent == runs.resolve() and re.fullmatch('[0-9a-f]{32}', self.root.name), 'Invalid run directory')
        self.source = source or (lambda: git_source(self.project))

    @classmethod
    def start(cls, project, source=None, nonce=None):
        nonce = nonce or uuid.uuid4().hex
        require(re.fullmatch('[0-9a-f]{32}', nonce), 'Invalid run nonce')
        run = cls(project, Path(project) / 'LocalPreviewEvidence/RegressionRuns' / nonce, source)
        stamp = run.source()
        clean_source(stamp)
        run.root.mkdir(parents=True, exist_ok=False)
        producers = run.project / 'LocalPreviewEvidence/ProductionBaseline'
        before = sorted(p.name for p in producers.iterdir() if p.is_dir()) if producers.exists() else []
        json_new(run.root / 'start.json', {'schema': SCHEMA, 'nonce': nonce, 'startedUtc': utc(),
                 'source': stamp, 'baselineBefore': before, 'scope': 'New isolated T9/B4/RAM/UI run; native acceptance remains separate'})
        return run

    def start_record(self):
        value = read_json(self.root / 'start.json')
        require(value.get('schema') == SCHEMA and value.get('nonce') == self.root.name, 'Run identity mismatch')
        same_inputs(value['source'], self.source())
        return value

    def failure(self, operation, error):
        # Failure records do not overwrite successful receipts or disappear on a rerun.
        json_new(self.root / ('failure-' + uuid.uuid4().hex + '.json'),
                 {'status': 'FAIL', 'operation': operation, 'utc': utc(), 'reason': str(error)})

    def copy_new(self, source, relative):
        data = Path(source).read_bytes()
        write_new(inside(self.root, relative), data)

    def collect_baseline(self, directory):
        start = self.start_record()
        directory = Path(directory).resolve()
        parent = (self.project / 'LocalPreviewEvidence/ProductionBaseline').resolve()
        require(directory.parent == parent and re.fullmatch('[0-9a-f]{32}', directory.name), 'Not a baseline producer directory')
        require(directory.name not in start['baselineBefore'], 'Baseline existed before this run')
        for phase in ('T9', 'B4'):
            value = read_json(directory / (phase + '.json'))
            checked_rows(value, EXPECTED[phase], 'value')
            require(dt.datetime.fromisoformat(value['utc'].replace('Z', '+00:00')) >=
                    dt.datetime.fromisoformat(start['startedUtc']), 'Stale baseline timestamp')
        ram = read_json(directory / 'ram-summary.json')
        require(ram.get('status') == 'PASS' and ram.get('passed') == 4 and ram.get('failed') == 0 and ram.get('skipped') == 0,
                'RAM requires exactly 4 passed, 0 failed, 0 skipped')
        xml = ET.parse(directory / 'ram.xml').getroot()
        require(xml.tag == 'test-run' and xml.get('passed') == '4' and xml.get('failed') == '0' and xml.get('skipped') == '0',
                'RAM XML does not agree with this gate')
        cases = list(xml.iter('test-case'))
        require(len(cases) == 4 and all(case.get('result') == 'Passed' for case in cases), 'RAM XML cases missing/failed')
        # Validate everything before writing any immutable receipt.
        for name in ('T9.json', 'B4.json', 'ram-summary.json', 'ram.xml'):
            self.copy_new(directory / name, 'baseline/' + name)
        json_new(self.root / 'baseline-receipt.json', {'nonce': self.root.name, 'producer': directory.name,
                 'counts': {'T9': 30, 'B4': 15, 'RAM': 4}, 'observedSource': self.source(), 'utc': utc()})

    def request_ui(self):
        self.start_record()
        require((self.root / 'baseline-receipt.json').is_file(), 'Collect this run baseline before UI')
        require(not (self.root / 'ui-request.json').exists(), 'UI request already issued; do not replay it')
        nonce = 'rg_' + uuid.uuid4().hex
        inbox = self.project / 'LocalPreviewEvidence/DIAG_IO_01_20261126/inbox'
        inbox.mkdir(parents=True, exist_ok=True)
        payload = {'nonce': nonce, 'phase': 'ui-check'}
        json_new(self.root / 'ui-request.json', {'nonce': nonce, 'phase': 'ui-check', 'issuedUtc': utc(),
                 'runNonce': self.root.name, 'scope': 'Existing isolated EngineChecks, not natural gameplay'})
        pending = inbox / (nonce + '.pending')
        json_new(pending, payload)
        pending.rename(inbox / (nonce + '.command.json'))
        return nonce

    def collect_ui(self):
        self.start_record()
        request = read_json(self.root / 'ui-request.json')
        require(request['runNonce'] == self.root.name, 'UI parent run mismatch')
        directory = self.project / 'LocalPreviewEvidence/DIAG_IO_01_20261126' / request['nonce']
        ack = read_json(directory / 'ack.json')
        require(ack.get('nonce') == request['nonce'] and ack.get('phase') == 'ui-check' and ack.get('status') == 'DONE', 'UI acknowledgment mismatch/failure')
        data = (directory / 'result.json').read_bytes()
        require(len(data) == ack.get('resultBytes') and digest(data) == ack.get('resultSha256'), 'UI result hash/size mismatch')
        value = json.loads(data.decode('utf-8-sig'))
        require(value.get('nonce') == request['nonce'] and value.get('phase') == 'ui-check', 'Stale/foreign UI result')
        checked_rows(value, 16, 'pass')
        require(value.get('unity') == self.start_record()['source']['unityVersion'], 'UI producer Unity version differs from source project')
        require(value.get('playing') is True and value.get('sceneDirty') is False, 'UI gate was not run in clean Play Mode')
        require(value['consoleBefore']['errors'] == value['consoleAfter']['errors'] == 0, 'Editor errors during UI gate')
        self.copy_new(directory / 'result.json', 'ui/result.json')
        self.copy_new(directory / 'ack.json', 'ui/producer-ack.json')
        json_new(self.root / 'ui-receipt.json', {'nonce': self.root.name, 'producerNonce': request['nonce'],
                 'counts': {'UI': 16}, 'observedSource': self.source(), 'utc': utc()})

    def seal(self):
        start = self.start_record()
        require((self.root / 'baseline-receipt.json').is_file() and (self.root / 'ui-receipt.json').is_file(), 'All automated gates required before sealing')
        names = ARTIFACTS
        artifacts = [{'path': name, 'bytes': len(inside(self.root, name).read_bytes()),
                      'sha256': digest(inside(self.root, name).read_bytes())} for name in names]
        manifest = {'schema': SCHEMA, 'nonce': self.root.name, 'source': start['source'],
                    'observedSourceAtSeal': self.source(), 'counts': EXPECTED, 'status': 'PASS',
                    'scope': 'ISOLATED T9/B4/RAM/UI ONLY', 'nativeStatus': 'NOT RUN', 'sealedUtc': utc(), 'artifacts': artifacts}
        json_new(self.root / 'manifest.json', manifest)
        data = (self.root / 'manifest.json').read_bytes()
        json_new(self.root / 'ack.json', {'schema': SCHEMA, 'nonce': self.root.name, 'status': 'PASS',
                 'manifestBytes': len(data), 'manifestSha256': digest(data), 'sourceHead': start['source']['head'],
                 'scope': manifest['scope'], 'nativeStatus': 'NOT RUN'})
        return self.verify()

    def verify(self):
        start = self.start_record()
        ack = read_json(self.root / 'ack.json')
        data = (self.root / 'manifest.json').read_bytes()
        require(ack.get('schema') == SCHEMA and ack.get('nonce') == self.root.name and ack.get('status') == 'PASS', 'Package acknowledgment mismatch')
        require(ack.get('manifestBytes') == len(data) and ack.get('manifestSha256') == digest(data), 'Manifest tampered or incomplete')
        manifest = json.loads(data)
        require(manifest.get('schema') == SCHEMA and manifest.get('nonce') == self.root.name and manifest.get('counts') == EXPECTED,
                'Manifest gate/identity mismatch')
        require(manifest['source'] == start['source'] and ack.get('sourceHead') == start['source']['head'], 'Package source identity mismatch')
        seen = set()
        for artifact in manifest['artifacts']:
            require(artifact['path'] not in seen, 'Duplicate artifact')
            seen.add(artifact['path'])
            raw = inside(self.root, artifact['path']).read_bytes()
            require(len(raw) == artifact['bytes'] and digest(raw) == artifact['sha256'], 'Artifact tampered: ' + artifact['path'])
        require(seen == set(ARTIFACTS), 'Incomplete/unknown artifact set')
        native_status = 'NOT RUN'
        if (self.root / 'native/ack.json').exists():
            native_ack = read_json(self.root / 'native/ack.json')
            native_data = (self.root / 'native/report.json').read_bytes()
            require(native_ack.get('schema') == NATIVE_SCHEMA and native_ack.get('packageNonce') == self.root.name,
                    'Native attachment identity mismatch')
            require(len(native_data) == native_ack.get('reportBytes') and digest(native_data) == native_ack.get('reportSha256'),
                    'Native report tampered')
            report = json.loads(native_data)
            require(report.get('packageNonce') == self.root.name and report.get('schema') == NATIVE_SCHEMA, 'Native report identity mismatch')
            for item in report['files']:
                raw = inside(self.root / 'native/files', item['path']).read_bytes()
                require(digest(raw) == item['sha256'], 'Native artifact tampered: ' + item['path'])
            native_status = 'ATTACHED_UNREVIEWED (human gameplay acceptance required)'
        return {'status': 'PASS', 'scope': manifest['scope'], 'nonce': self.root.name,
                'sourceHead': start['source']['head'], 'currentHead': self.source()['head'],
                'sourceRelation': 'EXACT_HEAD' if start['source']['head'] == self.source()['head'] else 'SAME_INPUTS_AND_COMPILED_ASSEMBLIES',
                'counts': EXPECTED, 'nativeStatus': native_status}

    def attach_native(self, report_path):
        self.verify()
        report_path = Path(report_path).resolve()
        evidence = (self.project / 'LocalPreviewEvidence').resolve()
        require(evidence in report_path.parents, 'Native report must be local evidence, not source/profile data')
        report = read_json(report_path)
        require(report.get('schema') == NATIVE_SCHEMA and report.get('packageNonce') == self.root.name, 'Native report/run identity mismatch')
        same_inputs(self.start_record()['source'], report['source'])
        require(report.get('status') in ('PASS', 'PARTIAL', 'FAIL', 'BLOCKED', 'NOT RUN', 'INCONCLUSIVE'), 'Explicit native status required')
        require(isinstance(report.get('files'), list) and 0 < len(report['files']) <= 2048, 'Native artifact list required')
        names = set()
        checked = []
        for item in report['files']:
            require(item['path'] not in names, 'Duplicate native artifact')
            names.add(item['path'])
            path = inside(report_path.parent, item['path'])
            require(digest(path.read_bytes()) == item['sha256'], 'Native artifact hash mismatch')
            checked.append((path, 'native/files/' + item['path']))
        require(not (self.root / 'native/ack.json').exists(), 'Native attachment already exists; preserve it')
        for path, name in checked:
            self.copy_new(path, name)
        self.copy_new(report_path, 'native/report.json')
        raw = (self.root / 'native/report.json').read_bytes()
        json_new(self.root / 'native/ack.json', {'schema': NATIVE_SCHEMA, 'packageNonce': self.root.name,
                 'reportSha256': digest(raw), 'reportBytes': len(raw), 'declaredStatus': report['status'],
                 'status': 'ATTACHED_UNREVIEWED', 'scope': 'Hashes verified; this command does NOT approve native/gameplay acceptance'})
        return {'status': 'ATTACHED_UNREVIEWED', 'declaredNativeStatus': report['status'], 'files': len(checked)}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('operation', choices=('start', 'baseline', 'request-ui', 'collect-ui', 'seal', 'verify', 'attach-native'))
    parser.add_argument('--project', type=Path, default=Path.cwd())
    parser.add_argument('--run', type=Path)
    parser.add_argument('--artifact', type=Path)
    args = parser.parse_args()
    run = None
    try:
        if args.operation == 'start':
            run = EvidenceRun.start(args.project)
            result = {'status': 'STARTED', 'run': str(run.root), 'nonce': run.root.name}
        else:
            require(args.run is not None, '--run required')
            run = EvidenceRun(args.project, args.run)
            if args.operation == 'baseline':
                require(args.artifact is not None, '--artifact producer directory required')
                run.collect_baseline(args.artifact)
                result = {'status': 'COLLECTED', 'scope': 'T9/B4/RAM'}
            elif args.operation == 'request-ui':
                result = {'status': 'REQUESTED', 'nonce': run.request_ui(), 'scope': 'UI16 isolated; Editor must already be in Play Mode'}
            elif args.operation == 'collect-ui':
                run.collect_ui()
                result = {'status': 'COLLECTED', 'scope': 'UI16'}
            elif args.operation == 'seal':
                result = run.seal()
            elif args.operation == 'attach-native':
                require(args.artifact is not None, '--artifact native report required')
                result = run.attach_native(args.artifact)
            else:
                result = run.verify()
        print(json.dumps(result, ensure_ascii=False, indent=2))
        return 0
    except (EvidenceError, OSError, ValueError, KeyError, ET.ParseError, subprocess.SubprocessError) as exc:
        if run is not None and run.root.is_dir():
            run.failure(args.operation, exc)
        print(json.dumps({'status': 'FAIL', 'operation': args.operation, 'reason': str(exc)}, ensure_ascii=False), file=sys.stderr)
        return 1


if __name__ == '__main__':
    raise SystemExit(main())
