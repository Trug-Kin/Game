import unittest,math,tempfile,json,csv,hashlib
from pathlib import Path
from PerformanceEvidence import summarize,verify

def row(frame,ms):return dict(frame=frame,wall_ms=ms,width=1280,height=720,focused=1,editor_active=1,**{n:0 for n in ['cpu_ns','render_ns','gpu_ns','batches','setpass','gc_bytes','gfx_bytes','allocated_bytes','reserved_bytes','mono_bytes']})
class EvidenceTests(unittest.TestCase):
 def test_weighted_fps_and_slowest_tail(self):
  r=summarize([row(0,10),row(1,90)]);self.assertEqual(r['meanFps'],20);self.assertAlmostEqual(r['onePercentLowFps'],1000/90)
 def test_zero_gpu_is_unavailable_not_zero_work(self):
  r=summarize([row(0,10)]);self.assertIsNone(r['counters']['gpu_ns']['mean']);self.assertEqual(r['counters']['gc_bytes']['mean'],0)
 def test_gaps_and_focus_visible(self):
  a=row(0,10);b=row(2,20);b['focused']=0;r=summarize([a,b]);self.assertEqual(r['frameGaps'],1);self.assertEqual(r['unfocusedFrames'],1)
 def test_invalid_intervals_rejected(self):
  for v in [0,-1,math.nan,math.inf]:
   with self.subTest(v=v),self.assertRaises(ValueError):summarize([row(0,v)])
 def test_raw_file_tamper_rejected(self):
  with tempfile.TemporaryDirectory()as d:
   p=Path(d);(p/'frames.csv').write_text('tampered');(p/'metadata.json').write_text('{}');(p/'ack.json').write_text(json.dumps({'framesSha256':'0'*64}))
   with self.assertRaisesRegex(ValueError,'Hash mismatch'):verify(p)
 def test_empty_is_not_pass(self):
  with self.assertRaises(ValueError):summarize([])
if __name__=='__main__':unittest.main()
