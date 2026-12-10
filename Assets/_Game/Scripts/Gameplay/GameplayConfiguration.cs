using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using ConRoi.Interaction;
using ConRoi.Investigation;
using ConRoi.Investigation.V36.R107;

namespace ConRoi.Core
{
    [DefaultExecutionOrder(100)]
    [UnityEngine.Scripting.APIUpdating.MovedFrom(true,"ConRoi.PreviewLocal","Assembly-CSharp","PreviewLocalConfiguration")]
    public sealed class GameplayConfiguration : MonoBehaviour
    {
        [Header("Investigation configuration — content acceptance remains separate")]
        public InvestigationData Data;
        public string ProfileKey="owner-preview-01";
        public GameplaySessionHost Host;
        public Transform[] Zones,Spawns;
        public string[] LocationIds;
        public InteractionTarget[] Targets;
        public string[] ModelIds;
        public GameObject[] Models;
        public Canvas Canvas;
        public GameObject ModalRoot;
        public Text Header,Goal,Prompt,Footer,EndingText;
        public ConRoi.UI.MechanismView TrialView,ClipView;
        public Transform EndingStage;
        public Camera PlayerCamera;
        public UnityEngine.EventSystems.EventSystem EventSystem;
        [Header("Runtime composition — assign existing scene objects in Inspector")]
        public bool UseRuntimeComposition=true;
        public InvestigationSessionBinding InvestigationBinding;
        public Text CaseContent;
        public GameObject InteractionReticle;
        [NonSerialized] public Action<string> Command;
        ConRoi.UI.InvestigationCasePresenter presenter;
        bool acceptanceLog;
        float nextReceipt;
        string lastReceipt;
        public bool RuntimeConfigured => Data && Data.Catalog!=null && Host && Host.IsConfigured && InvestigationBinding &&
            InvestigationBinding.Configuration==this && InvestigationBinding.GameplayHost==Host &&
            Canvas && ModalRoot && Header && Goal && Prompt && Footer && EndingText && PlayerCamera && PlayerCamera==Host.Eye && EventSystem &&
            CaseContent && InteractionReticle && LocationIds!=null && Zones!=null && Spawns!=null &&
            LocationIds.Length==Zones.Length && Zones.Length==Spawns.Length &&
            LocationIds.Distinct().Count()==LocationIds.Length &&
            LocationIds.OrderBy(id=>id).SequenceEqual(Data.Catalog.locations.Select(l=>l.id).OrderBy(id=>id)) &&
            Zones.All(z=>z && z.gameObject.scene==gameObject.scene) && Spawns.All(s=>s && s.gameObject.scene==gameObject.scene) &&
            Targets!=null && Targets.All(t=>t) && Targets.Select(t=>t.Key).Distinct().Count()==Targets.Length;
        void Start()
        {
            if(!UseRuntimeComposition)return;
            if(!RuntimeConfigured){Debug.LogError("Runtime composition is not configured. Assign Data, Host, Binding, CaseContent, Reticle and all existing scene references in Inspector.",this);enabled=false;return;}
            var runtime=new FullInvestigationRuntime(Data.Catalog);
            Host.Zones.Clear();Host.Spawns.Clear();Host.Targets.Clear();
            for(int i=0;i<LocationIds.Length;i++){Host.Zones.Add(LocationIds[i],Zones[i].gameObject);Host.Spawns.Add(LocationIds[i],Spawns[i].position);}
            foreach(var target in Targets)Host.Targets.Add(target.Key,target);
            presenter=new ConRoi.UI.InvestigationCasePresenter(this);
            Host.Inspect=presenter.Inspect;Host.Talk=presenter.Talk;
            Host.DescribeTarget=t=>ConRoi.Presentation.InvestigationPresentationText.Target(runtime,t);
            Host.PresentResult=(target,result)=>ConRoi.Presentation.InvestigationPresentationText.Present(runtime,result,target);
            Host.Guide=()=>ConRoi.Presentation.InvestigationPresentationText.Next(runtime);
            if(Host.Visible==null)Host.Visible=()=>Application.isFocused;
            Host.TextInputFocused=()=>false;
            Host.Profile=null;Command=presenter.Command;
            Host.Initialize(runtime);
            if(!InvestigationBinding.TryBind())Debug.LogError("Runtime composition could not bind the Inspector-authored investigation views.",this);
            acceptanceLog=Environment.GetCommandLineArgs().Contains("-conroi-acceptance-log");
            if(acceptanceLog)Debug.Log("CONROI_RUNTIME_START "+typeof(GameplayConfiguration).Assembly.GetName().Name+" | "+gameObject.scene.path+" | "+Data.Catalog.id);
        }
        void Update(){if(UseRuntimeComposition && presenter!=null)presenter.Tick();}
        void LateUpdate()
        {
            if(!UseRuntimeComposition || presenter==null || !Host.IsInitialized)return;
            var runtime=Host.Runtime;bool open=runtime.Modal!=FullCaseModal.None || runtime.Paused;
            if(ModalRoot.activeSelf!=open)ModalRoot.SetActive(open);
            InteractionReticle.SetActive(!open);
            Header.text="CON RỐI • "+ConRoi.Presentation.InvestigationPresentationText.Place(runtime.Location)+(runtime.Paused?" / TẠM DỪNG":"");
            Goal.text=ConRoi.Presentation.InvestigationPresentationText.Next(runtime);
            Prompt.text=open?"Esc: trở lại • chọn tác vụ ở thanh bên":Host.Focused?"E • "+Host.Focused.Label:"WASD • chuột • E tương tác • P hồ sơ • Esc tạm dừng/địa điểm";
            Footer.text="Nội dung kết thúc chưa nghiệm thu. Hồ sơ chỉ trong RAM.\n"+Host.LastFeedback;
            bool menu=presenter.IsPresenting;
            if(CaseContent.gameObject.activeSelf!=menu)CaseContent.gameObject.SetActive(menu);
            if(menu)CaseContent.text=presenter.BodyText();
            EventSystem.sendNavigationEvents=!menu;
            if(menu && EventSystem.currentSelectedGameObject)EventSystem.SetSelectedGameObject(null);
            if(acceptanceLog && Time.unscaledTime>=nextReceipt && InvestigationBinding.Adapter!=null)
            {
                nextReceipt=Time.unscaledTime+1;
                var state=InvestigationBinding.Adapter.SnapshotForChecks();
                state["location"]=runtime.Location;state["canMove"]=runtime.CanMove;
                state["inputContext"]=new Newtonsoft.Json.Linq.JObject {
                    ["hostActive"]=Host.isActiveAndEnabled, ["configured"]=Host.IsConfigured,
                    ["focused"]=Application.isFocused, ["worldInput"]=Host.WorldInputAvailable,
                    ["movementEnabled"]=Host.Movement.enabled, ["actionsEnabled"]=Host.Movement.GameplayActionsEnabled,
                    ["lookEnabled"]=Host.Look.enabled, ["cursorLocked"]=Cursor.lockState==CursorLockMode.Locked,
                    ["cursorVisible"]=Cursor.visible
                };
                state["eyePosition"]=Host.Eye.transform.position.ToString("F3");state["eyeForward"]=Host.Eye.transform.forward.ToString("F3");
                state["lastWorldKey"]=Host.LastWorldKey;state["evidence"]=Newtonsoft.Json.Linq.JArray.FromObject(runtime.GetRecords());
                state["heard"]=Newtonsoft.Json.Linq.JArray.FromObject(runtime.GetHeardStatements());
                state["samplePermission"]=runtime.HasPermission("test.samples");
                state["caseText"]=menu?CaseContent.text:"";
                string receipt=state.ToString(Newtonsoft.Json.Formatting.None);
                if(receipt!=lastReceipt){lastReceipt=receipt;Debug.Log("CONROI_RUNTIME_STATE "+receipt);}
            }
        }
        void OnDestroy(){if(UseRuntimeComposition){Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}}
        public void Notebook()=>Command?.Invoke("Inspect");
        public void Cipher()=>Command?.Invoke("Cipher");
        public void Compare()=>Command?.Invoke("Comparison");
        public void Media()=>Command?.Invoke("Media");
        public void Reconstruction()=>Command?.Invoke("Reconstruction");
        public void Conclusions()=>Command?.Invoke("Conclusions");
        public void Back()=>Command?.Invoke("back");
        public void Pause()=>Command?.Invoke("pause");
        public void Save()=>Command?.Invoke("save");
        public void Load()=>Command?.Invoke("load");
        public void DebugPanel()=>Command?.Invoke("debug");
    }
}
