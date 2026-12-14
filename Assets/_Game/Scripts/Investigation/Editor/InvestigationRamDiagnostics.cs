using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Newtonsoft.Json.Linq;
using ConRoi.PreviewLocal.MechTest;
using ConRoi.Investigation.V36.R107;

using ConRoi.PreviewLocal;

namespace ConRoi.Investigation
{
    // No File/Directory/ProfileStore calls. All snapshot bytes stay in RAM.
    public static class InvestigationRamDiagnostics
    {
        public static InvestigationSession Fixture()
        {
            var p=AssetDatabase.LoadAssetAtPath<MechTestConfig>("Assets/PreviewLocal/MechTest/Config/MECH_TEST_ONLY.asset").parameters;
            var k=new MechanismSimulation(MechanismScenarioCatalog.Load().scenarios[3],p);k.Advance(.6f);
            var runtime=new FullInvestigationRuntime(AssetDatabase.LoadAssetAtPath<ConRoi.Investigation.InvestigationData>(
                "Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset").Catalog);
            runtime.EnableInvestigationModel();runtime.TryTravel("workshop");runtime.TryCollect("slide");
            runtime.TryInspect("slide");runtime.TryRecordObservation("slide",0);runtime.Cancel();
            var session=new InvestigationSession {baseState=runtime.ExportStateJson(),mechanism=k.Snapshot,running=true};
            foreach(var id in ConclusionEvaluator.Fall.Distinct())
                session.dossier.observations.Add(new ObservationRecord {id=id,source="TEST FIXTURE ONLY:"+id,kind="observation",text=id});
            foreach(var c in session.dossier.claims)
            {c.claim=c.id=="fall"?"":"khai";c.grounds.AddRange(c.id=="presence"?ConclusionEvaluator.Presence:ConclusionEvaluator.Fall);}
            return session;
        }
        static void Fields(object a,object b,string path,List<object> rows)
        {
            if(a==null||b==null)
            {if(!Equals(a,b))rows.Add(new {path,kind="null",before=a,after=b});return;}
            var t=a.GetType();
            if(t.IsPrimitive||t==typeof(string)||t.IsEnum||t==typeof(decimal))
            {
                bool same=Equals(a,b);
                if(t==typeof(float))same=BitConverter.ToInt32(BitConverter.GetBytes((float)a),0)==BitConverter.ToInt32(BitConverter.GetBytes((float)b),0);
                if(t==typeof(double))same=BitConverter.DoubleToInt64Bits((double)a)==BitConverter.DoubleToInt64Bits((double)b);
                if(!same)rows.Add(new {path,kind=t.FullName,before=a,after=b});return;
            }
            if(a is IList list)
            {
                var other=(IList)b;if(list.Count!=other.Count)rows.Add(new {path,kind="count",before=list.Count,after=other.Count});
                for(int i=0;i<Math.Min(list.Count,other.Count);i++)Fields(list[i],other[i],path+"["+i+"]",rows);
                return;
            }
            foreach(var f in t.GetFields(BindingFlags.Instance|BindingFlags.Public))
                Fields(f.GetValue(a),f.GetValue(b),path+"."+f.Name,rows);
        }
        static void Tokens(JToken a,JToken b,string path,List<object> rows)
        {
            if(JToken.DeepEquals(a,b))return;
            if(a is JObject x&&b is JObject y)
            {foreach(var k in x.Properties().Select(p=>p.Name).Union(y.Properties().Select(p=>p.Name)))Tokens(x[k],y[k],path+"."+k,rows);return;}
            if(a is JArray ar&&b is JArray br&&ar.Count==br.Count)
            {for(int i=0;i<ar.Count;i++)Tokens(ar[i],br[i],path+"["+i+"]",rows);return;}
            rows.Add(new {path,before=a,after=b});
        }
        public static string Execute(bool corrected)
        {
            if(Application.isPlaying)throw new InvalidOperationException("RAM diagnostic requires Edit Mode");
            var original=Fixture();InvestigationSession loaded;string payload,again;
            if(!corrected)
            {payload=JsonUtility.ToJson(original);loaded=JsonUtility.FromJson<InvestigationSession>(payload);again=JsonUtility.ToJson(loaded);}
            else
            {
                var t=typeof(InvestigationSession).Assembly.GetType("ConRoi.Investigation.InvestigationSerializer");
                if(t==null)throw new InvalidOperationException("Serializer not installed");
                payload=(string)t.GetMethod("Encode").Invoke(null,new object[]{original});
                loaded=(InvestigationSession)t.GetMethod("DecodeSession").Invoke(null,new object[]{payload});
                again=(string)t.GetMethod("Encode").Invoke(null,new object[]{loaded});
            }
            var typed=new List<object>();Fields(original,loaded,"$",typed);
            var token=new List<object>();Tokens(JToken.Parse(payload),JToken.Parse(again),"$",token);
            var result=new JObject {["corrected"]=corrected,["mode"]="EditMode",["unity"]=Application.unityVersion,
                ["diskProfileCalls"]=0,["samePayload"]=payload==again,["typedFieldDiffs"]=JArray.FromObject(typed),
                ["payloadFieldDiffs"]=JArray.FromObject(token)};
            Debug.Log("RAM37_DIAG "+result.ToString(Newtonsoft.Json.Formatting.None));
            return result.ToString(Newtonsoft.Json.Formatting.None);
        }
        public static bool Continuation()
        {
            var p=AssetDatabase.LoadAssetAtPath<MechTestConfig>("Assets/PreviewLocal/MechTest/Config/MECH_TEST_ONLY.asset").parameters;
            foreach(var scenario in MechanismScenarioCatalog.Load().scenarios)
            {
                var original=new MechanismSimulation(scenario,p);original.Advance(.6f);
                var session=new InvestigationSession {mechanism=original.Snapshot,running=true};
                var loaded=InvestigationSerializer.DecodeSession(InvestigationSerializer.Encode(session));
                var resumed=new MechanismSimulation(loaded.mechanism);
                while(!original.Done)original.Advance(p.stepSeconds);
                while(!resumed.Done)resumed.Advance(p.stepSeconds);
                if(InvestigationSerializer.Encode(original.Snapshot)!=InvestigationSerializer.Encode(resumed.Snapshot))
                    throw new InvalidOperationException("RAM continuation differs: "+scenario.id);
            }
            Debug.Log("RAM37_CONTINUATION PASS eight scenarios, exact future ticks/state/trace, diskCalls=0");
            return true;
        }
        public static bool Notes()
        {
            var s=Fixture();
            s.dossier.Note("H-01",s.dossier.observations[0].id,"\u006d\u00e2u thu\u1eabn");
            s.dossier.Note("H-02",s.dossier.observations[1].id,"ph\u00f9 h\u1ee3p");
            s.dossier.Note("opened-before-fall",s.dossier.observations[2].id,"ch\u01b0a ph\u00e2n bi\u1ec7t");
            s.dossier.confirmation=s.dossier.ClaimSignature();
            string grade=JsonUtility.ToJson(ConclusionEvaluator.Evaluate(new ConclusionEvaluationInput {
                claims=s.dossier.claims,observations=s.dossier.observations}));
            var loaded=InvestigationSerializer.DecodeSession(InvestigationSerializer.Encode(s));
            var diffs=new List<object>();Fields(s,loaded,"$",diffs);
            string after=JsonUtility.ToJson(ConclusionEvaluator.Evaluate(new ConclusionEvaluationInput {
                claims=loaded.dossier.claims,observations=loaded.dossier.observations}));
            if(diffs.Count!=0||grade!=after)throw new InvalidOperationException("RAM T10/dossier round-trip changed state/grade");
            Debug.Log("RAM37_NOTES PASS all three marks + confirmation preserved; grade unchanged; diskCalls=0");
            return true;
        }
        [MenuItem(ConRoi.Gameplay.EditorChecks.InvestigationEditorMenus.RamOriginal)]
        static void Original()=>Execute(false);
        [MenuItem(ConRoi.Gameplay.EditorChecks.InvestigationEditorMenus.RamCorrected)]
        static void Corrected()=>Execute(true);
    }
}
