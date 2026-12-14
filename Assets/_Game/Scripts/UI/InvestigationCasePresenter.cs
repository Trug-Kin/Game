using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine.InputSystem;
using ConRoi.Core;
using ConRoi.Investigation.V36.R107;

namespace ConRoi.UI
{
    // Presents changing case choices in an Inspector-authored Text. Never creates UI or grants evidence.
    public sealed class InvestigationCasePresenter
    {
        sealed class Choice
        {
            public string Label; public bool Enabled; public Action Invoke;
            public Choice(string label, bool enabled, Action invoke) { Label=label; Enabled=enabled; Invoke=invoke; }
        }
        readonly GameplayConfiguration config;
        readonly List<Choice> choices = new List<Choice>();
        string selectedEvidence="", reply="", context="";
        int selected;
        FullInvestigationRuntime Runtime => config.Host.Runtime;
        public bool IsPresenting => Runtime.Paused || Runtime.Modal==FullCaseModal.Inspect || Runtime.Modal==FullCaseModal.Conversation;
        public InvestigationCasePresenter(GameplayConfiguration configuration) { config=configuration; }
        public FullActionResult Inspect(string id) { selectedEvidence=id; return Runtime.TryInspect(id); }
        public FullActionResult Talk(string participantId) { reply=""; return Runtime.TryBeginConversation(participantId); }
        public void Command(string command)
        {
            if(command=="back")Runtime.Cancel();
            else if(command=="pause")Runtime.SetPaused(!Runtime.Paused);
            else if(Enum.TryParse(command,out FullCaseModal modal))Runtime.SetModal(modal);
        }
        void Result(FullActionResult result) { reply=result.Message; }
        public void Tick()
        {
            if(!IsPresenting){context="";selected=0;return;}
            string nextContext=Runtime.Paused?"pause":Runtime.Modal+":"+selectedEvidence;
            if(context!=nextContext){context=nextContext;selected=0;}
            BuildChoices();
            var keyboard=Keyboard.current;
            if(UnityEngine.Application.isFocused && config.Host.isActiveAndEnabled && keyboard!=null && choices.Count>0)
            {
                if(keyboard.upArrowKey.wasPressedThisFrame)selected=(selected+choices.Count-1)%choices.Count;
                if(keyboard.downArrowKey.wasPressedThisFrame)selected=(selected+1)%choices.Count;
                if(keyboard.enterKey.wasPressedThisFrame && choices[selected].Enabled)choices[selected].Invoke();
            }
        }
        void BuildChoices()
        {
            choices.Clear();
            if(Runtime.Paused)
            {
                foreach(var place in Runtime.GetLocations())
                {
                    string id=place.id;
                    choices.Add(new Choice("Đi tới • "+ConRoi.Presentation.InvestigationPresentationText.Place(id),config.Host.CanTransition(id, true),()=>{
                        Result(config.Host.TryTransition(id, true)); }));
                }
            }
            else if(Runtime.Modal==FullCaseModal.Conversation)
            {
                foreach(var topic in Runtime.GetConversationTopics())
                {
                    var item=topic;
                    choices.Add(new Choice(item.CanAsk?item.Question:"Chủ đề chưa mở",item.CanAsk,()=>{
                        var result=Runtime.TryAskTopic(item.Id,out var answer);Result(result);
                        if(result.Success)reply=answer.Answer; }));
                }
                if(Runtime.Location=="office")foreach(var permission in Runtime.GetPermissions())
                { string id=permission.id;choices.Add(new Choice("Xin phép nhận mẫu đối chiếu",true,()=>Result(Runtime.TryRequestAccess(id)))); }
                foreach(var statement in Runtime.GetHeardStatements().Where(h=>h.participantId=="npc."+ConRoi.Presentation.InvestigationPresentationText.ActorAt(Runtime.Location)))
                { var item=statement;choices.Add(new Choice("Ghi lời kể • "+item.question,true,()=>Result(Runtime.TryRecordStatement(item.id)))); }
            }
            else if(Runtime.Modal==FullCaseModal.Inspect)
            {
                var viewed=Runtime.GetRecords().Where(r=>r.viewed && r.id!="clip").ToArray();
                if(viewed.Any(r=>r.id==selectedEvidence) && selectedEvidence!="phone")
                {
                    var options=Runtime.GetObservationOptions(selectedEvidence);
                    for(int i=0;i<options.Length;i++)
                    { int index=i;string id=selectedEvidence;choices.Add(new Choice("Ghi mục "+i+" • "+options[i],true,()=>Result(Runtime.TryRecordObservation(id,index)))); }
                }
                foreach(var record in viewed)
                { string id=record.id;choices.Add(new Choice("Xem • "+ConRoi.Presentation.InvestigationPresentationText.Evidence(id),true,()=>Result(Inspect(id)))); }
                foreach(var statement in Runtime.GetHeardStatements())
                { var item=statement;choices.Add(new Choice("Ghi lời kể • "+item.question,true,()=>Result(Runtime.TryRecordStatement(item.id)))); }
            }
            selected=choices.Count==0?0:Math.Min(selected,choices.Count-1);
        }
        public string BodyText()
        {
            if(!IsPresenting)return "";
            BuildChoices();var text=new StringBuilder();
            text.AppendLine(Runtime.Paused?"ĐỊA ĐIỂM / TẠM DỪNG":Runtime.Modal==FullCaseModal.Conversation?"LỜI KỂ":"KHÁM VẬT / HỒ SƠ");
            text.AppendLine("↑ / ↓ chọn • Enter thực hiện • Esc trở lại");
            if(Runtime.Modal==FullCaseModal.Inspect && !Runtime.Paused && selectedEvidence!="")
            {
                text.AppendLine(ConRoi.Presentation.InvestigationPresentationText.Evidence(selectedEvidence));
                text.AppendLine(selectedEvidence=="phone"?"Điện thoại • liên lạc đã nghe và hồ sơ; không có đoạn quay sự cố.":Runtime.GetDescription(selectedEvidence));
                foreach(var note in Runtime.GetRecordedNotes(selectedEvidence))text.AppendLine("Đã ghi • "+note);
            }
            if(reply!="")text.AppendLine(reply);
            int start=(selected/7)*7;
            for(int i=start;i<Math.Min(start+7,choices.Count);i++)
                text.AppendLine((i==selected?"▶ ":"   ")+(choices[i].Enabled?"":"[Khóa] ")+choices[i].Label);
            if(choices.Count>7)text.AppendLine("Trang "+(selected/7+1)+"/"+((choices.Count+6)/7));
            return text.ToString();
        }
    }
}
