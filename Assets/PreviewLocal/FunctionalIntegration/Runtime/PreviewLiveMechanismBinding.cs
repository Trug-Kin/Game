#if UNITY_EDITOR
using UnityEngine;
using ConRoi.PreviewLocal.MechTest;
using ConRoi.Investigation;
using ConRoi.Investigation.V36.R107;
namespace ConRoi.PreviewLocal.FunctionalIntegration
{
    // Existing serialized scene binding, now hosting the v3.7 RAM-only overlay.
    public sealed class PreviewLiveMechanismBinding : MonoBehaviour
    {
        public ConRoi.Core.GameplayConfiguration Configuration;
        public MechTestConfig Parameters;
        public ConRoi.UI.HypothesisBoardUI NotesView;
        public ConRoi.UI.MechanismBoardUI MechanismView;
        public ConRoi.UI.ConclusionPanelUI ClaimsView;
        FullInvestigationRuntime bound;
        bool configurationErrorReported;
        public InvestigationPresentationAdapter Adapter {get;private set;}
        public bool IsBound=>bound!=null&&bound.InvestigationModelActive&&Adapter!=null;
        public bool TryBind()
        {
            if(!Application.isPlaying)return false;
            if(!Configuration||!Parameters||!Configuration.Host)
            {
                if(!configurationErrorReported)
                {
                    Debug.LogError("Investigation binding is not configured. Assign Configuration (with Host) and Parameters in the Inspector before Play Mode.",this);
                    configurationErrorReported=true;
                }
                return false;
            }
            configurationErrorReported=false;
            if(Configuration.Host.Runtime==null)return false;
            if(bound==Configuration.Host.Runtime&&Adapter!=null)return true;
            Adapter=new InvestigationPresentationAdapter(Configuration,Parameters.parameters,NotesView,MechanismView,ClaimsView);
            bound=Configuration.Host.Runtime;return true;
        }
        void Update(){if(TryBind())Adapter.Tick(Time.unscaledDeltaTime);}
    }
}
#endif
