using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
#if UNITY_EDITOR
using ConRoi.Core;
using ConRoi.Interaction;
using ConRoi.Investigation.V36.R107;
using ConRoi.PreviewLocal.FunctionalIntegration;
using ConRoi.Investigation;
#endif
namespace ConRoi.Minigames
{
    // All visual objects, details and references must be authored in the Editor.
    // This component only executes inspection, choose-place and validated data flow.
    [UnityEngine.Scripting.APIUpdating.MovedFrom(true, "ConRoi.PreviewLocal.Investigation37", "Assembly-CSharp", "PreviewT5PhysicalMatch37")]
    public sealed class PhysicalEvidenceComparison : MonoBehaviour
    {
        [Serializable] public sealed class Board
        {
            public GameObject Root;
            public RectTransform Target, A, B, C;
            [Tooltip("Fabric: tear / thread / weave. Shoe: wear / heel / tread. Colour is never a feature.")]
            public Vector3Int Expected = new Vector3Int(2,2,2);
            public Vector3Int FeaturesA = new Vector3Int(0,0,1);
            public Vector3Int FeaturesB = new Vector3Int(2,0,0);
            public Vector3Int FeaturesC = new Vector3Int(2,2,2);
            public RectTransform Sample(int i) => i==0?A:i==1?B:C;
            public Vector3Int Features(int i) => i==0?FeaturesA:i==1?FeaturesB:FeaturesC;
            public bool Ready => Root && Target && A && B && C;
        }
        sealed class State
        {
            public int selected=-1, turns;
            public bool zoomed, placed, completed;
            public string result="";
            public readonly HashSet<int> inspected=new HashSet<int>();
        }
        [Header("Authored uGUI references")]
        public GameObject Panel;
        public Text Help, Result;
        public Button ModeButton, PickButton, TurnButton, ZoomButton, PlaceButton, CloseButton;
        [Header("Investigation context")]
#if UNITY_EDITOR
        [FormerlySerializedAs("Host")]
        public ConRoi.Core.GameplaySessionHost GameplayHost;
        [FormerlySerializedAs("Context")]
        public PreviewLiveMechanismBinding InvestigationBinding;
#endif
        [Header("Authored visual boards and feature codes")]
        public Board Fabric=new Board(), Shoe=new Board();
        public Vector2 InspectPosition=new Vector2(-400,40);
        [Range(1.1f,2f)] public float Magnification=1.6f;
        readonly State[] states={new State(),new State()};
        readonly HashSet<string> verifiedSources=new HashSet<string>();
        int mode;
        bool open;
#if UNITY_EDITOR
        Action<Rect> previousDraw;
#endif
        State Current => states[mode];
        Board Visual => mode==0?Fabric:Shoe;
        public bool FabricCompleted => states[0].completed;
        public bool ShoeCompleted => states[1].completed;
        // Fixed button actions are persistent UnityEvents authored in the Inspector.
        void OnDisable() { Close(); }
        void LateUpdate()
        {
            var k=Keyboard.current;
#if UNITY_EDITOR
            if(!GameplayHost||GameplayHost.Runtime==null)return;
            if(open&&(GameplayHost.Runtime.Modal!=FullCaseModal.Comparison||GameplayHost.Runtime.Paused)){Close();return;}
            if(!open&&k!=null&&k.eKey.wasPressedThisFrame&&GameplayHost.Focused)
            {
                string id=GameplayHost.Focused.StableId;
                string expected=(id=="coat"||id=="shoe")?"homestay":"workshop";
                if(new[]{"fabric","coat","shoeprint","shoe","shoecontrol"}.Contains(id))
                {
                    // A real E interaction at the correct source; a fixture record alone never certifies a source.
                    if(GameplayHost.Runtime.Location==expected&&GameplayHost.Focused.LocationId==expected&&
                        GameplayHost.Runtime.GetRecords().Any(x=>x.id==id&&x.viewed))verifiedSources.Add(id);
                    mode=(id=="shoeprint"||id=="shoe"||id=="shoecontrol")?1:0;
                    Open();
                }
            }
#endif
            if(!open)return;
            if(k!=null)
            {
                if(k.digit1Key.wasPressedThisFrame)SetMode(0);
                if(k.digit2Key.wasPressedThisFrame)SetMode(1);
                if(k.tabKey.wasPressedThisFrame)NextSample();
                if(k.qKey.wasPressedThisFrame)Rotate();
                if(k.zKey.wasPressedThisFrame)Zoom();
                if(k.fKey.wasPressedThisFrame)Place();
                if(k.rKey.wasPressedThisFrame)Close();
            }
            var pad=Gamepad.current;
            if(pad!=null)
            {
                if(pad.dpad.right.wasPressedThisFrame)NextSample();
                if(pad.dpad.left.wasPressedThisFrame)PreviousSample();
                if(pad.buttonNorth.wasPressedThisFrame)ToggleMode();
                if(pad.leftShoulder.wasPressedThisFrame)Rotate();
                if(pad.rightShoulder.wasPressedThisFrame)Zoom();
                if(pad.buttonEast.wasPressedThisFrame)Close();
                if(pad.buttonSouth.wasPressedThisFrame&&(!EventSystem.current||!EventSystem.current.currentSelectedGameObject))Place();
            }
        }
        public void Open()
        {
            if(!Panel||!Help||!Result||!Fabric.Ready||!Shoe.Ready)return;
#if UNITY_EDITOR
            if(!GameplayHost||GameplayHost.Runtime==null||GameplayHost.Runtime.Paused)return;
            if(!open)previousDraw=GameplayHost.DrawPanel;
            GameplayHost.DrawPanel=SuppressLegacyBody;
            GameplayHost.Runtime.SetModal(FullCaseModal.Comparison);
#endif
            open=true;Panel.SetActive(true);Apply();
        }
#if UNITY_EDITOR
        void SuppressLegacyBody(Rect area){}
#endif
        public void Close()
        {
            if(!open)return;
            open=false;if(Panel)Panel.SetActive(false);
#if UNITY_EDITOR
            if(GameplayHost)
            {
                GameplayHost.DrawPanel=previousDraw;
                if(GameplayHost.Runtime!=null&&GameplayHost.Runtime.Modal==FullCaseModal.Comparison)GameplayHost.Runtime.Cancel();
            }
#endif
        }
        public void ToggleMode(){if(open)SetMode(1-mode);}
        void SetMode(int value){mode=value;Apply();}
        public void NextSample(){Select(1);}
        public void PreviousSample(){Select(-1);}
        void Select(int direction)
        {
            if(!open)return;
            Current.selected=(Current.selected+direction+3)%3;Current.turns=0;
            Current.zoomed=false;Current.placed=false;Current.result="";Apply();
        }
        public void Rotate(){if(!open||Current.selected<0)return;Current.turns=(Current.turns+1)%4;Current.placed=false;Apply();}
        public void Zoom()
        {
            if(!open)return;
            Current.zoomed=!Current.zoomed;
            if(Current.zoomed)Current.inspected.Add(Mathf.Max(0,Current.selected));
            Apply();
        }
        public void Place()
        {
            if(!open)return;
            var s=Current;
            s.placed=s.selected>=0;
            bool match=s.placed&&s.turns==0&&s.inspected.Contains(s.selected)&&Visual.Features(s.selected)==Visual.Expected;
            s.result=match?"Ghép được":"Không ghép được";
            if(match){s.completed=true;RecordObservation();}
            Apply();
        }
        bool SourcesReady()
        {
#if UNITY_EDITOR
            if(!GameplayHost||GameplayHost.Runtime==null||!GameplayHost.Runtime.HasPermission("test.samples"))return false;
            string first=mode==0?"fabric":"shoeprint",second=mode==0?"coat":"shoe";
            return verifiedSources.Contains(first)&&verifiedSources.Contains(second)&&
                GameplayHost.Runtime.GetRecords().Any(x=>x.id==first&&x.viewed)&&
                GameplayHost.Runtime.GetRecords().Any(x=>x.id==second&&x.viewed);
#else
            return false;
#endif
        }
        void RecordObservation()
        {
#if UNITY_EDITOR
            if(!SourcesReady()||!InvestigationBinding||InvestigationBinding.Adapter==null)return;
            var dossier=InvestigationBinding.Adapter.Session.dossier;if(dossier==null||dossier.finalized)return;
            string id=mode==0?"T5.fabric":"T5.shoe";
            if(dossier.observations.Any(x=>x.id==id))return;
            dossier.observations.Add(new ObservationRecord{id=id,kind="observation",source="T5_PHYSICAL_MATCH_TEST_ONLY",
                text=mode==0?"Mép rách, đoạn chỉ và họa tiết dệt khớp mẫu cổ tay áo đã thu; không xác định thời điểm hoặc người kéo D.":
                "Chỗ mòn và vết khuyết gót khớp mẫu giày đã thu; chỉ hỗ trợ nhận diện, không xác định tuyệt đối hoặc thứ tự dấu vết."});
#endif
        }
        void Apply()
        {
            if(!open||!Fabric.Ready||!Shoe.Ready)return;
            Fabric.Root.SetActive(mode==0);Shoe.Root.SetActive(mode==1);
            var s=Current;var b=Visual;int shown=Mathf.Max(0,s.selected);
            for(int i=0;i<3;i++)
            {
                var t=b.Sample(i);t.gameObject.SetActive(i==shown);
                if(i!=shown)continue;
                t.anchoredPosition=s.placed?b.Target.anchoredPosition:InspectPosition;
                t.localRotation=Quaternion.Euler(0,0,90*s.turns);
                t.localScale=Vector3.one*(s.zoomed?Magnification:1);
            }
            b.Target.localScale=Vector3.one*(s.zoomed?Magnification:1);
            Result.text=s.result;
            Help.text=(mode==0?"VẢI • đối chiếu mép rách, đoạn chỉ, họa tiết dệt":"GIÀY • đối chiếu chỗ mòn, khuyết gót, vân đế")+
                "\nTab: chọn mẫu • Q: xoay • Z: phóng • F: đặt • R: cất • 1/2: vải/giày"+
                "\nTay cầm: D-pad chọn • LB xoay • RB phóng • Y đổi phần • A đặt/chọn • B cất"+
                "\nMẫu "+(shown+1)+(s.selected<0?" (chưa chọn)":"")+
                (SourcesReady()?" • Nguồn đã thu":" • Cần xem đủ hai nguồn vật chứng và được phép nhận mẫu để ghi hồ sơ");
        }
    }
}
