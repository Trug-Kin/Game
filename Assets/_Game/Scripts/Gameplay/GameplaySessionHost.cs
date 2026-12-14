using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;
using ConRoi.Investigation.V36.R107;
namespace ConRoi.Core
{
    [DefaultExecutionOrder(-200)]
    [UnityEngine.Scripting.APIUpdating.MovedFrom(true, "ConRoi.Gameplay.TestOnly", "Assembly-CSharp", "FullCasePlayHost")]
    public sealed class GameplaySessionHost : MonoBehaviour
    {
        public FullInvestigationRuntime Runtime {get;private set;}
        public DieuKhienDiChuyen Movement;public DieuKhienGocNhin Look;public Camera Eye;
        public readonly Dictionary<string,GameObject> Zones=new Dictionary<string,GameObject>();
        public readonly Dictionary<string,Vector3> Spawns=new Dictionary<string,Vector3>();
        public readonly Dictionary<string,ConRoi.Interaction.InteractionTarget> Targets=new Dictionary<string,ConRoi.Interaction.InteractionTarget>();
        public Func<bool> TextInputFocused;public Action<Rect> DrawPanel;public Func<string,FullActionResult> Inspect,Talk;
        public Func<string> Guide;public Func<bool> DebugIds;public Func<ConRoi.Interaction.InteractionTarget,string> DescribeTarget;public Func<ConRoi.Interaction.InteractionTarget,FullActionResult,FullActionResult> PresentResult;public string LastFeedback {get;private set;}="";
        public Action<bool> CursorContextChanged;bool? cursorWorld;
        public Action<FullActionResult> Feedback;public Func<bool> Visible;
        public ConRoi.Interaction.InteractionTarget Focused {get;private set;}
        public string LastWorldKey {get;private set;}="";
        public int RayInteractions {get;private set;}
        public Vector2 LastPointer {get;private set;}public int PointerEvents {get;private set;}public int KeyEvents {get;private set;}
        [Header("Context notifications — Inspector-authored listeners")]
        public UnityEvent<string> LocationChanged = new UnityEvent<string>();
        public UnityEvent<bool> PauseChanged = new UnityEvent<bool>();
        public UnityEvent<FullCaseModal> ModalChanged = new UnityEvent<FullCaseModal>();
        // Notification only: listeners must not grant observations or replace source validation.
        public event Action<ConRoi.Interaction.InteractionTarget, FullActionResult> InteractionCompleted;
        public string LocationId => initialized ? Runtime.Location : "";
        public FullCaseModal ActiveModal => initialized ? Runtime.Modal : FullCaseModal.None;
        public bool IsPaused => initialized && Runtime.Paused;
        public bool WorldInputAvailable => initialized && isActiveAndEnabled && Application.isFocused &&
            IsConfigured && !transitionInProgress && Movement.controller.enabled && Runtime.CanMove && (Visible == null || Visible());
        object context;string location="";bool initialized, transitionInProgress;
        bool contextPublished, publishedPaused;
        string publishedLocation;
        FullCaseModal publishedModal;
        public bool IsConfigured => Movement && Movement.IsConfigured && Look && Eye && Look.IsConfiguredFor(Movement, Eye.transform);
        bool configurationErrorReported;
        public bool IsInitialized => initialized;
        // Logic-only initialization of existing Inspector-authored objects.
        // The remaining Editor composition supplies the runtime and delegates.
        public void Initialize(FullInvestigationRuntime runtime)
        {
            if (runtime == null) throw new ArgumentNullException(nameof(runtime));
            if (!IsConfigured)
                throw new InvalidOperationException("Gameplay host requires the Player controller and matching Look Player/Eye references assigned in the Inspector before initialization.");
            if (Runtime != null) Runtime.Changed -= Refresh;
            Runtime = runtime;
            Runtime.Changed += Refresh;
            initialized = true;
            // Initial pose is authored in the scene, not established by startup code.
            context = Runtime.DataContext; location = Runtime.Location;
            contextPublished = false;
            Refresh();
        }
        public bool HasTransitionDestination(string destination)
        {
            return !string.IsNullOrWhiteSpace(destination) && Zones.TryGetValue(destination, out var zone) && zone &&
                Spawns.TryGetValue(destination, out var point) &&
                !float.IsNaN(point.x) && !float.IsInfinity(point.x) &&
                !float.IsNaN(point.y) && !float.IsInfinity(point.y) &&
                !float.IsNaN(point.z) && !float.IsInfinity(point.z);
        }
        public bool CanTransition(string destination, bool fromPauseMenu = false) =>
            initialized && isActiveAndEnabled && IsConfigured && !transitionInProgress &&
            SceneTransitionContract.Check(Runtime, destination, HasTransitionDestination(destination), fromPauseMenu).Success;
        public FullActionResult TryTransition(string destination, bool fromPauseMenu = false)
        {
            if (!initialized || !isActiveAndEnabled || !IsConfigured || !Movement.controller.enabled)
                return FullActionResult.Fail("configuration", "Điều khiển chuyển địa điểm chưa sẵn sàng.");
            if (!Application.isFocused || (Visible != null && !Visible()))
                return FullActionResult.Fail("focus", "Hãy trở lại cửa sổ trò chơi trước khi chuyển nơi.");
            if (transitionInProgress) return FullActionResult.Fail("busy", "Đang chuyển địa điểm.");
            var check = SceneTransitionContract.Check(Runtime, destination, HasTransitionDestination(destination), fromPauseMenu);
            if (!check.Success) return check;
            transitionInProgress = true; Focused = null;
            try
            {
                OwnInput();
                return SceneTransitionContract.TryTransition(Runtime, destination, HasTransitionDestination(destination), fromPauseMenu);
            }
            finally { transitionInProgress = false; OwnInput(); }
        }
        void Refresh(){if(!initialized)return;if(!IsConfigured){OwnInput();return;}bool reset=context!=Runtime.DataContext||location!=Runtime.Location;context=Runtime.DataContext;location=Runtime.Location;
            foreach(var z in Zones)z.Value.SetActive(KeepZoneGeometryVisible||z.Key==location);
            var local=new HashSet<string>(Runtime.GetLocalEvidence().Select(e=>e.id));
            foreach(var t in Targets.Values){if(t.Action==ConRoi.Interaction.InteractionAction.Evidence)t.gameObject.SetActive(t.LocationId==location&&local.Contains(t.StableId));else if(KeepZoneGeometryVisible)t.gameObject.SetActive(t.LocationId==location);}
            if(reset&&Spawns.TryGetValue(location,out var point)){Movement.controller.enabled=false;Movement.transform.position=point;Movement.transform.rotation=Quaternion.identity;Eye.transform.localRotation=Quaternion.identity;Look.RestorePitch(0);Movement.ResetVerticalMotion();Movement.controller.enabled=true;}
            foreach(var target in Targets.Values){if(DescribeTarget!=null)target.Label=DescribeTarget(target);if(target.Sign)target.Sign.text=target.Label;}
            OwnInput();
        }
        void SetWorldInput(bool world)
        {
            if (Movement) Movement.enabled = world;
            if (Look) Look.enabled = world;
            Cursor.lockState = world ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !world;
            // Publish only after controls/cursor match the notification; cache before callbacks.
            if (cursorWorld != world) { cursorWorld = world; CursorContextChanged?.Invoke(world); }
        }
        void OwnInput()
        {
            if (!initialized) return;
            if (!IsConfigured && !configurationErrorReported)
                Debug.LogError("Gameplay input references changed or are incomplete. Assign matching Player/controller/Look/Eye in the Inspector; input is unavailable.", this);
            configurationErrorReported = !IsConfigured;
            SetWorldInput(WorldInputAvailable);
            PublishContextChanges();
        }
        void OnEnable() { if (initialized) OwnInput(); }
        void OnDisable() { if (initialized) { Focused = null; SetWorldInput(false); } }
        void OnApplicationFocus(bool focused) { if (initialized) OwnInput(); }
        void PublishContextChanges()
        {
            // Cache before invoking callbacks; repeated frames/Runtime.Changed are not repeated cues.
            string nextLocation = Runtime.Location;
            bool nextPaused = Runtime.Paused;
            FullCaseModal nextModal = Runtime.Modal;
            bool locationChanged = !contextPublished || publishedLocation != nextLocation;
            bool pauseChanged = !contextPublished || publishedPaused != nextPaused;
            bool modalChanged = !contextPublished || publishedModal != nextModal;
            contextPublished = true;
            publishedLocation = nextLocation;
            publishedPaused = nextPaused;
            publishedModal = nextModal;
            if (locationChanged) LocationChanged?.Invoke(nextLocation);
            if (pauseChanged) PauseChanged?.Invoke(nextPaused);
            if (modalChanged) ModalChanged?.Invoke(nextModal);
        }
        void Update(){if(!initialized)return;var k=Application.isFocused?Keyboard.current:null;
            if(k!=null&&(Visible==null||Visible())){if(k.escapeKey.wasPressedThisFrame){if(Runtime.Modal!=FullCaseModal.None)Runtime.Cancel();else Runtime.SetPaused(!Runtime.Paused);}
                bool typing=Runtime.Modal!=FullCaseModal.None&&(TextInputFocused?.Invoke()??false);
                if(!typing){if(k.f5Key.wasPressedThisFrame)Report(Runtime.TrySave(Profile));if(k.f6Key.wasPressedThisFrame)Report(Runtime.TryLoad(Profile));}
                if(k.pKey.wasPressedThisFrame&&!Runtime.Paused&&!(Runtime.Modal!=FullCaseModal.None&&(TextInputFocused?.Invoke()??false))){if(Runtime.Modal!=FullCaseModal.None)Runtime.Cancel();else Runtime.SetModal(FullCaseModal.Inspect);}}
            OwnInput();Focused=null;
            if(WorldInputAvailable&&!(k!=null&&(k.escapeKey.wasPressedThisFrame||k.pKey.wasPressedThisFrame))&&InvestigationSession.TryInteractionHit(Eye,Movement.transform,out var hit))Focused=hit.collider.GetComponentInParent<ConRoi.Interaction.InteractionTarget>();
            if(Focused&&k!=null&&k.eKey.wasPressedThisFrame){LastWorldKey=Focused.Key;RayInteractions++;Report(Interact(Focused),Focused);}
            if(Visible==null||Visible())Runtime.Advance(Mathf.Min(.1f,Time.unscaledDeltaTime));
        }
        void Report(FullActionResult result,ConRoi.Interaction.InteractionTarget target=null){var displayed=PresentResult?.Invoke(target,result)??result;LastFeedback=displayed.Message;Feedback?.Invoke(displayed);if(target)InteractionCompleted?.Invoke(target,result);}
        public bool KeepZoneGeometryVisible;public bool ExternalUi;public string Profile {get;set;}
        FullActionResult Interact(ConRoi.Interaction.InteractionTarget target){if(target.LocationId!=Runtime.Location)return FullActionResult.Fail("location","chưa nghiệm thu: nguồn không ở khu hiện tại.");
            switch(target.Action){case ConRoi.Interaction.InteractionAction.Evidence:if(Inspect==null)return FullActionResult.Fail("configuration","Thiếu cấu hình trình bày vật chứng; chưa thu vật.");var r=Runtime.TryCollect(target.StableId);return r.Success?Inspect(target.StableId):r;
                case ConRoi.Interaction.InteractionAction.Actor:return Talk!=null?Talk(target.StableId):FullActionResult.Fail("configuration","Thiếu cấu hình hội thoại.");
                case ConRoi.Interaction.InteractionAction.Travel:return TryTransition(target.StableId);
                case ConRoi.Interaction.InteractionAction.Page:Runtime.SetModal(target.Page);return FullActionResult.Ok("chưa nghiệm thu: bàn thao tác nối runtime thật.");
                case ConRoi.Interaction.InteractionAction.Appointment:return Runtime.TryOpenEndingSummary();default:return FullActionResult.Fail("target","chưa nghiệm thu: binding chưa có.");}
        }
#if UNITY_EDITOR
        // Transitional Editor presentation. Never builds fixed runtime UI.
        void OnGUI(){if(!initialized)return;if(Event.current.type==EventType.KeyDown||Event.current.type==EventType.KeyUp)KeyEvents++;if(Event.current.type==EventType.MouseDown||Event.current.type==EventType.MouseUp){LastPointer=Event.current.mousePosition;PointerEvents++;}if(ExternalUi){if(Runtime.Modal!=FullCaseModal.None||Runtime.Paused){var area=new Rect(Screen.width*.215f,Screen.height*.145f,Screen.width*.76f,Screen.height*.70f);GUI.BeginGroup(area);DrawPanel?.Invoke(area);GUI.EndGroup();}return;}GUI.Label(new Rect(12,8,Screen.width-24,45),"chưa nghiệm thu • Play Mode / controller thật + world proxy • WASD, chuột, E; P hồ sơ, Esc đóng/pause; F5/F6 profile riêng");
            if(Runtime.Modal!=FullCaseModal.None||Runtime.Paused){var panel=new Rect(12,55,Mathf.Min(Screen.width-24,1000),Screen.height-70);GUI.Box(panel,GUIContent.none);GUI.BeginGroup(panel);DrawPanel?.Invoke(panel);GUI.EndGroup();}
            else {GUI.Label(new Rect(Screen.width/2-8,Screen.height/2-12,25,25),"+");GUI.Label(new Rect(12,55,Screen.width-24,160),(Focused?"E • "+Focused.Label:"Đến bảng/vật/NPC, nhìn tâm vào collider trong 3.2 m")+"\n"+(Guide?.Invoke()??"")+"\n"+LastFeedback,new GUIStyle(GUI.skin.label){wordWrap=true});if(DebugIds?.Invoke()==true)GUI.Label(new Rect(12,220,Screen.width-24,45),"DEBUG • location="+Runtime.Location+" • target="+(Focused?Focused.StableId:""));}
        }
#endif
        void OnDestroy(){if(Runtime!=null)Runtime.Changed-=Refresh;if(initialized)SetWorldInput(false);}
    }
}
