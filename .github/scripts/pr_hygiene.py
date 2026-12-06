"""Lightweight PR checks. No Unity, network, secrets, or LFS payload required."""
import collections
import json
import os
from pathlib import Path
import re
import subprocess
import sys

ROOT = Path(__file__).resolve().parents[2]


def git(*args):
    return subprocess.check_output(['git', *args], cwd=ROOT)


def valid_branch(name):
    return bool(re.fullmatch(r'(feature|fix|docs)/[1-9][0-9]*-[a-z0-9]+(?:-[a-z0-9]+)*', name))


def guid(data):
    match = re.search(rb'(?m)^guid:\s*([0-9a-f]{32})\s*$', data)
    return match.group(1).decode() if match else None


def forbidden(path):
    parts = [p.lower() for p in Path(path).parts]
    return bool(set(parts) & {'library', 'temp', 'logs', 'obj', 'usersettings', 'localpreviewevidence', 'build', 'builds', '__pycache__'}) or path.lower().endswith(('.pyc', '.csproj', '.sln', '.user'))


SECTIONS = ['Issue liên quan', 'Mục tiêu', 'Phạm vi thay đổi', 'File/scene/prefab đã chỉnh',
            'Ownership', 'Dependency', 'SHA nền', 'Mapping tên cũ → tên mới', 'Manual authoring',
            'Kết quả kiểm thử', 'Phần NOT RUN', 'Screenshot nếu cần', 'Rủi ro', 'Backup',
            'Cách hoàn tác', 'Người nhận bàn giao', 'Checklist trước khi merge']


def main():
    event = json.loads(Path(os.environ['GITHUB_EVENT_PATH']).read_text(encoding='utf-8'))
    pr = event['pull_request']
    base = pr['base']['sha']
    errors = []
    if not valid_branch(pr['head']['ref']):
        errors.append('Branch must be feature|fix|docs/<issue-number>-<functional-name>')
    body = pr.get('body') or ''
    for section in SECTIONS:
        if not re.search(r'^##\s+' + re.escape(section) + r'\s*$', body, re.M):
            errors.append('Missing PR section: ' + section)
    if not re.search(r'(?<!\w)#\d+|github\.com/Trug-Kin/Game/issues/\d+', body):
        errors.append('PR must reference an Issue')
    entries = git('diff', '--no-renames', '--name-status', '-z', base, 'HEAD').decode().split('\0')
    changed = [(entries[i], entries[i+1]) for i in range(0, len(entries)-1, 2)]
    tracked = set(git('ls-files', '-z').decode().split('\0')) - {''}
    changed_meta = {}
    for status, name in changed:
        path = ROOT / name
        if status != 'D' and forbidden(name):
            errors.append('Generated/private file: ' + name)
        if not name.startswith('Assets/'):
            if status != 'D' and name.endswith(('.json', '.asmdef')):
                try:
                    json.loads(path.read_text(encoding='utf-8-sig'))
                except (ValueError, UnicodeError) as exc:
                    errors.append('Invalid JSON: ' + name + ': ' + str(exc))
            continue
        if name.endswith('.meta'):
            asset = name[:-5]
            exists = asset in tracked or any(t.startswith(asset + '/') for t in tracked)
            if status == 'D' and exists:
                errors.append('Deleted meta leaves asset without identity: ' + name)
            if status != 'D' and not exists:
                errors.append('Orphan meta: ' + name)
            if status != 'D':
                data = path.read_bytes()
                value = guid(data)
                if not value:
                    errors.append('Invalid GUID: ' + name)
                elif status == 'A':
                    changed_meta[name] = value
                else:
                    previous = git('show', base + ':' + name)
                    if guid(previous) != value:
                        errors.append('Existing GUID changed; preserve identity: ' + name)
        elif status == 'A' and name + '.meta' not in tracked:
            errors.append('New asset missing tracked meta: ' + name)
        elif status == 'D' and name + '.meta' in tracked:
            errors.append('Deleted asset leaves meta: ' + name)
        if status != 'D' and name.endswith(('.json', '.asmdef')):
            try:
                json.loads(path.read_text(encoding='utf-8-sig'))
            except (ValueError, UnicodeError) as exc:
                errors.append('Invalid JSON: ' + name + ': ' + str(exc))
    # Read metadata only. Existing baseline duplicates unrelated to this PR are not failures.
    if changed_meta:
        all_guids = collections.defaultdict(list)
        for name in tracked:
            if name.startswith('Assets/') and name.endswith('.meta'):
                value = guid((ROOT / name).read_bytes())
                if value:
                    all_guids[value].append(name)
        for name, value in changed_meta.items():
            if len(all_guids[value]) > 1:
                errors.append('New duplicate GUID: ' + ', '.join(sorted(all_guids[value])))
    # Inspect added lines only, never scan vendor/history/binary payload for text patterns.
    text_paths = [n for s, n in changed if s != 'D' and n.endswith(('.md', '.cs', '.json', '.asmdef', '.yml', '.yaml', '.py', '.unity', '.prefab', '.meta'))]
    for name in text_paths:
        data = (ROOT / name).read_bytes()
        if data.startswith(b'version https://git-lfs.github.com/spec/v1'):
            continue
        patch = git('diff', '--unified=0', base, 'HEAD', '--', name).decode('utf-8', errors='replace')
        for line in patch.splitlines():
            if line.startswith('+') and not line.startswith('+++'):
                added = line[1:]
                if re.match(r'^(<<<<<<< |=======\s*$|>>>>>>> )', added):
                    errors.append('New conflict marker: ' + name)
                # Unity's Editor serializer emits this empty native Object field with one
                # space after the colon. Preserve Editor-authored scene/prefab bytes;
                # this is not authored text whitespace. All other added lines are checked.
                unity_empty_name = name.endswith(('.unity', '.prefab')) and added == '  m_Name: '
                if added.rstrip(' \t') != added and not unity_empty_name:
                    errors.append('New trailing whitespace: ' + name)
    errors = sorted(set(errors))
    if errors:
        print('\n'.join('ERROR: ' + error for error in errors))
        return 1
    print(f'PASS: {len(changed)} changed paths; PR policy, text, JSON and metadata checks only. Unity/gameplay NOT RUN.')
    return 0


if __name__ == '__main__':
    sys.exit(main())
