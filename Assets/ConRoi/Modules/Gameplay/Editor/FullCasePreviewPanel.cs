using System;using System.Collections.Generic;using System.Linq;using UnityEditor;using UnityEngine;using ConRoi.PreviewLocal;using ConRoi.Investigation.V36.R107;
namespace ConRoi.Gameplay.EditorChecks {
public sealed partial class FullCaseSandboxPanel {
 internal ConRoi.Core.GameplayConfiguration PreviewConfig;
 PreviewRenderUtility[] localViews=new PreviewRenderUtility[2];GameObject[] viewModels=new GameObject[2];string[] viewIds=new string[2];float viewYaw=25,viewPitch=15,viewDistance=2;
 internal void DisposeLocalViews(){for(int i=0;i<2;i++){localViews[i]?.Cleanup();localViews[i]=null;if(viewModels[i])UnityEngine.Object.DestroyImmediate(viewModels[i]);viewModels[i]=null;}}
 string ConclusionName(string id)=>id=="sender"?"Người gửi thư":id=="presence"?"Có mặt và dàn dựng":id=="fall"?"Vai trò trong cú ngã":"Động cơ";
string TrialName(string id)=>id=="release"?"Buông dây":id=="help"?"Thử cứu":id=="hold"?"Giữ dây":id=="hook"?"Móc vướng":id=="wedge"?"Chèn nêm":id=="after"?"Sau sự cố":"Chưa chọn diễn biến";
 string FriendlyTask(string id)=>id=="paper"?"Mép giấy":id=="shoe"?"Dấu giày và giày":id=="fabric"?"Mảnh vải và áo":id=="cargo"?"Đường đi ba gói":id=="staging"?"Rối và đoạn quay":"Các diễn biến cơ cấu";
 void Visual(string id,int slot,Rect rect){if(id==null||!adapter.Runtime.GetRecords().Any(r=>r.id==id&&r.viewed))return;
 if(localViews[slot]==null||viewIds[slot]!=id){localViews[slot]?.Cleanup();if(viewModels[slot])UnityEngine.Object.DestroyImmediate(viewModels[slot]);localViews[slot]=new PreviewRenderUtility();int index=Array.IndexOf(PreviewConfig.ModelIds,id);GameObject source=index>=0?PreviewConfig.Models[index]:null;
 viewModels[slot]=source?UnityEngine.Object.Instantiate(source):GameObject.CreatePrimitive(PrimitiveType.Cube);var model=viewModels[slot];model.hideFlags=HideFlags.HideAndDontSave;foreach(var component in model.GetComponentsInChildren<MonoBehaviour>(true))UnityEngine.Object.DestroyImmediate(component);foreach(var c in model.GetComponentsInChildren<Collider>(true))UnityEngine.Object.DestroyImmediate(c);model.SetActive(true);
 var renderers=model.GetComponentsInChildren<Renderer>(true);foreach(var rr in renderers){rr.sharedMaterials=rr.sharedMaterials.Select(old=>{var mat=new Material(Shader.Find("Unlit/Color"));mat.hideFlags=HideFlags.HideAndDontSave;if(old&&old.mainTexture)mat.SetTexture("_BaseMap",old.mainTexture);mat.SetColor("_Color",new Color(.8f,.76f,.63f));return mat;}).ToArray();}model.transform.position=Vector3.zero;var bounds=renderers.Length>0?renderers[0].bounds:new Bounds(Vector3.zero,Vector3.one);foreach(var renderer in renderers.Skip(1))bounds.Encapsulate(renderer.bounds);float size=Mathf.Max(.01f,bounds.size.magnitude);model.transform.localScale*=.8f/size;bounds=renderers.Length>0?renderers[0].bounds:new Bounds(Vector3.zero,Vector3.one);foreach(var renderer in renderers.Skip(1))bounds.Encapsulate(renderer.bounds);model.transform.position-=bounds.center;localViews[slot].AddSingleGO(model);viewIds[slot]=id;}
 var v=localViews[slot];v.camera.nearClipPlane=.01f;v.camera.farClipPlane=50;v.camera.clearFlags=CameraClearFlags.Color;v.camera.backgroundColor=new Color(.1f,.13f,.16f);v.camera.transform.position=Quaternion.Euler(viewPitch,viewYaw,0)*new Vector3(0,0,-viewDistance);v.camera.transform.LookAt(Vector3.zero);v.lights[0].intensity=1.2f;
 if(Event.current.type==EventType.Repaint){v.BeginPreview(rect,GUIStyle.none);v.Render(false);GUI.DrawTexture(rect,v.EndPreview(),ScaleMode.ScaleToFit);}}
 void DrawPreviewPair(string[] pair){float y=playLayout.Reserve(175);float width=(PlayPanel.width-45)/2;for(int i=0;i<Math.Min(2,pair.Length);i++)Visual(pair[i],i,new Rect(12+i*(width+10),y,width,168));TextLabel("Hai khung xem • model có sẵn hoặc vật thay thế có nhãn / chưa nghiệm thu",Wrapped);ViewControls();}
 void ViewControls(){if(Button("Xoay trái"))viewYaw-=20;if(Button("Xoay phải"))viewYaw+=20;if(Button("Phóng gần"))viewDistance=Mathf.Clamp(viewDistance-.25f,.5f,4);if(Button("Lùi xa"))viewDistance=Mathf.Clamp(viewDistance+.25f,.5f,4);if(Button("Đặt lại góc xem")){viewYaw=25;viewPitch=15;viewDistance=2;}}
 void DrawMechanismView(bool clip){var v=clip?PreviewConfig.ClipView:PreviewConfig.TrialView;if(v&&v.Output){float y=playLayout.Reserve(230);GUI.DrawTexture(new Rect(12,y,PlayPanel.width-35,220),v.Output,ScaleMode.ScaleToFit);TextLabel(clip?"Đoạn sửa rối • minh họa, chưa phải footage sản phẩm":"Mô hình dựng lại • không xác nhận danh tính người thao tác",Wrapped);}} void DrawPreviewUI(){GUI.skin.label.fontSize=19;GUI.skin.button.fontSize=18;GUI.skin.textField.fontSize=18;GUI.skin.toggle.fontSize=18;var s=adapter.Runtime;
 TextLabel(s.Paused?"TẠM DỪNG":s.Modal==FullCaseModal.Inspect?"KHÁM VẬT / HỒ SƠ":s.Modal==FullCaseModal.Conversation?"LỜI KHAI":"BÀN THAO TÁC",Bold);
 BeginRow();if(Button("Hủy / trở lại"))adapter.Cancel();if(Button(s.Paused?"Tiếp tục":"Pause"))s.SetPaused(!s.Paused);EndRow();
 if(s.Paused){TextLabel("ĐỊA ĐIỂM • chọn nơi muốn tới",Bold);
 TextLabel("Các điều kiện điều tra vẫn được kiểm. Esc hoặc Tiếp tục để quay lại; dữ liệu minh họa chưa nghiệm thu.",Wrapped);
 foreach(var place in s.GetLocations()){bool available=s.CanTravel(place.id);string name=FullCasePlayGuide.Place(place.id);
 if(!available)TextLabel(name+" • "+FullCasePlayGuide.TravelHint(s,place.id),Wrapped);
 if(Button("Đi tới • "+name+(available?"":" • chưa mở"))){s.SetPaused(false);var result=s.TryTravel(place.id);if(!result.Success){s.SetPaused(true);Do(FullActionResult.Fail(result.Code,FullCasePlayGuide.TravelHint(s,place.id)));}else Do(result);}
 }return;}

 if(DebugIds){Label("Profile",adapter.Profile);Label("Modal",s.Modal.ToString());} Help(message,MessageType.Info);
 scroll=playLayout.BeginScroll(scroll);inScroll=true;
 if(s.Modal==FullCaseModal.Conversation)DrawConversation();
 if(s.Modal==FullCaseModal.Inspect){
 if(selected!=""&&s.GetRecords().Any(r=>r.id==selected&&r.viewed)){TextLabel(selected=="phone"?"Điện thoại":FullCasePlayGuide.Evidence(selected),Bold);
 if(selected=="phone"){
 TextLabel("ĐIỆN THOẠI • Liên lạc / việc trước mắt / hồ sơ",Bold);
 TextLabel("Liên lạc đã ghi nhận: chỉ hiển thị những trao đổi người chơi đã nghe ở bên dưới. Không có đoạn quay sự cố.",Wrapped);
 if(PreviewConfig.Goal)TextLabel(PreviewConfig.Goal.text,Wrapped);
 if(Button("Mở hồ sơ đã xem"))selected="";
 }else{float y=playLayout.Reserve(185);Visual(selected,0,new Rect(12,y,PlayPanel.width-35,180));ViewControls();TextLabel(s.GetDescription(selected),Wrapped);}

 var options=selected=="phone"?Array.Empty<string>():s.GetObservationOptions(selected);for(int i=0;i<options.Length;i++)if(Button("Ghi mục "+i+" • "+options[i]))Do(s.TryRecordObservation(selected,i));foreach(var note in (selected=="phone"?Array.Empty<string>():s.GetRecordedNotes(selected)))TextLabel(note,Wrapped);
 }TextLabel("Vật chứng đã mở",Bold);foreach(var record in s.GetRecords().Where(r=>r.id!="clip"))if(Button((record.id=="phone"?"Điện thoại":FullCasePlayGuide.Evidence(record.id))+(DebugIds?" • "+record.id:""))){selected=record.id;Do(s.TryInspect(record.id));}
 foreach(var heard in s.GetHeardStatements()){TextLabel("Lời đã nghe • "+heard.question+"\n"+heard.answer,Wrapped);if(Button("Ghi lời kể • "+heard.id))Do(s.TryRecordStatement(heard.id));}
 foreach(var reading in s.GetRecordedReadings()){TextLabel("Tài liệu đã giải • "+reading.Recipient+"\n"+reading.Text+"\n"+reading.Meaning,Wrapped);}
 foreach(var note in s.GetSourcedNotes())TextLabel(note.Kind+" • "+note.Source+"\n"+note.Text+"\n"+note.Conditions+"\n"+note.Limitations,Wrapped);
 }
            if(s.Modal==FullCaseModal.Media){TextLabel("Đoạn quay đã ngừng sử dụng trong v3.7. Dùng Ghi chú giả thuyết (T10).",Wrapped);}
            if(s.Modal==FullCaseModal.Reconstruction){TextLabel("Bàn dựng tự do v3.6 đã ngừng sử dụng. Mở bàn cơ cấu T9 với tám tình huống v3.7.",Wrapped);}
            if(s.Modal==FullCaseModal.Cipher){
                foreach(var id in FullInvestigationLetters.Ids)if(s.GetLetter(id).HasValue&&Button("Thư • "+FullInvestigationLetters.Recipient(id)))letterId=id;
                var view=s.GetLetter(letterId);if(view.HasValue){TextLabel(string.Join(" ",s.GetLetterPoses(letterId)),Wrapped);TextLabel(view.Value.Reading,Wrapped);for(int j=0;j<26;j++){string key=FullInvestigationLetters.PoseKey((char)('A'+j));mapping.TryGetValue(key,out var prior);string next=Field(key,prior??"");if(next!=(prior??"")){mapping[key]=next;Do(s.TryAssign(key,next));}}if(Button("Ghi bản đọc"))Do(s.TryRecordReading(letterId));for(int level=1;level<=3;level++)if(Button("Tự mở gợi ý "+level))message=string.Join("\n",s.GetHints(letterId,level));}
                foreach(var entry in s.GetHenriLookup())TextLabel(entry.pose+" = "+entry.letter);
                TextLabel(FullInvestigationLetters.Glossary,Wrapped);for(int j=0;j<4;j++)reply[j]=Field("Cụm hồi đáp "+(j+1),reply[j]??"");if(Button("Gửi qua kênh đã biết"))Do(s.TrySendReply(reply));
            }
            if(s.Modal==FullCaseModal.Comparison){var hint=FullCasePlayGuide.ComparisonHint(s);if(hint!="")TextLabel(hint,Wrapped);foreach(var task in s.GetComparisons()){
 TextLabel("Đối chiếu • "+FriendlyTask(task.id)+" — đặc điểm/rubric chưa nghiệm thu",Bold);
 if(!choices.TryGetValue(task.id,out var selection))choices[task.id]=selection=new HashSet<string>();
 foreach(var record in s.GetRecords().Where(r=>r.viewed)){bool was=selection.Contains(record.id),now=Toggle("Chọn • "+FullCasePlayGuide.Evidence(record.id),was);if(now)selection.Add(record.id);else selection.Remove(record.id);}
 var pair=selection.Take(2).ToArray();DrawPreviewPair(pair);
 foreach(var option in task.options)if(Button("Ghi đối chiếu • "+FriendlyTask(task.id)+" • "+(option=="test.feature.match"?"Đặc điểm phù hợp (mô phỏng)":"Gần giống, chưa khớp (mô phỏng)")))Do(s.TryCompare(task.id,selection.ToArray(),option));}}
            if(s.Modal==FullCaseModal.Conclusions){foreach(var draft in s.GetConclusions()){
                var rule=s.GetConclusionChoices().First(r=>r.id==draft.id);TextLabel(ConclusionName(rule.id)+" • "+(draft.claim==""?"Chưa đủ chứng minh":draft.claim));
                if(Button("Chưa đủ chứng minh • "+ConclusionName(rule.id)))Do(s.TrySetConclusion(rule.id,"",draft.grounds.ToArray()));foreach(var claim in rule.claims)if(Button((claim=="test.gdd-claim"?"Khẳng định theo GDD (rubric thử)":"Lựa chọn khác • chưa nghiệm thu")+" • "+ConclusionName(rule.id)))Do(s.TrySetConclusion(rule.id,claim,draft.grounds.ToArray()));
                foreach(var ground in s.GetAvailableGrounds()){bool old=draft.grounds.Any(g=>g.kind==ground.kind&&g.id==ground.id&&g.index==ground.index);bool next=Toggle(ConclusionName(rule.id)+" • "+ground.kind+" • "+FullCasePlayGuide.Evidence(ground.id)+(DebugIds?" • "+ground.id+":"+ground.index:""),old);if(next!=old){var grounds=draft.grounds.Where(g=>!(g.kind==ground.kind&&g.id==ground.id&&g.index==ground.index)).ToList();if(next)grounds.Add(ground);Do(s.TrySetConclusion(rule.id,draft.claim,grounds.ToArray()));}}
            }if(Button("Xác nhận trung tính"))Do(s.TryConfirm());if(Button("Chốt hồ sơ"))Do(s.TryFinalize(adapter.Profile));}
            if(s.Location=="station"){
                TextLabel(s.AppointmentRequirement,Wrapped);
                if(!PlayHostMode&&Button("Tương tác cuộc hẹn • xem tóm tắt"))Do(s.TryOpenEndingSummary());
                if(s.EndingSummaryOpen&&!s.EndingPlaying){foreach(var draft in s.GetConclusions())TextLabel(draft.id+" • "+(draft.claim==""?"Chưa đủ chứng minh":draft.claim));if(Button("Xác nhận bắt đầu trình diễn"))Do(s.TryStartEndingPresentation());}
                if(s.EndingPlaying){foreach(var line in s.GetEndingConsequences())TextLabel(line,Wrapped);TextLabel("MÔ PHỎNG TRÌNH DIỄN • chưa có asset/thoại ending sản phẩm. Một chuỗi theo toàn bộ dimension, không phát thưởng.");if(Button("Đã chạy hết trình diễn thử"))Do(s.TryCompleteEndingPresentation(adapter.Profile));}
                if(Button("Chủ động quay lại điều tra • checkpoint trước chốt"))Do(s.TryReturnToInvestigation(adapter.Profile));
                TextLabel("Đã xem trọn • "+s.EndingViewed);
            }

 inScroll=false;playLayout.EndScroll();
 }
}}
