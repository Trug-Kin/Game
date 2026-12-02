using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using System.Globalization;
using UnityEditor;
using UnityEngine;
using Newtonsoft.Json.Linq;
using ConRoi.PreviewLocal.MechTest;
using ConRoi.Investigation;

namespace ConRoi.PreviewLocal.Prototype37Controls
{
    [Serializable] public sealed class DControlCase
    {public string id,actor,setup,fieldEvidenceFit;public bool useM,wedge,startOpen;}
    [Serializable] public sealed class DControlConfig
    {public int version;public string protocol,parameters;public DControlCase[] cases;}
    [Serializable] public sealed class DControlResult
    {
        public string id,actor,setup,observedProbeHolder,finalHolder,manualHypothesis,alternativeInModel;
        public string fieldEvidenceFit="INCONCLUSIVE",hypothesisFit="UNRESOLVED",identity="DECLARED_COUNTERFACTUAL_NOT_IDENTIFIED";
        public bool manualRejected,manualProbePass,mechanicalPass,M_used,wedge;
        public float finalAngle,minClearance,horizontalDistance,distance3D,pathDistance;
        public double probeTime,totalTime;
        public Vector3 tuFinal,providerFinal;
    }
    // Only a separate diagnostic harness; no scene authoring and no profile Save/Load.
    public static class DControlsHarness
    {
        const string Root="LocalPreviewEvidence/V37_controls_20261125/";
        static readonly List<DControlResult> results=new List<DControlResult>();
        static readonly List<string> traces=new List<string>();
        static string output;
        static DControlConfig config;
        static string F(float n)=>n.ToString("R",CultureInfo.InvariantCulture);
        static string D(double n)=>n.ToString("R",CultureInfo.InvariantCulture);
        public static void Begin()
        {
            if(Application.isPlaying||Path.GetFullPath(".")!=@"C:\ConRoi_PREVIEW_LOCAL_20261111")
                throw new InvalidOperationException("Only this preview in EditMode");
            output=SessionState.GetString("DControls.Output","");
            if(!output.StartsWith(Root+"run_",StringComparison.Ordinal)||Directory.Exists(output))
                throw new InvalidOperationException("Fresh explicitly requested output only");
            Directory.CreateDirectory(output);
            config=JsonUtility.FromJson<DControlConfig>(Resources.Load<TextAsset>("Prototype37DControls").text);
            if(config.version!=37||config.cases.Length!=8)throw new InvalidOperationException("Eight predeclared controls required");
            results.Clear();traces.Clear();
            traces.Add("id,phase,time,requestedActor,M_used,wedge,D_holder,D_taut,C_latched,L_angle,tu_x,tu_y,tu_z,provider_x,provider_y,provider_z,clearance");
            DumpConsole("console-controls-before.json");
        }
        public static string ExecuteCase(int index)
        {
            var c=config.cases[index];
            var p=AssetDatabase.LoadAssetAtPath<MechTestConfig>(
                "Assets/PreviewLocal/MechTest/Config/MECH_TEST_ONLY.asset").parameters.Copy();
            // Setup does not pretend a person at P holds D. The request happens after initialization.
            var scenario=new T9Scenario {id=c.id,label=c.id,expected="TEST_ONLY_counterfactual",
                personAtP=c.actor=="TU_AT_P",pull=false,hook=false,lean=true,wedge=c.wedge,startOpen=c.startOpen};
            var kernel=new MechanismSimulation(scenario,p);
            kernel.Snapshot.scenario.pull=true;
            kernel.Advance(p.stepSeconds); // Independent manual probe: M is OFF for every case.
            var probe=kernel.Snapshot.frames.Last();
            bool expectedManual=c.actor=="OTHER_AT_DK";
            bool manualAccepted=probe.rope&&probe.dHolder=="operator@MECH_DK";
            bool manualRejected=!probe.rope&&probe.dHolder=="none";
            bool probePass=expectedManual?manualAccepted:manualRejected;
            kernel.Snapshot.scenario.hook=c.useM;
            while(!kernel.Done)kernel.Advance(p.stepSeconds);
            var last=kernel.Snapshot.frames.Last();
            bool expectedTaut=c.useM||expectedManual;
            bool ropePass=last.rope==expectedTaut&&last.hook==c.useM;
            bool leafPass=c.wedge?last.angle==p.releaseAngle:expectedTaut?last.angle>0: last.angle==0&&last.latched;
            bool sourcePass=last.dHolder==(c.useM?"MECH_M":expectedManual?"operator@MECH_DK":"none");
            float min=kernel.Snapshot.frames.Min(x=>x.clearance);
            bool geometryPass=min>=p.actorRadius&&!kernel.Model.State.fallen;
            var row=new DControlResult {id=c.id,actor=c.actor,setup=c.setup,
                observedProbeHolder=probe.dHolder,finalHolder=last.dHolder,
                manualRejected=manualRejected,manualProbePass=probePass,
                mechanicalPass=probePass&&ropePass&&leafPass&&sourcePass&&geometryPass,
                M_used=last.hook,wedge=c.wedge,finalAngle=last.angle,minClearance=min,
                horizontalDistance=p.HorizontalDistance,distance3D=Vector3.Distance(p.p,p.dk),pathDistance=p.PathDistance,
                probeTime=probe.time,totalTime=kernel.Model.Time,tuFinal=last.tu,providerFinal=last.operatorPosition,
                manualHypothesis=manualAccepted?"SUPPORTED":"CONTRADICTED",
                alternativeInModel=last.angle>0?"SUPPORTED":"CONTRADICTED"};
            results.Add(row);
            foreach(var frame in kernel.Snapshot.frames)
            {
                string phase=frame.time==0?"setup_D_slack":frame.time==probe.time?"manual_probe_M_off":"configured_M_wedge";
                traces.Add(string.Join(",",c.id,phase,D(frame.time),c.actor,frame.hook,c.wedge,frame.dHolder,
                    frame.rope,frame.latched,F(frame.angle),F(frame.tu.x),F(frame.tu.y),F(frame.tu.z),
                    F(frame.operatorPosition.x),F(frame.operatorPosition.y),F(frame.operatorPosition.z),F(frame.clearance)));
            }
            Debug.Log("DCONTROL37 "+JsonUtility.ToJson(row));
            return JsonUtility.ToJson(row);
        }
        public static void WriteReports()
        {
            if(string.IsNullOrEmpty(output))return;
            File.WriteAllText(output+"/per-step.csv",string.Join("\n",traces));
            File.WriteAllText(output+"/per-case.json",InvestigationSerializer.Encode(results));
            var lines=new List<string> {
                "id,actor,M_used,wedge,manualRejected,probeHolder,finalHolder,finalAngle,mechanicalPass,manualHypothesis,alternativeInModel,fieldEvidenceFit,hypothesisFit"};
            lines.AddRange(results.Select(x=>string.Join(",",x.id,x.actor,x.M_used,x.wedge,x.manualRejected,
                x.observedProbeHolder,x.finalHolder,F(x.finalAngle),x.mechanicalPass,x.manualHypothesis,
                x.alternativeInModel,x.fieldEvidenceFit,x.hypothesisFit)));
            File.WriteAllText(output+"/per-case.csv",string.Join("\n",lines));
            DumpConsole("console-controls-after.json");
        }
        public static void DumpConsole(string name)
        {
            var result=new JObject {["counts"]=InvestigationValidationChecks.ConsoleSnapshot()};
            var rows=new JArray();
            var a=typeof(EditorApplication).Assembly;
            var t=a.GetType("UnityEditor.LogEntries");var et=a.GetType("UnityEditor.LogEntry");
            const BindingFlags flags=BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
            try
            {
                var start=t.GetMethod("StartGettingEntries",flags);var end=t.GetMethod("EndGettingEntries",flags);
                var count=t.GetMethod("GetCount",flags);var read=t.GetMethod("GetEntryInternal",flags);
                if(start==null||end==null||count==null||read==null||et==null)throw new MissingMethodException("Console enumeration");
                start.Invoke(null,null);
                try
                {
                    int n=(int)count.Invoke(null,null);
                    for(int i=0;i<n;i++)
                    {
                        var entry=Activator.CreateInstance(et,true);var args=new object[]{i,entry};read.Invoke(null,args);entry=args[1];
                        var item=new JObject {["index"]=i};
                        foreach(var field in new[]{"message","mode","file","line"})
                        {
                            var f=et.GetField(field,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic);
                            var p=et.GetProperty(field,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic);
                            var value=f!=null?f.GetValue(entry):p?.GetValue(entry);
                            item[field]=value==null?JValue.CreateNull():JToken.FromObject(value);
                        }
                        rows.Add(item);
                    }
                }
                finally{end.Invoke(null,null);}
                result["status"]="DIRECT_CONSOLE_READ";
            }
            catch(Exception ex){result["status"]="INCONCLUSIVE";result["enumerationError"]=ex.ToString();}
            result["entries"]=rows;
            File.WriteAllText(Root+name,result.ToString());
        }
    }
}
