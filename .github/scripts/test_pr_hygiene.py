from pathlib import Path
import subprocess,json,os,shutil,tempfile,sys
root=Path(__file__).resolve().parents[2]
script=root/'.github/scripts/pr_hygiene.py'
source=script.read_bytes()
ns={'__name__':'fixture_import','__file__':str(script)};exec(compile(source,str(script),'exec'),ns)
body='\n'.join('## '+s+'\n'+('#14' if s=='Issue liên quan' else 'Fixture evidence') for s in ns['SECTIONS'])
results=[]
for case in ['valid','bad_branch','missing_section','missing_meta','changed_guid','duplicate_guid','bad_json','marker_whitespace','deleted_meta']:
    with tempfile.TemporaryDirectory(prefix='conroi-prcheck-') as tmp:
        r=Path(tmp)
        def run(*a):return subprocess.run(['git',*a],cwd=r,capture_output=True,check=True)
        run('init','--initial-branch=main');run('config','user.name','Isolated Fixture');run('config','user.email','fixture@example.invalid')
        (r/'.github/scripts').mkdir(parents=True);shutil.copy2(script,r/'.github/scripts/pr_hygiene.py')
        (r/'Assets').mkdir();(r/'Assets/A.txt').write_text('baseline\n');(r/'Assets/A.txt.meta').write_text('guid: '+'a'*32+'\n')
        # Existing duplicate and whitespace are unrelated baseline defects; valid PR must pass.
        (r/'Assets/B.txt').write_text('baseline\n');(r/'Assets/B.txt.meta').write_text('guid: '+'a'*32+'\n')
        (r/'README.md').write_text('historical whitespace   \n')
        run('add','--all');run('commit','-m','isolated fixture baseline')
        base=run('rev-parse','HEAD').stdout.decode().strip()
        (r/'README.md').write_text('historical whitespace   \nnew line\n')
        event={'pull_request':{'base':{'sha':base},'head':{'ref':'docs/14-git-workflow'},'body':body}}
        if case=='bad_branch':event['pull_request']['head']['ref']='my-work'
        if case=='missing_section':event['pull_request']['body']=body.replace('## Backup','## Other')
        if case in ['missing_meta','duplicate_guid']:
            (r/'Assets/C.txt').write_text('new\n')
            if case=='duplicate_guid':(r/'Assets/C.txt.meta').write_text('guid: '+'a'*32+'\n')
        if case=='changed_guid':(r/'Assets/A.txt.meta').write_text('guid: '+'b'*32+'\n')
        if case=='bad_json':(r/'settings.json').write_text('{bad')
        if case=='marker_whitespace':(r/'README.md').write_text('historical whitespace   \n<<<<<<< fixture\nnew line  \n')
        if case=='deleted_meta':(r/'Assets/A.txt.meta').unlink()
        run('add','--all');run('commit','-m','isolated fixture change')
        ev=r/'event.json';ev.write_text(json.dumps(event),encoding='utf-8')
        p=subprocess.run([sys.executable,'-X','utf8','-B',str(r/'.github/scripts/pr_hygiene.py')],cwd=r,capture_output=True,text=True,encoding='utf-8',env={**os.environ,'GITHUB_EVENT_PATH':str(ev)},timeout=45)
        expected=0 if case=='valid' else 1
        results.append({'case':case,'exitCode':p.returncode,'expected':expected,'output':p.stdout,'stderr':p.stderr})
        assert p.returncode==expected and not p.stderr and ('PASS:' in p.stdout if case=='valid' else 'ERROR:' in p.stdout),results[-1]
print('PASS: 9 isolated end-to-end checker cases; no baseline false positive')
