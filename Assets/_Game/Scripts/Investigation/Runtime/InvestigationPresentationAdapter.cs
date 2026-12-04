#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Newtonsoft.Json.Linq;
using ConRoi.PreviewLocal;
using ConRoi.PreviewLocal.MechTest;
using ConRoi.Investigation.V36.R107;

namespace ConRoi.Investigation
{
    // UI-only overlay on the existing host; all legacy assets remain authored.
    // No ProfileStore, File, Directory or disk Save/Load calls.
    public sealed class InvestigationPresentationAdapter
    {
        public static InvestigationPresentationAdapter Current {get;private set;}
        public InvestigationSession Session {get;private set;}=new InvestigationSession();
        public MechanismSimulation Kernel {get;private set;}
        readonly ConRoi.Core.GameplayConfiguration config;
        readonly MechParameters parameters;
        readonly MechanismScenarioCatalog definition;
        readonly ConRoi.UI.HypothesisBoardUI notesView;
        readonly ConRoi.UI.MechanismBoardUI mechanismView;
        readonly ConRoi.UI.ConclusionPanelUI claimsView;
        int selectedDraft;
        string selectedDraftObservation="";
        readonly Action<Rect> legacyDraw;
        readonly Action<string> legacyCommand;
        string ram="",notice="",selectedObservation="";
        int selectedHypothesis;
        bool notesConfigurationErrorReported;
        bool mechanismConfigurationErrorReported;
        bool claimsConfigurationErrorReported;
        readonly string[] hypotheses={
            "Vấp dây qua lan can đóng","Chốt hoặc hồi hỏng","Tư tự dùng M",
            "Tư tự mở L không cần D","Mở sẵn rồi buông dây, rời đi",
            "Khải giữ D mở trước, Tư ngã sau","Người chỉ tới sau ngã",
            "Khải giữ D khi Tư dựa rồi dàn dựng","Vật chèn, điểm giữ khác hoặc đồng phạm"};
        public FullInvestigationRuntime Runtime=>config.Host.Runtime;
        public string PresentationNotice=>notice;
        public InvestigationPresentationAdapter(ConRoi.Core.GameplayConfiguration cfg,MechParameters p,ConRoi.UI.HypothesisBoardUI notesView=null,ConRoi.UI.MechanismBoardUI mechanismView=null,ConRoi.UI.ConclusionPanelUI claimsView=null)
        {
            config=cfg;parameters=p.Copy();definition=MechanismScenarioCatalog.Load();
            this.notesView=notesView;
            this.mechanismView=mechanismView;
            this.claimsView=claimsView;
            legacyDraw=cfg.Host.DrawPanel;legacyCommand=cfg.Command;
            Runtime.EnableInvestigationModel();cfg.Host.DrawPanel=Draw;cfg.Command=Command;
            if(cfg.TrialView)cfg.TrialView.enabled=false;
            if(cfg.ClipView)cfg.ClipView.enabled=false;
            foreach(var b in (cfg.Canvas?cfg.Canvas.GetComponentsInChildren<Button>(true):cfg.GetComponentsInChildren<Button>(true)))
                for(int i=0;i<b.onClick.GetPersistentEventCount();i++)
                    if(b.onClick.GetPersistentTarget(i)==cfg)
                    {
                        string method=b.onClick.GetPersistentMethodName(i);
                        var text=b.GetComponentInChildren<Text>(true);
                        if(text&&method=="Media")text.text="Ghi chú giả thuyết";
                        if(text&&method=="Reconstruction")text.text="Bàn cơ cấu";
                        if(text&&method=="Save")text.text="Chụp RAM";
                        if(text&&method=="Load")text.text="Khôi phục RAM";
                    }
            Current=this;
        }
        public void Start(string id)
        {
            if(Runtime.Paused)return;
            Kernel=new MechanismSimulation(definition.scenarios.Single(s=>s.id==id),parameters);
            Session.mechanism=Kernel.Snapshot;Session.running=true;Session.page="T9";
        }
        public void Tick(float dt)
        {
            if(config.Footer)config.Footer.text="Lưu hồ sơ chưa khả dụng. Nội dung kết thúc chưa được nghiệm thu.";
            if(Kernel==null||!Session.running||Runtime.Paused||Runtime.Modal!=FullCaseModal.Reconstruction)return;
            Kernel.Advance(dt);Session.mechanism=Kernel.Snapshot;if(Kernel.Done)Session.running=false;
        }
        void SyncObserved()
        {
            // Canonical writers freeze together, including the legacy selected-option bridge.
            // Viewing a UI after finalization must never change the confirmed grade input.
            if(Session.dossier.finalized)return;
            foreach(var r in Runtime.GetRecords().Where(x=>x.viewed&&x.id!="clip"&&x.id!="phone"))
                foreach(int index in r.observations)
                {
                    string id=r.id+".obs."+index;
                    if(Session.dossier.observations.Any(o=>o.id==id))continue;
                    var options=Runtime.GetObservationOptions(r.id);
                    if(index<0||index>=options.Length)continue;
                    Session.dossier.observations.Add(new ObservationRecord {
                        id=id,source=r.id,kind="observation",text=options[index]});
                }
        }
        public void RecordModel()
        {
            if(Kernel==null||!Kernel.Done||Session.dossier.finalized)return;
            string id="model."+Kernel.Snapshot.scenario.id;
            Session.dossier.observations.RemoveAll(o=>o.id==id);
            Session.dossier.observations.Add(new ObservationRecord {
                id=id,source="TEST_ONLY_MODEL",kind="observation",text=Kernel.Report});
            selectedObservation=id;
            RecordFiniteReturnObservation();
        }
        // Explicit completed-model record only. This does not certify field evidence,
        // identify an operator, or evaluate a conclusion. All other mappings stay blocked.
        void RecordFiniteReturnObservation()
        {
            var v=Kernel.Snapshot;
            if(v.scenario==null||v.scenario.id!="T9-04"||!v.scenario.startOpen||
                !v.scenario.pull||!v.scenario.release||v.scenario.lean||v.scenario.hook||
                v.scenario.wedge||v.scenario.personAtP||!v.released||v.holdsCleared||
                v.state==null||v.state.angle!=0||!v.state.latched||v.state.ropeTaut||v.state.fallen||
                v.t0<0||v.t1<=v.t0||v.t2<=v.t1||v.t3<v.t2||
                new[]{v.t0,v.t1,v.t2,v.t3}.Any(t=>double.IsNaN(t)||double.IsInfinity(t))||
                v.frames==null||v.frames.Select(f=>f.angle).Distinct().Count()<=2)return;
            Session.dossier.observations.RemoveAll(o=>o.id=="T9.return");
            Session.dossier.observations.Add(new ObservationRecord {
                id="T9.return",source="TEST_ONLY_MODEL",kind="observation",
                text="Nguồn model.T9-04: đã ghi chuyển động hồi hữu hạn và C cài trên bản sao. "+
                    "Không phải quan sát hiện trường, không xác nhận người vận hành. "+Kernel.Report});
        }
        public void CaptureRam()
        {
            SyncObserved();Session.baseState=Runtime.ExportStateJson();Session.mechanism=Kernel?.Snapshot;
            ram=InvestigationSerializer.Encode(Session);notice="Đã chụp vào RAM; không có tệp lưu.";
        }
        public void RestoreRam()
        {
            if(string.IsNullOrEmpty(ram)){notice="Chưa có bản chụp RAM.";return;}
            var incoming=InvestigationSerializer.DecodeSession(ram);
            if(incoming.version!=37||incoming.namespaceId!="conroi.preview.prototype37")
                throw new InvalidOperationException("Wrong RAM namespace");
            var next=incoming.mechanism==null?null:new MechanismSimulation(incoming.mechanism);
            Runtime.RestoreInvestigationBaseState(incoming.baseState);
            Session=incoming;Kernel=next;
            Runtime.SetModal(Session.page=="claims"?FullCaseModal.Conclusions:FullCaseModal.Reconstruction);
            notice="Đã tái lập RAM, kể cả đồng hồ và ghi chú. Không đọc đĩa.";
        }
        void Command(string id)
        {
            if(id=="save"){CaptureRam();return;}if(id=="load"){RestoreRam();return;}
            if(id=="Media"){Session.page="T10";Runtime.SetModal(FullCaseModal.Reconstruction);return;}
            if(id=="debug"){notice="Debug legacy không thuộc phiên v3.7.";return;}
            if(id=="Reconstruction")Session.page="T9";
            if(id=="Conclusions")Session.page="claims";
            legacyCommand?.Invoke(id);
        }
        void Draw(Rect area)
        {
            if(ClaimsOpen)
            {
                bool configured=claimsView&&claimsView.IsPresenting(this);
                if(!configured&&!claimsConfigurationErrorReported)
                    Debug.LogError("Conclusion panel is not configured. Assign an enabled ClaimsView and its design references in the Inspector before Play Mode.");
                claimsConfigurationErrorReported=!configured;
                return;
            }
            claimsConfigurationErrorReported=false;
            if(MechanismOpen)
            {
                bool configured=mechanismView&&mechanismView.IsPresenting(this);
                if(!configured&&!mechanismConfigurationErrorReported)
                    Debug.LogError("Mechanism board is not configured. Assign an enabled MechanismView and its design references in the Inspector before Play Mode.");
                mechanismConfigurationErrorReported=!configured;
                return;
            }
            mechanismConfigurationErrorReported=false;
            if(NotesOpen)
            {
                bool configured=notesView&&notesView.IsPresenting(this);
                if(!configured&&!notesConfigurationErrorReported)
                    Debug.LogError("Hypothesis board is not configured. Assign an enabled NotesView and its design references in the Inspector before Play Mode.");
                notesConfigurationErrorReported=!configured;
                return;
            }
            notesConfigurationErrorReported=false;
            legacyDraw?.Invoke(area);
        }
        string ObservationLabel(ObservationRecord o)
        {
            if(o==null)return "Chưa chọn quan sát";
            if(o.id=="T9.return")return "Hồi hữu hạn và chốt cài trên bản sao; không phải quan sát hiện trường";
            if(o.source!="TEST_ONLY_MODEL")return o.text;
            var scenario=definition.scenarios.FirstOrDefault(s=>"model."+s.id==o.id);
            return "Thử mô hình: "+(scenario==null?"Chưa xác định tình huống":scenario.label)+"; không phải vật chứng hiện trường";
        }
        // uGUI uses the same selection and dossier operations as the retained renderer.
        public bool MechanismOpen => !Runtime.Paused && Runtime.Modal==FullCaseModal.Reconstruction && Session.page=="T9";
        public int BoardScenarioCount => definition.scenarios.Length;
        public string BoardSelectionText(int index)
        {
            var selected=definition.scenarios[Mathf.Clamp(index,0,definition.scenarios.Length-1)];
            return "BÀN CƠ CẤU • Tình huống "+(index+1)+"/"+definition.scenarios.Length+": "+selected.label+
                "\nThử trên bản sao. Sơ đồ nhìn từ trên; P và ĐK là hai vị trí riêng. Không phải camera sự kiện."+
                "\nDùng M trên bản sao làm xáo bụi và ghi vết móc ở D. Quan sát hiện trường phải thu riêng. Mô hình không kiểm chứng vật lý ngoài đời.";
        }
        public void StartBoardScenario(int index)
        {
            if(!MechanismOpen||index<0||index>=definition.scenarios.Length)return;
            Start(definition.scenarios[index].id);
        }
        public void FastForwardBoard()
        {
            if(!MechanismOpen||Kernel==null)return;
            Kernel.Advance(parameters.runDurationSeconds+1);Session.running=false;
        }
        public bool NotesOpen => !Runtime.Paused && Runtime.Modal==FullCaseModal.Reconstruction && Session.page=="T10";
        public bool CanMarkNote => !Session.dossier.finalized && Session.dossier.observations.Any(o=>o.id==selectedObservation);
        public string NotesSelectionText()
        {
            SyncObserved();
            return "GHI CHÚ GIẢ THUYẾT\n"+
                "Chọn quan sát đã ghi rồi gắn vào giả thuyết. Ghi chú không xác nhận hoặc loại giả thuyết.\n\n"+
                "Giả thuyết "+(selectedHypothesis+1)+"/"+hypotheses.Length+": "+hypotheses[selectedHypothesis]+"\n"+
                "Quan sát chọn: "+ObservationLabel(Session.dossier.observations.FirstOrDefault(o=>o.id==selectedObservation));
        }
        public void MoveNoteHypothesis(int direction)
        {
            if(!NotesOpen)return;
            selectedHypothesis=(selectedHypothesis+Math.Sign(direction)+hypotheses.Length)%hypotheses.Length;
        }
        public void MoveNoteObservation(int direction)
        {
            if(!NotesOpen)return;
            SyncObserved();var list=Session.dossier.observations;
            if(list.Count==0){selectedObservation="";return;}
            int index=list.FindIndex(o=>o.id==selectedObservation);
            index=index<0?(direction<0?list.Count-1:0):(index+Math.Sign(direction)+list.Count)%list.Count;
            selectedObservation=list[index].id;
        }
        public void MarkNote(string mark)
        {
            if(!NotesOpen||!CanMarkNote)return;
            if(mark!="mâu thuẫn"&&mark!="phù hợp"&&mark!="chưa phân biệt")return;
            Session.dossier.Note("GT-"+(selectedHypothesis+1).ToString("D2"),selectedObservation,mark);
        }
        public string NotesPageText(int page,int size)
        {
            var list=Session.dossier.notes;
            int pages=Math.Max(1,(list.Count+size-1)/size);
            string text="Ghi chú đã ghi • Trang "+(page+1)+"/"+pages+"\n";
            foreach(var n in list.Skip(page*size).Take(size))
            {
                int index;
                string title=int.TryParse(n.hypothesis.Replace("GT-",""),out index)&&index>=1&&index<=hypotheses.Length?hypotheses[index-1]:"Giả thuyết chưa xác định";
                text+="\n"+title+" | "+ObservationLabel(Session.dossier.observations.FirstOrDefault(o=>o.id==n.observation))+" | "+n.mark+"\n";
            }
            return text+"\nMở trước rồi ngã sau: chưa phân biệt. Đánh dấu là ghi chú của bạn; không xác nhận hoặc loại giả thuyết."+"\n"+notice;
        }

