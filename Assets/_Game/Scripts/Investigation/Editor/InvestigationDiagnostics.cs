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
        static JObject CheckSynchronizationCore()
        {
            if(Application.isPlaying)throw new InvalidOperationException("Isolated runtime sync checks require Edit Mode.");
            var binding=UnityEngine.Object.FindObjectsByType<InvestigationSessionBinding>(FindObjectsInactive.Include)
                .Single(b=>b.gameObject.scene.IsValid() && b.Configuration && b.Configuration.Data);
            // Constructor copies the catalog. This local runtime/session is never bound to the scene.
            var runtime=new ConRoi.Investigation.V36.R107.FullInvestigationRuntime(binding.Configuration.Data.Catalog);
            var session=new InvestigationSession();var checks=new JArray();
            Action<string,bool> check=(id,ok)=>{checks.Add(new JObject{["id"]=id,["pass"]=ok});if(!ok)throw new InvalidOperationException(id);};
            check("fresh_no_grant",ObservationSynchronization.SynchronizeSelected(runtime,session)==0);
            check("travel_uses_existing_rule",runtime.TryTravel("workshop").Success);
            check("uncollected_cannot_record",!runtime.TryRecordObservation("r03",0).Success);
            check("collect_only_no_grant",runtime.TryCollect("r03").Success && ObservationSynchronization.SynchronizeSelected(runtime,session)==0);
            check("inspect_only_no_grant",runtime.TryInspect("r03").Success && ObservationSynchronization.SynchronizeSelected(runtime,session)==0);
            check("invalid_option_no_grant",!runtime.TryRecordObservation("r03",-1).Success && ObservationSynchronization.SynchronizeSelected(runtime,session)==0);
            check("explicit_option_adds_once",runtime.TryRecordObservation("r03",0).Success && ObservationSynchronization.SynchronizeSelected(runtime,session)==1);
            var record=session.dossier.observations.Single();
            check("identity_source_kind_text",record.id=="r03.obs.0" && record.source=="r03" && record.kind=="observation" && record.text==runtime.GetObservationOptions("r03")[0]);
            check("repeat_deduplicates",runtime.TryRecordObservation("r03",0).Success && ObservationSynchronization.SynchronizeSelected(runtime,session)==0 && session.dossier.observations.Count==1);
            record.source="existing-provenance";
            check("existing_not_overwritten",ObservationSynchronization.SynchronizeSelected(runtime,session)==0 && record.source=="existing-provenance");
            runtime.Cancel();runtime.TryCollect("phone");runtime.TryInspect("phone");runtime.TryRecordObservation("phone",0);
            check("phone_excluded",ObservationSynchronization.SynchronizeSelected(runtime,session)==0 && session.dossier.observations.Count==1);
            runtime.Cancel();check("clip_retired",!runtime.TryCollect("clip").Success && ObservationSynchronization.SynchronizeSelected(runtime,session)==0);
            runtime.TryInspect("r03");string signature=session.dossier.ClaimSignature();session.dossier.finalized=true;
            check("new_legacy_option_after_freeze",runtime.TryRecordObservation("r03",1).Success);
            check("finalized_freezes_canonical",ObservationSynchronization.SynchronizeSelected(runtime,session)==0 && signature==session.dossier.ClaimSignature());
            return new JObject { ["status"]="PASS",["checks"]=checks,
                ["scope"]="Isolated runtime-library synchronization, no live session/source grants or content acceptance" };
        }
        static InvestigationSessionBinding DataBinding()
        {
            if(!Application.isPlaying)throw new InvalidOperationException("Data contract reads require a live session.");
            return UnityEngine.Object.FindObjectsByType<InvestigationSessionBinding>(FindObjectsInactive.Exclude)
                .Single(b=>b.IsBound);
        }
        static JObject CaptureDataContract()
        {
            var b=DataBinding();var runtime=b.GameplayHost.Runtime;
            return new JObject { ["bound"]=b.IsBound,["finalized"]=b.Session.dossier.finalized,
                ["sourceCatalog"]=JArray.FromObject(b.Configuration.Data.Catalog.evidence),
                ["evidence"]=JArray.FromObject(runtime.GetRecords()),
                ["heardStatements"]=JArray.FromObject(runtime.GetHeardStatements()),
                ["recordedStatements"]=JArray.FromObject(runtime.GetRecordedStatements()),
                ["readings"]=JArray.FromObject(runtime.GetRecordedReadings()),
                ["observations"]=JArray.FromObject(b.ReadObservations()),
                ["claims"]=JArray.FromObject(b.ReadClaims()),["notes"]=JArray.FromObject(b.ReadNotes()),
                ["gradeInputSignature"]=b.Session.dossier.ClaimSignature() };
        }
        static JObject CheckDataReaders()
        {
            var b=DataBinding();var before=JsonUtility.ToJson(b.Session.dossier);
            var observations=b.ReadObservations();var claims=b.ReadClaims();var notes=b.ReadNotes();
            if(observations.Length==0 || notes.Length==0 || !claims.Any(c=>c.grounds.Count>0))
                throw new InvalidOperationException("First create observations, a claim ground and a note through native gameplay; this check grants none.");
            foreach(var o in observations) { o.id="copy-only";o.source="copy-only";o.kind="copy-only";o.text="copy-only"; }
            foreach(var c in claims) { c.id="copy-only";c.claim="copy-only";c.grounds.Clear();c.grounds.Add("copy-only"); }
            foreach(var n in notes) { n.hypothesis="copy-only";n.observation="copy-only";n.mark="copy-only"; }
            bool unchanged=before==JsonUtility.ToJson(b.Session.dossier);
            if(!unchanged)throw new InvalidOperationException("Read-copy API changed the canonical dossier.");
            var result=CaptureDataContract();result["status"]="PASS";result["canonicalUnchanged"]=unchanged;
            result["scope"]="Mutate detached reader values only; no observation/claim/note is injected into gameplay.";
            return result;
        }
        static JObject CheckModelContract()
        {
            if(Application.isPlaying) throw new InvalidOperationException("Isolated model checks run in Edit Mode only.");
            var binding=UnityEngine.Object.FindObjectsByType<InvestigationSessionBinding>(FindObjectsInactive.Include)
                .Single(b=>b.gameObject.scene.IsValid() && b.Parameters);
            var results=new JArray();
            foreach(var scenario in MechanismScenarioCatalog.Load().scenarios)
            {
                var parameters=binding.Parameters.parameters.Copy();
                var model=new MechanismSimulation(scenario,parameters);
                var control=new MechanismSimulation(scenario,parameters);
                var first=model.ReadCurrentFrame(); first.angle=-12345;
                bool readerSafe=model.ReadCurrentFrame().angle!=-12345;
                int events=0;
                Action<T9Frame> observe=frame=>{ events++; frame.angle=-12345; frame.dHolder="observer-only"; };
                model.FrameAdvanced+=observe;
                model.Advance(parameters.stepSeconds);control.Advance(parameters.stepSeconds);
                int afterStep=events;
                model.Advance(0);model.Advance(float.NaN);
                bool idleSafe=events==afterStep;
                model.Advance(parameters.runDurationSeconds+1);control.Advance(parameters.runDurationSeconds+1);
                bool payloadSafe=model.Snapshot.frames.All(f=>f.angle!=-12345 && f.dHolder!="observer-only");
                bool stateEqual=JsonUtility.ToJson(model.Snapshot)==JsonUtility.ToJson(control.Snapshot);
                bool countMatches=events==model.Snapshot.frames.Count-1 && events>0;
                var restored=new MechanismSimulation(model.Snapshot);var copy=restored.ReadCurrentFrame();copy.angle=-12345;
                bool restoredSafe=restored.ReadCurrentFrame().angle!=-12345;
                model.FrameAdvanced-=observe;
                bool pass=readerSafe&&idleSafe&&payloadSafe&&stateEqual&&countMatches&&restoredSafe;
                results.Add(new JObject { ["id"]=scenario.id,["readerCopy"]=readerSafe,["idleNoCallback"]=idleSafe,
                    ["subscriberCopy"]=payloadSafe,["stateUnchanged"]=stateEqual,["fixedStepCount"]=countMatches,
                    ["restoredCopy"]=restoredSafe,["events"]=events,["pass"]=pass });
                if(!pass)throw new InvalidOperationException("Model notification contract failed: "+scenario.id);
            }
            return new JObject { ["status"]="PASS",["scope"]="Isolated notification/copy contract; not native gameplay or content approval",["scenarios"]=results };
        }
        static ConRoi.Core.GameplaySessionHost watchedHost;
        static readonly JArray contractEvents = new JArray();
        static void SawLocation(string value) { contractEvents.Add(new JObject { ["event"]="location", ["value"]=value }); }
        static void SawPause(bool value) { contractEvents.Add(new JObject { ["event"]="pause", ["value"]=value }); }
        static void SawModal(ConRoi.Investigation.V36.R107.FullCaseModal value) { contractEvents.Add(new JObject { ["event"]="modal", ["value"]=value.ToString() }); }
        static void SawInteraction(ConRoi.Interaction.InteractionTarget target, ConRoi.Investigation.V36.R107.FullActionResult result)
        {
            contractEvents.Add(new JObject { ["event"]="interaction", ["key"]=target.Key,
                ["id"]=target.StableId, ["location"]=target.LocationId, ["success"]=result.Success });
        }
        static string ObjectPath(Transform item)
        {
            if (!item) return "";
            string path=item.name;
            while(item.parent) { item=item.parent; path=item.name+"/"+path; }
            return path;
        }
        static JObject WatchContracts()
        {
            if(!Application.isPlaying) throw new InvalidOperationException("Start passive contract observation only after entering Play Mode.");
            if(watchedHost) throw new InvalidOperationException("A contract observer is already attached; preserve its record.");
            watchedHost=UnityEngine.Object.FindObjectsByType<ConRoi.Core.GameplaySessionHost>(FindObjectsInactive.Exclude)
                .Single(h=>h.IsInitialized);
            watchedHost.LocationChanged.AddListener(SawLocation);
            watchedHost.PauseChanged.AddListener(SawPause);
            watchedHost.ModalChanged.AddListener(SawModal);
            watchedHost.InteractionCompleted+=SawInteraction;
            return CaptureContracts();
        }
        static JObject CaptureContracts()
        {
            var hosts=new JArray();
            foreach(var h in UnityEngine.Object.FindObjectsByType<ConRoi.Core.GameplaySessionHost>(FindObjectsInactive.Include)
                .Where(h=>h.gameObject.scene.IsValid()))
                hosts.Add(new JObject { ["path"]=ObjectPath(h.transform), ["configured"]=h.IsConfigured,
                    ["initialized"]=h.IsInitialized, ["location"]=h.LocationId, ["modal"]=h.ActiveModal.ToString(),
                    ["paused"]=h.IsPaused, ["worldInput"]=h.WorldInputAvailable,
                    ["locationListeners"]=h.LocationChanged.GetPersistentEventCount(),
                    ["pauseListeners"]=h.PauseChanged.GetPersistentEventCount(),
                    ["modalListeners"]=h.ModalChanged.GetPersistentEventCount() });
            var targets=new JArray();
            foreach(var target in UnityEngine.Object.FindObjectsByType<ConRoi.Interaction.InteractionTarget>(FindObjectsInactive.Include)
                .Where(t=>t.gameObject.scene.IsValid() && (t.InspectionAnchor || t.InteractionPoint)))
            {
                Pose pose;bool hasPose=target.TryGetInspectionPose(out pose);
                targets.Add(new JObject { ["path"]=ObjectPath(target.transform), ["key"]=target.Key,
                    ["id"]=target.StableId, ["location"]=target.LocationId, ["hasPose"]=hasPose,
                    ["anchor"]=ObjectPath(target.InspectionAnchor), ["point"]=ObjectPath(target.InteractionPoint),
                    ["position"]=target.InteractionPosition.ToString("F3"),
                    ["posePosition"]=hasPose?pose.position.ToString("F3"):"",
                    ["poseRotation"]=hasPose?pose.rotation.eulerAngles.ToString("F3"):"" });
            }
            return new JObject { ["hosts"]=hosts, ["spatialTargets"]=targets,
                ["observerAttached"]=watchedHost!=null, ["events"]=contractEvents.DeepClone() };
        }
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
                        !new[]{"inventory","console","ui-check","ui-snapshot","world-snapshot","authoring-snapshot","baseline-audit","contract-watch","contract-snapshot","contract-model-check","contract-data-snapshot","contract-data-reader-check","contract-sync-check"}.Contains(phase))
                    { Finish(nonce,"REJECTED","Invalid/mismatched/historical nonce or unsupported phase; no checks executed."); continue; }
                    var before=InvestigationValidationChecks.ConsoleSnapshot();
                    JObject data;
                    if(phase=="contract-sync-check")data=CheckSynchronizationCore();
                    else if(phase=="contract-data-reader-check")data=CheckDataReaders();
                    else if(phase=="contract-data-snapshot")data=CaptureDataContract();
                    else if(phase=="contract-model-check")data=CheckModelContract();
                    else if(phase=="contract-watch")data=WatchContracts();
                    else if(phase=="contract-snapshot")data=CaptureContracts();
                    else if(phase=="inventory")data=Inventory();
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
