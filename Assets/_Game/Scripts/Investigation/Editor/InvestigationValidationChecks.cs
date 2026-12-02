using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Newtonsoft.Json.Linq;
using ConRoi.Investigation.V36.R107;
using ConRoi.PreviewLocal.MechTest;

using ConRoi.PreviewLocal;

namespace ConRoi.Investigation
{
    [InitializeOnLoad] public static class InvestigationValidationChecks
    {
        const string Root="LocalPreviewEvidence/V37_20261124/";
        static readonly List<object> checks=new List<object>();
        static InvestigationValidationChecks(){EditorApplication.update+=Poll;}
        public static JObject ConsoleSnapshot()
        {
            var t=typeof(EditorApplication).Assembly.GetType("UnityEditor.LogEntries");
            var m=t?.GetMethod("GetCountsByType",BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic);
            if(m==null)return new JObject {["status"]="NOT RUN"};
            var args=new object[]{0,0,0};m.Invoke(null,args);
            return new JObject {["errors"]=Convert.ToInt32(args[0]),["warnings"]=Convert.ToInt32(args[1]),["logs"]=Convert.ToInt32(args[2])};
        }
        static void Check(string id,bool value)
        {
            checks.Add(new{id,value});if(!value)throw new InvalidOperationException(id);
        }
        static void Poll()
        {
            if(EditorApplication.isCompiling||EditorApplication.isUpdating||!File.Exists(Root+"command.json"))return;
            var c=JObject.Parse(File.ReadAllText(Root+"command.json"));string nonce=(string)c["nonce"];
            if(string.IsNullOrEmpty(nonce)||SessionState.GetString("Prototype37.Command","")==nonce)return;
            if(File.Exists(Root+"ack.json")&&(string)JObject.Parse(File.ReadAllText(Root+"ack.json"))["nonce"]==nonce)return;
            SessionState.SetString("Prototype37.Command",nonce);
            File.WriteAllText(Root+"ack.json",new JObject {["nonce"]=nonce,["status"]="RUNNING_NO_RETRY"}.ToString());
            string phase=(string)c["phase"],output=Root+nonce;
            if(phase=="B5"&&File.Exists(Root+"B5_STOPPED_NO_RETRY.json"))
            {
                File.WriteAllText(Root+"ack.json",new JObject {["nonce"]=nonce,["status"]="BLOCKED_NO_RETRY",
                    ["reason"]="Preserved first B5 failure; IO-OPEN-01 OPEN"}.ToString());
                return;
            }
            var before=ConsoleSnapshot();checks.Clear();
            try
            {
                if(Path.GetFullPath(".").TrimEnd('\\')!=@"C:\ConRoi_PREVIEW_LOCAL_20261111")throw new InvalidOperationException("Wrong project");
                Directory.CreateDirectory(output);
                if(phase=="Inspect"){Check("editor_not_compiling",!EditorApplication.isCompiling);}
                else if(phase=="T9")T9(output);
                else if(phase=="B4")B4();
                else if(phase=="B5")B5(output);
                else throw new InvalidOperationException("Unknown check phase");
                var result=new JObject {["status"]="PASS",["phase"]=phase,["scope"]="Engine API checks, not natural player or content review",
                    ["unity"]=Application.unityVersion,["playMode"]=Application.isPlaying,["checks"]=JArray.FromObject(checks),
                    ["consoleBefore"]=before,["consoleAfter"]=ConsoleSnapshot()};
                File.WriteAllText(output+"/results.json",result.ToString());
                File.WriteAllText(Root+"ack.json",new JObject {["nonce"]=nonce,["status"]="PASS",["output"]=output}.ToString());
                Debug.Log("Investigation validation "+phase+" engine API checks PASS "+output);
            }
            catch(Exception e)
            {
                File.WriteAllText(output+"/failure.json",new JObject {["status"]="FAIL",["error"]=e.ToString(),
                    ["checks"]=JArray.FromObject(checks),["consoleBefore"]=before,["consoleAfter"]=ConsoleSnapshot()}.ToString());
                File.WriteAllText(Root+"ack.json",new JObject {["nonce"]=nonce,["status"]="FAIL",["error"]=e.ToString()}.ToString());
                Debug.LogError("Investigation validation FAIL; stop step: "+e);
            }
        }
        static MechParameters Parameters()=>AssetDatabase.LoadAssetAtPath<MechTestConfig>(
            "Assets/PreviewLocal/MechTest/Config/MECH_TEST_ONLY.asset").parameters.Copy();
        static FullInvestigationRuntime Fresh()
        {
            var s=new FullInvestigationRuntime(AssetDatabase.LoadAssetAtPath<ConRoi.Investigation.InvestigationData>(
                "Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset").Catalog);
            s.EnableInvestigationModel();return s;
        }
        static void T9(string output)
        {
            var d=MechanismScenarioCatalog.Load();var p=Parameters();
            Check("exactly_eight_data_scenarios",d.scenarios.Length==8);
            foreach(var scenario in d.scenarios)
            {
                var model=new MechanismSimulation(scenario,p);
                var fast=new MechanismSimulation(scenario,p);
                while(!model.Done)model.Advance(p.stepSeconds);
                fast.Advance(p.runDurationSeconds+1);
                var v=model.Snapshot;var s=model.Model.State;
                Check(scenario.id+"_fast_forward_same_steps_and_outcome",
                    JsonUtility.ToJson(v)==JsonUtility.ToJson(fast.Snapshot));
                Check(scenario.id+"_no_freefall_and_no_body_penetration",!s.fallen&&
                    v.frames.All(f=>f.clearance+1e-5f>=p.actorRadius&&Mathf.Abs(f.tu.y-p.galleryHeight)<.001f));
                switch(scenario.id)
                {
                    case "T9-01":case "T9-08":Check(scenario.id+"_closed_latched_no_D",s.angle==0&&s.latched&&!s.ropeTaut);break;
                    case "T9-02":Check("T9-02_open_marker_crosses",s.angle>0&&!s.latched&&v.frames.Any(f=>f.markerAcross));break;
                    case "T9-03":Check("T9-03_closed_but_unlatched_while_taut",s.angle==0&&!s.latched&&s.ropeTaut);break;
                    case "T9-04":Check("T9-04_finite_return_then_latch",s.latched&&s.angle==0&&v.t0>=0&&v.t1>v.t0&&v.t2>v.t1&&v.t3>=v.t2);
                        Check("T9-04_multiple_return_positions",v.frames.Select(f=>f.angle).Distinct().Count()>2);break;
                    case "T9-05":Check("T9-05_explicit_body_force_holds",s.angle>0&&!s.latched&&!s.ropeTaut&&s.bodyContact);break;
                    case "T9-06":Check("T9-06_M_holds_without_person",s.ropeTaut&&s.hook&&v.frames.Last().dHolder=="MECH_M");break;
                    case "T9-07":Check("T9-07_wedge_explicit_reaction",s.angle==p.releaseAngle&&!s.ropeTaut);break;
                }
                File.WriteAllText(output+"/"+scenario.id+".json",JsonUtility.ToJson(v,true));
            }
            var release=new MechanismSimulation(d.scenarios[2],p);release.Advance(1);release.Release();
            while(!release.Done)release.Advance(p.stepSeconds);
            Check("T9-03_manual_release_completes_return_latch",release.Model.State.latched);
            File.WriteAllText(output+"/T9-03-manual-release.json",JsonUtility.ToJson(release.Snapshot,true));
            var continuing=new MechanismSimulation(d.scenarios[4],p);
            continuing.Advance(p.runDurationSeconds+1);
            float angle=continuing.Model.State.angle;
            continuing.ClearHolds();continuing.Release();
            Check("release_after_fast_forward_never_closes_instantly",continuing.Model.State.angle==angle&&!continuing.Done);
            while(!continuing.Done)continuing.Advance(p.stepSeconds);
            Check("release_after_fast_forward_completes_finite_motion",continuing.Model.State.angle==0&&continuing.Model.State.latched);
            File.WriteAllText(output+"/T9-after-fast-forward-release.json",JsonUtility.ToJson(continuing.Snapshot,true));
            Check("review_flags_not_changed",!AssetDatabase.LoadAssetAtPath<ConRoi.Investigation.InvestigationData>(
                "Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset").Catalog.fallChainReviewed);
        }
        static InvestigationDossier Fixture()
        {
            var d=new InvestigationDossier();
            foreach(var id in ConclusionEvaluator.Fall.Distinct())
                d.observations.Add(new ObservationRecord{id=id,kind="observation",source="TEST FIXTURE ONLY:"+id,text=id});
            foreach(var c in d.claims){c.claim="khai";c.grounds.AddRange(c.id=="presence"?ConclusionEvaluator.Presence:ConclusionEvaluator.Fall);}
            return d;
        }
        static string Grade(InvestigationDossier d)=>JsonUtility.ToJson(ConclusionEvaluator.Evaluate(
            new ConclusionEvaluationInput {claims=d.claims,observations=d.observations}));
        static void B4()
        {
            var d=Fixture();string baseline=Grade(d);Check("complete_fixture_C",baseline.Contains("\"ending\":\"C\""));
            var random=new System.Random(37);
            foreach(string mode in new[]{"blank","mâu thuẫn","phù hợp","chưa phân biệt","random"})
            {
                d.notes.Clear();
                if(mode!="blank")for(int h=1;h<=8;h++)foreach(var observation in d.observations)
                    d.Note("H-"+h.ToString("D2"),observation.id,
                        mode=="random"?new[]{"mâu thuẫn","phù hợp","chưa phân biệt"}[random.Next(3)]:mode);
                Check("T10_all_marks_"+mode+"_ending_and_each_claim_invariant",Grade(d)==baseline);
            }
            foreach(string mark in new[]{"chưa phân biệt","mâu thuẫn","phù hợp"})
            {d.notes.Clear();d.Note("opened_before_fall",d.observations[0].id,mark);Check("section14_abc_"+mark,Grade(d)==baseline);}
            Check("grader_input_has_no_notes_fields",typeof(ConclusionEvaluationInput).GetFields().All(f=>f.Name=="claims"||f.Name=="observations"));
            d=Fixture();d.claims[1].claim="tu";Check("wrong_fall_A_sai",Grade(d).Contains("A-sai"));
            d=Fixture();d.claims[1].grounds.Remove("T7.box");Check("missing_required_ground_A_sai",Grade(d).Contains("A-sai"));
            d=Fixture();d.claims[1].claim="";Check("unproven_A_treo",Grade(d).Contains("A-treo"));
            d=Fixture();Check("optional_motive_sender_absent_C",Grade(d).Contains("\"ending\":\"C\""));
            d=Fixture();d.observations.Add(new ObservationRecord{id="optional.sender.wrong",source="fixture",kind="hypothesis"});
            d.observations.Add(new ObservationRecord{id="optional.motive.wrong",source="fixture",kind="hypothesis"});
            Check("wrong_letter_motive_not_death_arrest_or_grade",Grade(d)==baseline);
        }
        static void B5(string output)
        {
            Check("IO_not_stopped_before_test",!InvestigationProfileStore.IoStopped);
            var d=MechanismScenarioCatalog.Load();var p=Parameters();var runtime=Fresh();
            Check("B5_travel_to_workshop",runtime.TryTravel("workshop").Success);
            Check("B5_collect_slide",runtime.TryCollect("slide").Success);
            Check("B5_inspect_slide",runtime.TryInspect("slide").Success);
            Check("B5_record_single_observation",runtime.TryRecordObservation("slide",0).Success);
            runtime.Cancel();
            foreach(string point in new[]{"mid_T9","mid_dossier","T10"})
            {
                var k=new MechanismSimulation(d.scenarios[3],p);k.Advance(.6f);
                var s=new InvestigationSession {baseState=runtime.ExportStateJson(),mechanism=k.Snapshot,running=true};
                s.dossier=Fixture();s.dossier.claims[1].claim="";
                s.page=point=="mid_dossier"?"Hồ sơ":point=="T10"?"T10":"T9";
                s.running=point=="mid_T9";
                if(point=="mid_dossier")s.dossier.confirmation=s.dossier.ClaimSignature();
                if(point=="T10")
                {
                    s.dossier.Note("opened_before_fall",s.dossier.observations[0].id,"chưa phân biệt");
                    s.dossier.Note("H-01",s.dossier.observations[1].id,"mâu thuẫn");
                    s.dossier.Note("H-02",s.dossier.observations[2].id,"phù hợp");
                }
                var profile=Path.GetFullPath("PreviewProfiles/prototype37_"+Guid.NewGuid().ToString("N"));
                var store=new InvestigationProfileStore(profile);
                Check(point+"_new_profile_commit",store.Save(s));
                runtime.Cancel();Check(point+"_mutate_after_save",runtime.TryCollect("r03").Success);
                Check(point+"_load_once",store.Load(out var loaded));
                Check(point+"_exact_payload",JsonUtility.ToJson(s)==JsonUtility.ToJson(loaded));
                var resumed=new MechanismSimulation(loaded.mechanism);
                while(!k.Done)k.Advance(p.stepSeconds);
                while(!resumed.Done)resumed.Advance(p.stepSeconds);
                Check(point+"_same_future_ticks_and_state",JsonUtility.ToJson(k.Snapshot)==JsonUtility.ToJson(resumed.Snapshot));
                runtime.RestoreInvestigationBaseState(loaded.baseState);
                Check(point+"_no_extra_evidence_or_unseen_content",runtime.ExportStateJson()==loaded.baseState&&
                    runtime.GetRecords().Length==1&&!runtime.HasEvidence("r03")&&runtime.HasRecordedObservation("slide",0));
                File.WriteAllText(output+"/"+point+".json",new JObject {["profile"]=profile,["committed"]=store.LastCommitted,
                    ["state"]=JObject.Parse(JsonUtility.ToJson(loaded))}.ToString());
            }
        }
    }
}
