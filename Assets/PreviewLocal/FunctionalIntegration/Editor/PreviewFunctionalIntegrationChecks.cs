using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Newtonsoft.Json.Linq;
using ConRoi.Investigation.V36.R107;
using ConRoi.PreviewLocal.MechTest;
using ConRoi.PreviewLocal.FunctionalIntegration;

namespace ConRoi.PreviewLocal
{
    [InitializeOnLoad] public static partial class PreviewFunctionalIntegrationChecks
    {
        const string Command="LocalPreviewEvidence/FunctionalIntegration/command.json";
        const string Ack="LocalPreviewEvidence/FunctionalIntegration/ack.json";
        static readonly List<object> rows=new List<object>();
        static string output;
        static int traceNumber;
        static PreviewFunctionalIntegrationChecks(){EditorApplication.update+=Poll;}
        static void Poll()
        {
            if(EditorApplication.isCompiling||EditorApplication.isUpdating||!File.Exists(Command))return;
            var c=JObject.Parse(File.ReadAllText(Command));string nonce=(string)c["nonce"];
            if(string.IsNullOrEmpty(nonce)||SessionState.GetString("PreviewFunctional.LastCommand","")==nonce)return;
            if(File.Exists(Ack)&&(string)JObject.Parse(File.ReadAllText(Ack))["nonce"]==nonce)return;
            SessionState.SetString("PreviewFunctional.LastCommand",nonce);
            File.WriteAllText(Ack,new JObject {["nonce"]=nonce,["status"]="IN_PROGRESS_NO_AUTOMATIC_RETRY"}.ToString());
            rows.Clear();traceNumber=0;
            try
            {
                string root=Path.GetFullPath(Path.Combine(Application.dataPath,".."));
                if(!string.Equals(root,@"C:\ConRoi_PREVIEW_LOCAL_20261111",StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Wrong preview project");
                output=Path.GetFullPath((string)c["output"]);
                if(!output.StartsWith(root+@"\LocalPreviewEvidence\FunctionalIntegration\",StringComparison.OrdinalIgnoreCase)||
                    Directory.Exists(output))throw new InvalidOperationException("Use a fresh evidence directory");
                Directory.CreateDirectory(output);
                if((string)c["phase"]=="B3")RunB3();
                else if((string)c["phase"]=="B3-play")RunB3Play();
                else throw new InvalidOperationException("Phase not installed");
                File.WriteAllText(Path.Combine(output,"results.json"),new JObject {
                    ["unity"]=Application.unityVersion,["mode"]=Application.isPlaying?"PlayMode":"EditMode",
                    ["scope"]="Engine API + live immutable kernel; not natural player or forensic proof",
                    ["status"]="PASS",["checks"]=JArray.FromObject(rows)}.ToString());
                File.WriteAllText(Ack,new JObject {["nonce"]=nonce,["status"]="PASS",["output"]=output}.ToString());
                Debug.Log("Functional B3 engine checks PASS: "+output);
            }
            catch(Exception e)
            {
                if(!string.IsNullOrEmpty(output)&&Directory.Exists(output))
                    File.WriteAllText(Path.Combine(output,"failure.json"),new JObject {["status"]="FAIL",
                        ["exception"]=e.ToString(),["checks"]=JArray.FromObject(rows)}.ToString());
                File.WriteAllText(Ack,new JObject {["nonce"]=nonce,["status"]="FAIL",["error"]=e.ToString()}.ToString());
                Debug.LogError("Functional engine checks FAIL: "+e);
            }
        }
        static void Check(string id,bool pass)
        {
            rows.Add(new {id,pass});
            if(!pass)throw new InvalidOperationException(id);
        }
        static void Must(FullActionResult r)
        {if(!r.Success)throw new InvalidOperationException(r.Code+": "+r.Message);}
        static FullCaseCatalog Catalog()=>AssetDatabase.LoadAssetAtPath<ConRoi.Investigation.InvestigationData>(
            "Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset").Catalog;
        static MechParameters Parameters()=>AssetDatabase.LoadAssetAtPath<MechTestConfig>(
            "Assets/PreviewLocal/MechTest/Config/MECH_TEST_ONLY.asset").parameters.Copy();
        static FullInvestigationRuntime Fresh()
        {
            var s=new FullInvestigationRuntime(Catalog());s.EnableFunctionalPreview(Parameters());return s;
        }
        static void CompleteTrial(FullInvestigationRuntime s,string id,bool clear)
        {
            s.SetModal(FullCaseModal.Reconstruction);Must(s.TryStartTrial(id));bool cleared=false;
            for(int i=0;i<1000&&s.TrialRunning;i++)
            {
                s.Advance(.1f);
                if(clear&&!cleared&&s.TrialTime>6&&s.LivePreviewTrial.CanClear &&
                    (id!="hook" || s.TrialState.angle==0))
                {Must(s.TryClearHolds());cleared=true;}
            }
            Check(id+"_finite_protocol_finished",!s.TrialRunning);
            Check(id+"_view_uses_kernel",s.TrialState.angle==s.LivePreviewTrial.Model.State.angle &&
                s.TrialState.latched==s.LivePreviewTrial.Model.State.latched);
            File.WriteAllText(Path.Combine(output,(++traceNumber).ToString("D3")+"_"+id+(clear?"_cleared":"")+".json"),
                JsonUtility.ToJson(s.LivePreviewTrial.Snapshot,true));
        }
        static void RunB3Play()
        {
            Check("play_mode",Application.isPlaying);
            var binding=UnityEngine.Object.FindAnyObjectByType<ConRoi.Investigation.InvestigationSessionBinding>();
            Check("main_binding_present",binding!=null && binding.IsBound);
            var runtime=binding.Configuration.Host.Runtime;
            Check("world_board_live_kernel",runtime.FunctionalPreviewEnabled && runtime.LivePreviewTrial!=null);
            Check("fresh_profile_only",Path.GetFileName(binding.Configuration.Host.Profile).StartsWith("functional_v1_",StringComparison.Ordinal));
            Check("no_profile_io_in_B3",!Directory.Exists(binding.Configuration.Host.Profile));
            Check("view_state_matches_kernel",runtime.TrialState.angle==runtime.LivePreviewTrial.Model.State.angle);
            Check("distinct_clip_actor_unchanged",binding.Configuration.TrialView.Actor!=binding.Configuration.ClipView.Actor);
            File.WriteAllText(Path.Combine(output,"live-kernel.json"),JsonUtility.ToJson(runtime.LivePreviewTrial.Snapshot,true));
            File.WriteAllText(Path.Combine(output,"runtime.json"),runtime.ExportStateJson());
        }
        static void RunB3()
        {
            Check("edit_mode",!Application.isPlaying);
            Check("review_flags_stay_false",Catalog().testOnly &&
                Catalog().conclusions.All(r=>!r.reviewed)&&!Catalog().fallChainReviewed);
            foreach(string id in new[]{"release","help","hold","hook","wedge","after"})
            {
                var s=Fresh();CompleteTrial(s,id,id=="hold"||id=="hook"||id=="wedge");
                Check(id+"_one_record",JObject.Parse(s.ExportStateJson())["trials"].Count()==1);
                Check(id+"_claim_not_automatically_proven",s.GetConclusions().All(d=>d.claim==""));
                if(id=="hook")Check("hook_returns_L_before_D_slack",
                    s.LivePreviewTrial.Snapshot.frames.Any(f=>f.hook&&f.angle==0&&!f.latched));
                if(id=="wedge")Check("wedge_is_explicit_contact",
                    s.LivePreviewTrial.Snapshot.frames.Any(f=>f.wedge&&!f.rope&&!f.hook&&f.angle>0));
            }
            var repeat=Fresh();CompleteTrial(repeat,"release",false);
            string first=JsonUtility.ToJson(repeat.LivePreviewTrial.Snapshot);
            CompleteTrial(repeat,"release",false);
            Check("reset_repeat_deterministic",first==JsonUtility.ToJson(repeat.LivePreviewTrial.Snapshot));
            Check("repeat_no_duplicate_record",JObject.Parse(repeat.ExportStateJson())["trials"].Count()==1);
            var paused=Fresh();paused.SetModal(FullCaseModal.Reconstruction);Must(paused.TryStartTrial("release"));
            paused.Advance(.4f);float tick=paused.TrialTime;
            paused.SetPaused(true);paused.Advance(4);Check("global_pause_stops_kernel",paused.TrialTime==tick);
            paused.SetPaused(false);paused.Cancel();paused.Advance(4);
            Check("leaving_modal_stops_kernel",paused.TrialTime==tick);
            paused.SetModal(FullCaseModal.Reconstruction);paused.Advance(.1f);
            Check("resume_without_catchup",paused.TrialTime>tick&&paused.TrialTime<tick+.11f);
            Check("four_conclusions_open_without_evidence",paused.GetConclusions().Length==4 &&
                paused.GetConclusions().All(d=>d.claim==""));
            Check("no_unviewed_clip_ground",!paused.GetAvailableGrounds().Any(g=>g.id=="clip"));
        }
    }
}
