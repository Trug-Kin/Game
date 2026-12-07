"""Isolated provenance/tamper tests. Fixtures are receipt data, never gameplay grants."""
import copy
import datetime as dt
import importlib.util
import json
from pathlib import Path
import sys
import tempfile
import unittest
import uuid

sys.dont_write_bytecode = True
spec = importlib.util.spec_from_file_location('regression_evidence', Path(__file__).with_name('RegressionEvidence.py'))
m = importlib.util.module_from_spec(spec)
spec.loader.exec_module(m)


class EvidenceContractTests(unittest.TestCase):
    def setUp(self):
        self.tmp = tempfile.TemporaryDirectory()
        self.addCleanup(self.tmp.cleanup)
        self.project = Path(self.tmp.name)
        self.stamp = {'head': 'a' * 40, 'inputsSha256': 'b' * 64, 'dirtyInputs': '',
                      'compiledSha256': {'Assembly-CSharp.dll': 'c' * 64}, 'unityVersion': '6000.6.2f1'}
        self.source = lambda: copy.deepcopy(self.stamp)
        self.run = m.EvidenceRun.start(self.project, self.source)

    def baseline(self, skipped=0, false_row=False):
        directory = self.project / 'LocalPreviewEvidence/ProductionBaseline' / uuid.uuid4().hex
        directory.mkdir(parents=True)
        for phase, count in [('T9', 30), ('B4', 15)]:
            value = {'status': 'PASS', 'utc': m.utc(), 'checks': [{'id': str(i), 'value': True} for i in range(count)]}
            if false_row:
                value['checks'][0]['value'] = False
            m.json_new(directory / (phase + '.json'), value)
        m.json_new(directory / 'ram-summary.json', {'status': 'PASS', 'passed': 4, 'failed': 0, 'skipped': skipped})
        m.write_new(directory / 'ram.xml', b'<test-run passed="4" failed="0" skipped="0">' +
                    b'<test-case result="Passed"/>' * 4 + b'</test-run>')
        return directory

    def ui(self, foreign_nonce=False, dirty=False):
        nonce = self.run.request_ui()
        directory = self.project / 'LocalPreviewEvidence/DIAG_IO_01_20261126' / nonce
        value = {'status': 'PASS', 'nonce': ('other' if foreign_nonce else nonce), 'phase': 'ui-check',
                 'unity': '6000.6.2f1', 'playing': True, 'sceneDirty': dirty,
                 'consoleBefore': {'errors': 0}, 'consoleAfter': {'errors': 0},
                 'checks': [{'id': str(i), 'pass': True} for i in range(16)]}
        m.json_new(directory / 'result.json', value)
        raw = (directory / 'result.json').read_bytes()
        m.json_new(directory / 'ack.json', {'nonce': nonce, 'phase': 'ui-check', 'status': 'DONE',
                   'resultBytes': len(raw), 'resultSha256': m.digest(raw)})

    def complete(self):
        self.run.collect_baseline(self.baseline())
        self.ui()
        self.run.collect_ui()
        return self.run.seal()

    def test_valid_package_stays_isolated_and_native_not_run(self):
        value = self.complete()
        self.assertEqual(value['counts'], m.EXPECTED)
        self.assertEqual(value['nativeStatus'], 'NOT RUN')
        self.assertIn('ISOLATED', value['scope'])

    def test_source_change_is_not_accepted(self):
        self.stamp['inputsSha256'] = 'd' * 64
        with self.assertRaises(m.EvidenceError):
            self.run.collect_baseline(self.baseline())

    def test_dirty_source_is_not_accepted(self):
        self.stamp['dirtyInputs'] = ' M Assets/runtime.cs'
        with self.assertRaises(m.EvidenceError):
            self.run.start_record()

    def test_documentation_only_commit_reports_source_equivalence(self):
        self.complete()
        self.stamp['head'] = 'd' * 40
        self.assertEqual(self.run.verify()['sourceRelation'], 'SAME_INPUTS_AND_COMPILED_ASSEMBLIES')

    def test_ram_skip_is_a_failure(self):
        with self.assertRaises(m.EvidenceError):
            self.run.collect_baseline(self.baseline(skipped=1))

    def test_false_assertion_is_not_hidden_by_producer_pass(self):
        with self.assertRaises(m.EvidenceError):
            self.run.collect_baseline(self.baseline(false_row=True))

    def test_old_baseline_is_not_reused(self):
        directory = self.baseline()
        for phase in ['T9', 'B4']:
            path = directory / (phase + '.json')
            value = m.read_json(path)
            value['utc'] = '2001-01-01T00:00:00Z'
            path.write_text(json.dumps(value), encoding='utf-8')
        with self.assertRaises(m.EvidenceError):
            self.run.collect_baseline(directory)

    def test_foreign_ui_nonce_is_not_accepted(self):
        self.run.collect_baseline(self.baseline())
        self.ui(foreign_nonce=True)
        with self.assertRaises(m.EvidenceError):
            self.run.collect_ui()

    def test_dirty_scene_ui_is_not_accepted(self):
        self.run.collect_baseline(self.baseline())
        self.ui(dirty=True)
        with self.assertRaises(m.EvidenceError):
            self.run.collect_ui()

    def test_duplicate_request_cannot_replay_nonce(self):
        self.run.collect_baseline(self.baseline())
        self.run.request_ui()
        with self.assertRaises(m.EvidenceError):
            self.run.request_ui()

    def test_tampered_artifact_is_rejected(self):
        self.complete()
        with (self.run.root / 'baseline/T9.json').open('ab') as stream:
            stream.write(b' ')
        with self.assertRaises(m.EvidenceError):
            self.run.verify()

    def test_missing_gate_cannot_be_sealed(self):
        with self.assertRaises(m.EvidenceError):
            self.run.seal()

    def test_artifact_path_traversal_is_rejected(self):
        with self.assertRaises(m.EvidenceError):
            m.inside(self.run.root, '../../source.json')

    def test_duplicate_run_does_not_overwrite_receipts(self):
        before = (self.run.root / 'start.json').read_bytes()
        with self.assertRaises(FileExistsError):
            m.EvidenceRun.start(self.project, self.source, self.run.root.name)
        self.assertEqual(before, (self.run.root / 'start.json').read_bytes())

    def test_native_attachment_is_not_auto_accepted_and_is_verified(self):
        self.complete()
        folder = self.project / 'LocalPreviewEvidence/NativeRun'
        m.write_new(folder / 'Player.log', b'Fresh test log, not a gameplay test.')
        report = {'schema': m.NATIVE_SCHEMA, 'packageNonce': self.run.root.name, 'source': self.source(),
                  'status': 'NOT RUN', 'files': [{'path': 'Player.log', 'sha256': m.digest((folder / 'Player.log').read_bytes())}]}
        m.json_new(folder / 'report.json', report)
        self.assertEqual(self.run.attach_native(folder / 'report.json')['status'], 'ATTACHED_UNREVIEWED')
        self.assertIn('ATTACHED_UNREVIEWED', self.run.verify()['nativeStatus'])
        (self.run.root / 'native/files/Player.log').write_bytes(b'Tampered')
        with self.assertRaises(m.EvidenceError):
            self.run.verify()


if __name__ == '__main__':
    unittest.main()
