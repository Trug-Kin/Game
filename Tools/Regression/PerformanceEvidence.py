"""Validate immutable Editor/Player performance captures and summarize raw frames (stdlib only)."""
import argparse,csv,hashlib,json,math,statistics
from pathlib import Path

def summarize(rows, player=False):
    if not rows:raise ValueError('No measured frames')
    wall=[float(r['wall_ms']) for r in rows]
    if any(not math.isfinite(v) or v<=0 for v in wall):raise ValueError('Nonpositive/nonfinite frame duration')
    count=max(1,math.ceil(len(wall)*.01));slow=sorted(wall,reverse=True)[:count]
    gaps=sum(int(b['frame'])!=int(a['frame'])+1 for a,b in zip(rows,rows[1:]))
    focus=sum(int(r['focused'])!=1 or (not player and int(r['editor_active'])!=1) for r in rows)
    dimensions=sorted({(int(r['width']),int(r['height'])) for r in rows})
    counters={}
    for name in ['cpu_ns','render_ns','gpu_ns','batches','setpass','gc_bytes','gfx_bytes','allocated_bytes','reserved_bytes','mono_bytes','present_wait_ns','target_wait_ns','ft_cpu_ms','ft_main_ms','ft_presentwait_ms','ft_render_ms','ft_gpu_ms']:
        values=[float(r[name]) if name.startswith('ft_') else int(r[name]) for r in rows if name in r];valid=[x for x in values if math.isfinite(x) and x>=0]
        # A zero GPU/CPU duration is not proof of zero work; retain as missing.
        if name in ['cpu_ns','render_ns','gpu_ns','ft_cpu_ms','ft_main_ms','ft_render_ms','ft_gpu_ms']:valid=[x for x in valid if x>0]
        counters[name]={'samples':len(valid),'missingSamples':len(rows)-len(valid),'mean':statistics.fmean(valid) if valid else None,'peak':max(valid) if valid else None}
    return {'frameCount':len(rows),'sampledSeconds':sum(wall)/1000,'meanFrameMs':statistics.fmean(wall),'meanFps':1000/statistics.fmean(wall),'onePercentLowFps':1000/statistics.fmean(slow),'slowestFrameMs':max(wall),'onePercentDefinition':'1000 / mean slowest ceil(N*0.01) positive wall frame intervals; not percentile reciprocal or arithmetic mean instantaneous FPS','frameGaps':gaps,'unfocusedFrames':focus,'dimensions':dimensions,'counters':counters}

def verify(root):
    root=Path(root);ack=json.loads((root/'ack.json').read_text());meta=json.loads((root/'metadata.json').read_text())
    for name,key in [('frames.csv','framesSha256'),('metadata.json','metadataSha256')]:
        if hashlib.sha256((root/name).read_bytes()).hexdigest()!=ack[key]:raise ValueError('Hash mismatch: '+name)
    if ack['nonce']!=meta['nonce'] or ack['sourceSha']!=meta['sourceSha'] or ack['status']!='DONE':raise ValueError('Receipt identity mismatch')
    with(root/'frames.csv').open(newline='')as f:rows=list(csv.DictReader(f))
    player=meta.get('captureKind')=='WindowsPlayer'
    result=summarize(rows,player=player);issues=[]
    if player and (meta.get('width')!=1280 or meta.get('height')!=720 or meta.get('quality')!='PC' or meta.get('vSyncCount')!=0 or meta.get('graphicsApi')!='Direct3D11'):issues.append('Player protocol mismatch')
    if not meta['status'].startswith('CAPTURED'):issues.append(meta['status'])
    if result['frameGaps']:issues.append('Frame sequence gaps')
    if result['unfocusedFrames']:issues.append('Focus lost during measurement')
    if result['dimensions']!=[(meta['width'],meta['height'])]:issues.append('Resolution changed')
    if result['sampledSeconds'] < float(meta['request']['durationSeconds'])-.25:issues.append('Insufficient duration')
    if result['frameCount']!=meta['frameCount']:issues.append('Row count mismatch')
    return {'status':'INCONCLUSIVE' if issues else 'VALID_CAPTURE','issues':issues,'nonce':meta['nonce'],'sourceSha':meta['sourceSha'],'region':meta['request']['region'],'scope':meta['scope'],'rawFrameSha256':ack['framesSha256'],**result}

if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__);parser.add_argument('capture');parser.add_argument('--output');args=parser.parse_args();result=verify(args.capture);text=json.dumps(result,ensure_ascii=False,indent=2)
    if args.output:Path(args.output).write_text(text+'\n',encoding='utf-8')
    print(text)