        public bool ClaimsOpen => !Runtime.Paused && Runtime.Modal==FullCaseModal.Conclusions;
        public bool CanEditClaims => ClaimsOpen && !Session.dossier.finalized;
        public bool CanToggleDraftGround => CanEditClaims && Session.dossier.observations.Any(o=>o.id==selectedDraftObservation);
        public bool CanFinalizeDraft => CanEditClaims && Session.dossier.confirmation==Session.dossier.ClaimSignature();
        ConclusionClaim CurrentDraft => Session.dossier.claims[Mathf.Clamp(selectedDraft,0,Session.dossier.claims.Count-1)];
        public string DraftSelectionText()
        {
            SyncObserved();
            var d=Session.dossier;var c=CurrentDraft;
            var o=d.observations.FirstOrDefault(v=>v.id==selectedDraftObservation);
            string person=c.claim=="khai"?"Khải":c.claim=="other"?"Người khác":"Chưa đủ chứng minh";
            return "HỒ SƠ KẾT LUẬN • "+(selectedDraft+1)+"/"+d.claims.Count+"\n"+
                (c.id=="presence"?"Có mặt và dàn dựng":"Vai trò trong cú ngã")+" • Chọn: "+person+
                "\nQuan sát chọn: "+ObservationLabel(o)+"\nGắn vào kết luận: "+(o!=null&&c.grounds.Contains(o.id)?"Có":"Chưa gắn");
        }
        public string DraftStatusText()
        {
            var d=Session.dossier;
            string status=d.finalized?"Kết quả kỹ thuật trong RAM: "+d.ending:"Bản ghi: "+(d.confirmation==d.ClaimSignature()?"Đã xác nhận":"Cần xác nhận nội dung hiện tại");
            string text=status+"\n";
            foreach(var c in d.claims)
            {
                text+="\n"+(c.id=="presence"?"Có mặt và dàn dựng":"Vai trò trong cú ngã")+" • "+(c.claim=="khai"?"Khải":c.claim=="other"?"Người khác":"Chưa đủ chứng minh")+"\n";
                text+="Căn cứ đã gắn: "+c.grounds.Count+" / "+d.observations.Count+". Duyệt từng quan sát để xem hoặc thay đổi căn cứ.\n";
            }
            return text+"\n"+notice+"\nNội dung ending và chuỗi vận hành D chưa được nghiệm thu. Không suy ý định hay bắt người từ thư/động cơ. Chỉ làm việc trong RAM.";
        }
        public void MoveDraft()
        {
            if(ClaimsOpen)selectedDraft=(selectedDraft+1)%Session.dossier.claims.Count;
        }
        public void MoveDraftObservation(int direction)
        {
            if(!ClaimsOpen)return;SyncObserved();var list=Session.dossier.observations;
            if(list.Count==0){selectedDraftObservation="";return;}
            int i=list.FindIndex(o=>o.id==selectedDraftObservation);
            i=i<0?(direction<0?list.Count-1:0):(i+Math.Sign(direction)+list.Count)%list.Count;
            selectedDraftObservation=list[i].id;
        }
        public void SetDraftClaim(string claim)
        {
            if(!CanEditClaims||!(claim==""||claim=="khai"||claim=="other"))return;
            CurrentDraft.claim=claim;
        }
        public void ToggleDraftGround()
        {
            if(!CanToggleDraftGround)return;
            var grounds=CurrentDraft.grounds;
            if(grounds.Contains(selectedDraftObservation))grounds.Remove(selectedDraftObservation);else grounds.Add(selectedDraftObservation);
        }
        public void ConfirmDraft()
        {
            if(CanEditClaims)Session.dossier.confirmation=Session.dossier.ClaimSignature();
        }
        public void FinalizeDraft()
        {
            if(!CanEditClaims)return;var d=Session.dossier;
            if(d.confirmation!=d.ClaimSignature()){notice="Hãy xác nhận bản ghi hiện tại.";return;}
            CaptureRam();
            var result=ConclusionEvaluator.Evaluate(new ConclusionEvaluationInput {claims=d.claims,observations=d.observations});
            d.ending=result.ending;d.finalized=true;notice=result.explanation;
        }


