using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using Newtonsoft.Json.Linq;

using ConRoi.PreviewLocal;

namespace ConRoi.Investigation
{
    [InitializeOnLoad] public static class InvestigationDiagnostics
    {
        // DIAG-IO-01: publish closed .pending files by rename to <nonce>.command.json.
        // Immutable per-command inbox; the old faulting mailbox is never polled again.
        const string Root="LocalPreviewEvidence/DIAG_IO_01_20261126/";
        const string LegacyRoot="LocalPreviewEvidence/V37_followup_20261124/";
        static readonly HashSet<string> stopped=new HashSet<string>();
        static readonly HashSet<string> ackAttempted=new HashSet<string>();
        static InvestigationDiagnostics(){EditorApplication.update+=Poll;}
        static void AtomicWrite(string path,string text)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string pending=path+"."+Guid.NewGuid().ToString("N")+".pending";
            File.WriteAllText(pending,text); // handle closed before publication
            if(File.Exists(path))throw new IOException("Refusing to overwrite diagnostic evidence: "+path);
            File.Move(pending,path);
        }
        static void Finish(string nonce,string status,string error=null,string phase=null)
        {
            if(!ackAttempted.Add(nonce))throw new InvalidOperationException("Acknowledgement publication already attempted; preserve files, no retry: "+nonce);
            var ack=new JObject {["nonce"]=nonce,["status"]=status,["utc"]=DateTime.UtcNow.ToString("O"),
                ["code"]="DIAG-IO-01",["receivedCount"]=1};
            if(error!=null)ack["error"]=error;
            if(phase!=null)ack["phase"]=phase;
            if(status=="DONE"){string output=Root+nonce+"/result.json";ack["output"]=output;ack["resultBytes"]=new FileInfo(output).Length;
                using(var stream=File.OpenRead(output))using(var sha=System.Security.Cryptography.SHA256.Create())ack["resultSha256"]=BitConverter.ToString(sha.ComputeHash(stream)).Replace("-","").ToLowerInvariant();}
            AtomicWrite(Root+nonce+"/ack.json",ack.ToString());
        }
        static void Poll()
        {
            if(stopped.Contains("inbox")||EditorApplication.isCompiling||EditorApplication.isUpdating||!Directory.Exists(Root+"inbox"))return;
            string[] commands;
            try { commands=Directory.GetFiles(Root+"inbox","*.command.json").OrderBy(x=>x,StringComparer.Ordinal).ToArray(); }
            catch(IOException e) { if(stopped.Add("inbox"))Debug.LogWarning("DIAG-IO-01 inbox stopped; no retry: "+e.Message); return; }
            if(stopped.Contains("inbox"))return;
            foreach(string path in commands)
            {
                string nonce=Path.GetFileName(path).Replace(".command.json","");
                if(!Regex.IsMatch(nonce,@"\A[A-Za-z0-9_-]{1,96}\z"))
                { if(stopped.Add(path))Debug.LogWarning("DIAG-IO-01 invalid command filename rejected: "+Path.GetFileName(path)); continue; }
                if(stopped.Contains(path))continue;
                // Cache completed receipts after the first read; never replay historical commands.
                if(File.Exists(Root+nonce+"/receipt.json")){stopped.Add(path);continue;}
                // Persist before reading or dispatching. A crash/IO fault never replays the item.
                stopped.Add(path);
                try
                {
                    AtomicWrite(Root+nonce+"/receipt.json",new JObject {["nonce"]=nonce,["state"]="CLAIMED",
                        ["command"]=path,["utc"]=DateTime.UtcNow.ToString("O")}.ToString());
                    string json;
                    using(var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read|FileShare.Delete))
                    using(var reader=new StreamReader(stream))json=reader.ReadToEnd();
                    JObject c;
                    try { c=JObject.Parse(json); }
                    catch(Newtonsoft.Json.JsonException e) { Finish(nonce,"REJECTED",e.Message); continue; }
                    if(c["nonce"]?.Type!=JTokenType.String||c["phase"]?.Type!=JTokenType.String)
                    { Finish(nonce,"REJECTED","Nonce and phase must be strings; no checks executed."); continue; }
                    string phase=(string)c["phase"];
                    bool historical=File.Exists(LegacyRoot+nonce+".json")||
                        SessionState.GetString("Prototype37.Followup.Nonce","")==nonce;
                    if((string)c["nonce"]!=nonce||historical||
                        !new[]{"inventory","console","ui-check","ui-snapshot","world-snapshot","authoring-snapshot","baseline-audit"}.Contains(phase))
                    { Finish(nonce,"REJECTED","Invalid/mismatched/historical nonce or unsupported phase; no checks executed."); continue; }
                    var before=InvestigationValidationChecks.ConsoleSnapshot();
                    JObject data;
                    if(phase=="inventory")data=Inventory();
                    else if(phase=="console")data=new JObject {["console"]=before};
                    else if(phase=="baseline-audit")data=BaselinePublicationAudit.Capture();
                    else if(phase=="world-snapshot")data=PreviewLocalEditor.CaptureWorldForDiagnostics();
                    else if(phase=="authoring-snapshot")data=PreviewLocalEditor.CaptureAuthoringForDiagnostics();
                    else
                    {
                        var t=typeof(InvestigationSession).Assembly.GetType("ConRoi.Investigation.InvestigationPresentationAdapter");
                        var adapter=t?.GetProperty("Current")?.GetValue(null);
                        if(adapter==null)throw new InvalidOperationException("UI adapter not bound");
                        if(phase=="ui-check")data=(JObject)t.GetMethod("EngineChecks").Invoke(adapter,null);
                        else if(phase=="ui-snapshot")data=(JObject)t.GetMethod("SnapshotForChecks").Invoke(adapter,null);
                        else throw new InvalidOperationException("Unknown phase");
                    }
                    data["phase"]=phase;data["unity"]=Application.unityVersion;data["playing"]=Application.isPlaying;
                    data["sceneDirty"]=SceneManager.GetActiveScene().isDirty;data["consoleBefore"]=before;
                    data["consoleAfter"]=InvestigationValidationChecks.ConsoleSnapshot();data["nonce"]=nonce;
                    AtomicWrite(Root+nonce+"/result.json",data.ToString());
                    Finish(nonce,"DONE",null,phase);
                }
                catch(IOException e)
                {
                    // One controlled terminal outcome, never rerun/retry the command.
                    try { if(!File.Exists(Root+nonce+"/ack.json"))Finish(nonce,"FAIL",e.ToString()); }
                    catch(Exception ackError) { Debug.LogWarning("DIAG-IO-01 could not preserve ack; command stopped: "+ackError); }
                    Debug.LogWarning("DIAG-IO-01 stopped "+nonce+"; no retry: "+e);
                }
                catch(Exception e)
                {
                    try { if(!File.Exists(Root+nonce+"/ack.json"))Finish(nonce,"FAIL",e.ToString()); }
                    catch(Exception ackError) { Debug.LogWarning("DIAG-IO-01 could not preserve ack; command stopped: "+ackError); }
                    Debug.LogError("FOLLOWUP37 FAIL "+e);
                }
            }
        }
        static string PathOf(Transform t)=>t.parent?PathOf(t.parent)+"/"+t.name:t.name;
        static JObject Inventory()
        {
            if(Application.isPlaying)throw new InvalidOperationException("Inventory EditMode only");
            var scene=SceneManager.GetActiveScene();var objects=scene.GetRootGameObjects()
                .SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();
            var rows=new JArray();
            var regex=new Regex("clip|phone|media|trial|reconstr|quay|bàn dựng",RegexOptions.IgnoreCase);
            foreach(var t in objects)
            {
                string path=PathOf(t);
                if(!regex.IsMatch(path)&&!t.GetComponent<ConRoi.UI.MechanismView>())continue;
                var scripts=new JArray();
                foreach(var m in t.GetComponents<MonoBehaviour>())
                    scripts.Add(m?new JObject {["type"]=m.GetType().FullName,
                        ["script"]=AssetDatabase.GetAssetPath(MonoScript.FromMonoBehaviour(m)),["enabled"]=m.enabled}:
                        new JObject {["missing"]=true});
                rows.Add(new JObject {["object"]=path,["activeSelf"]=t.gameObject.activeSelf,
                    ["activeHierarchy"]=t.gameObject.activeInHierarchy,["layer"]=t.gameObject.layer,["scripts"]=scripts});
            }
            var cfg=objects.Select(t=>t.GetComponent<ConRoi.Core.GameplayConfiguration>()).FirstOrDefault(x=>x);
            var references=new JObject();
            if(cfg)
            {
                references["configuration"]=PathOf(cfg.transform);
                references["ClipView"]=cfg.ClipView?PathOf(cfg.ClipView.transform):"";
                references["TrialView"]=cfg.TrialView?PathOf(cfg.TrialView.transform):"";
                references["ClipActor"]=cfg.ClipView&&cfg.ClipView.Actor?PathOf(cfg.ClipView.Actor):"";
                references["TrialActor"]=cfg.TrialView&&cfg.TrialView.Actor?PathOf(cfg.TrialView.Actor):"";
            }
            var hits=new JArray();
            var sourceRegex=new Regex(@"\bA1\b|ClipView|TrialView|TryPlayMedia|TrySeekMedia|TrialTimeline|clipBeforeSeen|clipEventSeen|FullCaseModal\.Media|""clip""|""phone""|PreviewLiveTrialKernel");
            foreach(string asset in AssetDatabase.GetAllAssetPaths())
            {
                if(!asset.StartsWith("Assets/")||!(asset.EndsWith(".cs")||asset=="Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset"))continue;
                if(!(asset.StartsWith("Assets/PreviewLocal/")||asset.StartsWith("Assets/Scripts/InvestigationV36R107/")||
                    asset.StartsWith("Assets/ConRoi/Modules/Gameplay/")))continue;
                var lines=File.ReadAllLines(asset);
                for(int i=0;i<lines.Length;i++)if(sourceRegex.IsMatch(lines[i]))
                    hits.Add(new JObject {["file"]=asset,["line"]=i+1,["text"]=lines[i].Trim(),
                        ["outsidePreviewLocal"]=!asset.StartsWith("Assets/PreviewLocal/"),
                        ["classification"]=asset.Contains("/Editor/")||asset.Contains("/Tests/")?"tool_or_test_not_necessarily_active":"runtime_or_data"});
            }
            return new JObject {["status"]="READ_ONLY_INVENTORY",["scene"]=scene.path,["references"]=references,
                ["objects"]=rows,["sourceHits"]=hits,["removedObjects"]=0,["removedFiles"]=0};
        }
    }
}
