using System;using System.IO;using System.Linq;using System.Collections;using Newtonsoft.Json.Linq;using UnityEngine;using UnityEngine.InputSystem;using UnityEditor;using ConRoi.Investigation.V36.R107;
namespace ConRoi.Gameplay.EditorChecks { public static partial class PreviewLocalRouteChecks {
static IEnumerator Ask10(string id){yield return FWorld("actor."+S.Location);yield return Click(S.GetConversationTopics().Single(x=>x.Id==id).Question);yield return Close();}
static IEnumerator Board10(string id){var t=h.Targets["travel."+id+".office"];yield return FWorld("travel."+id+"."+id);C("board_keeps_location_"+id,S.Location==id);yield return FAim(t.transform.position+new Vector3(1.68f,.7f,0));yield return Shot09("board-"+id);yield return Close();}
static IEnumerator Feedback10(string mode){
C("fresh_no_grants_no_save_no_load",S.GetRecords().Length==0&&!Directory.Exists(h.Profile));
var cfg=ConRoi.PreviewLocal.PreviewLocalPlay.Config;
File.WriteAllText(Path.Combine(output,"review-blockers.json"),new JObject{["testOnly"]=S.TestOnly,["fallChainReviewed"]=cfg.Data.Catalog.fallChainReviewed,["rules"]=JArray.FromObject(cfg.Data.Catalog.conclusions.Select(r=>new {r.id,r.reviewed})),["trialPhysicalContact"]=cfg.TrialView.Gate.checkPlayerContact,["trialGateComponentEnabled"]=cfg.TrialView.Gate.enabled,["playerMask"]=cfg.PlayerCamera.cullingMask,["clipMask"]=cfg.ClipView.ViewCamera.cullingMask}.ToString());
yield return Ask10("phuong.direction.homestay");yield return FGo("workshop");yield return FRecord("slide");yield return FWorld("evidence.khai");yield return Close();yield return FRecord("mechanism");yield return FRecord("hook");
foreach(var trial in (mode=="10-rest"?new[]{"after"}:new[]{"help","hold","hook","wedge","after"})) {
yield return FWorld("table.workshop");yield return Click(TrialName10(trial));var trace=new JArray();bool cleared=false;while(S.TrialRunning){trace.Add(new JObject{["time"]=S.TrialTime,["state"]=JObject.FromObject(S.TrialState)});if(!cleared&&(trial=="hook"||trial=="wedge")&&S.TrialTime>TrialTimeline.LastAction(trial)+.2f){yield return Click("Bỏ giữ");cleared=true;}yield return Delay(.08);}
trace.Add(new JObject{["time"]=S.TrialTime,["final"]=true,["state"]=JObject.FromObject(S.TrialState)});File.WriteAllText(Path.Combine(output,"trial-"+trial+"-TEST_ONLY.json"),trace.ToString());yield return Shot09("trial-"+trial+"-finished");yield return Close();
}
yield return FWorld("evidence.clip");yield return Close();yield return Page("Đoạn quay");yield return Click("Phát");var clipFrames=new JArray();int ci=0;float[] ct={.3f,3.8f,4.2f,4.9f,5.7f,7f,10f};while(S.MediaPlaying){if(ci<ct.Length&&S.MediaTime>=ct[ci]){clipFrames.Add(new JObject{["frame"]=ci,["time"]=S.MediaTime});yield return Shot09("clip-observed-"+ci);ci++;}yield return Delay(.05);}File.WriteAllText(Path.Combine(output,"clip-observed-times.json"),clipFrames.ToString());C("clip_full_run",S.MediaTime>=11.9f);yield return Shot09("clip-finished");yield return Close();
yield return Page("Kết luận");C("unreviewed_rules_unchanged",cfg.Data.Catalog.conclusions.All(r=>!r.reviewed)&&!cfg.Data.Catalog.fallChainReviewed);
foreach(var n in new[]{"Người gửi thư","Có mặt và dàn dựng","Vai trò trong cú ngã","Động cơ"})yield return Click("Khẳng định theo GDD (rubric thử) • "+n);
yield return Click("Xác nhận trung tính");yield return Click("Chốt hồ sơ");C("C_claims_blocked_before_IO",!S.Finalized&&!Directory.Exists(h.Profile));yield return Shot09("C-blocked-review");
foreach(var n in new[]{"Người gửi thư","Có mặt và dàn dựng","Vai trò trong cú ngã","Động cơ"})yield return Click("Chưa đủ chứng minh • "+n);
foreach(var n in new[]{"Người gửi thư","Động cơ"})yield return Click("Lựa chọn khác • chưa nghiệm thu • "+n);
yield return Click("Xác nhận trung tính");yield return Click("Chốt hồ sơ");C("wrong_sender_motive_blocked_before_IO",!S.Finalized&&!Directory.Exists(h.Profile));yield return Shot09("A-wrong-blocked-review");
foreach(var n in new[]{"Người gửi thư","Động cơ"})yield return Click("Chưa đủ chứng minh • "+n);
yield return Close();yield return FGo("market");yield return FWorld("evidence.receipt");yield return Close();yield return Ask10("ha.cargo.receipt");yield return Ask10("ha.channel.paper");yield return FRecord("letter");yield return Board10("market");
yield return FGo("school");yield return Ask10("mai.direction.theatre");yield return FWorld("evidence.letter.mai");yield return Close();yield return Board10("school");
yield return FGo("slope");yield return FWorld("evidence.letter.tung");yield return Close();yield return Board10("slope");
yield return FGo("theatre");yield return FWorld("evidence.henri");yield return Close();yield return Board10("theatre");yield return Page("Mật mã");foreach(var pair in S.GetHenriLookup())yield return Text(pair.pose,pair.letter);yield return Close();
foreach(var id in new[]{"letter","letter.mai","letter.tung"})yield return Decode(id);
yield return FGo("lake");yield return FWorld("evidence.letter.bao");yield return Close();yield return Decode("letter.bao");yield return Ask10("bao.direction.lan");yield return Board10("lake");
yield return FGo("garden");yield return FWorld("evidence.letter.lan");yield return Close();yield return Decode("letter.lan");yield return Board10("garden");
yield return FGo("market");yield return Page("Mật mã");for(int i=0;i<4;i++)yield return Text("Cụm hồi đáp "+(i+1),FullInvestigationLetters.ReplyPhrases[i]);yield return Click("Gửi qua kênh đã biết");C("reply_from_real_UI",S.HasSentReply&&S.GetRecordedReadings().Length==5);yield return Close();
yield return FGo("office");yield return FWorld("actor.office");yield return Click("Xin phép nhận mẫu đối chiếu");yield return Close();yield return Board10("office");yield return FGo("homestay");yield return Board10("homestay");yield return FGo("workshop");yield return Board10("workshop");
yield return Page("Kết luận");yield return Click("Xác nhận trung tính");yield return Shot09("open-ready-before-automatic-writes");C("no_save_load_or_checkpoint",!Directory.Exists(h.Profile));File.WriteAllText(Path.Combine(output,"ending-write-permission-pending.txt"),"Stopped before TryFinalize writes checkpoint/case. No F5/F6, no Save/Load. Full route state exported as evidence only.");
}
static string TrialName10(string s)=>s=="help"?"Thử cứu":s=="hold"?"Giữ dây":s=="hook"?"Móc vướng":s=="wedge"?"Chèn nêm":"Sau sự cố";
}}