        public JObject SnapshotForChecks()=>new JObject {
            ["prototype37Active"]=Runtime.InvestigationModelActive,["modal"]=Runtime.Modal.ToString(),["paused"]=Runtime.Paused,
            ["page"]=Session.page,["trial"]=Kernel?.Snapshot.scenario.id,["tick"]=Kernel?.Model.State.tick,
            ["angle"]=Kernel?.Model.State.angle,["notes"]=JArray.FromObject(Session.dossier.notes),
            ["observations"]=Session.dossier.observations.Count,["ramCaptured"]=!string.IsNullOrEmpty(ram),
            // Read-only diagnostic payload, not a save-schema change or evidence injection.
            ["observationRecords"]=JArray.FromObject(Session.dossier.observations),
            ["gradeInputSignature"]=Session.dossier.ClaimSignature(),
            ["claims"]=JArray.FromObject(Session.dossier.claims),
            ["finalized"]=Session.dossier.finalized,["ending"]=Session.dossier.ending,
            ["legacyClipEnabled"]=config.ClipView&&config.ClipView.enabled,
            ["legacyTrialEnabled"]=config.TrialView&&config.TrialView.enabled,
            ["reviewedFlags"]=config.Data.Catalog.conclusions.Count(x=>x.reviewed),
            ["fallChainReviewed"]=config.Data.Catalog.fallChainReviewed};
        public JObject EngineChecks()
        {
            if(!Application.isPlaying)throw new InvalidOperationException("PlayMode required");
            var checks=new JArray();
            Action<string,bool> check=(id,pass)=>{checks.Add(new JObject {["id"]=id,["pass"]=pass});if(!pass)throw new InvalidOperationException(id);};
            check("real_main_host_adapter",Runtime.InvestigationModelActive&&config.Host.DrawPanel==Draw);
            check("legacy_presentations_not_driving_model",!config.ClipView.enabled&&!config.TrialView.enabled);
            check("review_flags_stay_false",config.Data.Catalog.conclusions.All(c=>!c.reviewed)&&!config.Data.Catalog.fallChainReviewed);
            Runtime.SetModal(FullCaseModal.Reconstruction);Runtime.SetPaused(false);
            foreach(var s in definition.scenarios)
            {
                Start(s.id);while(!Kernel.Done)Tick(parameters.stepSeconds);
                check(s.id+"_completed_in_main_host",Kernel.Done&&!Kernel.Model.State.fallen);RecordModel();
            }
            Start("T9-04");Tick(.5f);Session.running=false;
            string expected=InvestigationSerializer.Encode(Session.mechanism);
            Session.dossier.Note("GT-06",selectedObservation,"chưa phân biệt");CaptureRam();
            Kernel.Advance(2);Session.dossier.Note("GT-06",selectedObservation,"phù hợp");RestoreRam();
            check("RAM_only_mid_trial_restores_exact",expected==InvestigationSerializer.Encode(Kernel.Snapshot));
            check("RAM_only_T10_restores_note",Session.dossier.notes.Any(n=>n.hypothesis=="GT-06"&&n.mark=="chưa phân biệt"));
            float tick=Kernel.Model.State.tick;Session.running=true;Runtime.SetPaused(true);Tick(1);
            check("global_pause_stops_T9",Kernel.Model.State.tick==tick);Runtime.SetPaused(false);
            Runtime.Cancel();Tick(1);check("leaving_board_stops_T9",Kernel.Model.State.tick==tick);
            Runtime.SetModal(FullCaseModal.Reconstruction);Session.running=false;
            check("two_conclusions_only",Session.dossier.claims.Count==2);
            var result=SnapshotForChecks();result["status"]="PASS";result["checks"]=checks;return result;
        }
    }
}
#endif
