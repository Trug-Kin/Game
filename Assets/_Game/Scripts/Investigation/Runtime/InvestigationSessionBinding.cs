using System;
using System.Linq;
using UnityEngine;
using ConRoi.Core;
using ConRoi.Minigames;
using ConRoi.Investigation.V36.R107;
using ConRoi.PreviewLocal.MechTest;

namespace ConRoi.Investigation
{
    // Logic-only bridge. The component and all design references are authored in the Editor.
    [UnityEngine.Scripting.APIUpdating.MovedFrom(true, "ConRoi.PreviewLocal.FunctionalIntegration", "Assembly-CSharp", "PreviewLiveMechanismBinding")]
    public sealed class InvestigationSessionBinding : MonoBehaviour
    {
        [Tooltip("The existing gameplay host assigned in the Inspector, never found or created at runtime.")]
        public GameplaySessionHost GameplayHost;
        FullInvestigationRuntime bound;
        Func<InvestigationSession> sessionProvider;
        public InvestigationSession Session => sessionProvider?.Invoke();
        public bool IsBound => isActiveAndEnabled && GameplayHost && bound != null &&
            GameplayHost.Runtime == bound && bound.InvestigationModelActive && Session != null;

        // UI readers receive detached records. Existing legacy Session consumers remain transitional.
        // Mutating returned records or nested grounds never writes to the canonical dossier.
        public ObservationRecord[] ReadObservations() => !IsBound ? Array.Empty<ObservationRecord>() :
            Session.dossier.observations.Select(o => new ObservationRecord {
                id=o.id, source=o.source, kind=o.kind, text=o.text
            }).ToArray();
        public ConclusionClaim[] ReadClaims() => !IsBound ? Array.Empty<ConclusionClaim>() :
            Session.dossier.claims.Select(c => new ConclusionClaim {
                id=c.id, claim=c.claim, grounds=c.grounds.ToList()
            }).ToArray();
        public HypothesisNote[] ReadNotes() => !IsBound ? Array.Empty<HypothesisNote>() :
            Session.dossier.notes.Select(n => new HypothesisNote {
                hypothesis=n.hypothesis, observation=n.observation, mark=n.mark
            }).ToArray();

        // A provider keeps RAM restore/replacement on the same canonical session; no disk IO.
        public void Bind(FullInvestigationRuntime runtime, Func<InvestigationSession> currentSession)
        {
            if (runtime == null) throw new ArgumentNullException(nameof(runtime));
            if (currentSession == null) throw new ArgumentNullException(nameof(currentSession));
            if (!GameplayHost || GameplayHost.Runtime != runtime)
                throw new InvalidOperationException("Assign GameplayHost in the Inspector and initialize it before binding the investigation session.");
            bound = runtime;
            sessionProvider = currentSession;
        }

        public bool TryRecordPuppetComparison(PuppetComparison source)
        {
            if (!IsBound || !source || !source.isActiveAndEnabled || !source.IsConfigured ||
                source.GameplayHost != GameplayHost || source.InvestigationBinding != this ||
                !source.CanRecordObservation || bound.Paused || bound.Location != "workshop" ||
                bound.Modal != FullCaseModal.Comparison) return false;
            return RecordOnce("R03R12", "T4_REPAIR_MATCH_TEST_ONLY",
                "Thẻ buổi sửa, dây treo và nhãn cùng khớp R-12; R-03 là rối tập, không phải rối đang sửa.");
        }

        public bool TryRecordPhysicalComparison(PhysicalEvidenceComparison source)
        {
            if (!IsBound || !source || !source.isActiveAndEnabled || !source.IsConfigured ||
                source.GameplayHost != GameplayHost || source.InvestigationBinding != this ||
                !source.CanRecordObservation || bound.Paused || bound.Modal != FullCaseModal.Comparison) return false;
            return source.IsFabricMode
                ? RecordOnce("T5.fabric", "T5_PHYSICAL_MATCH_TEST_ONLY",
                    "Mép rách, đoạn chỉ và họa tiết dệt khớp mẫu cổ tay áo đã thu; không xác định thời điểm hoặc người kéo D.")
                : RecordOnce("T5.shoe", "T5_PHYSICAL_MATCH_TEST_ONLY",
                    "Chỗ mòn và vết khuyết gót khớp mẫu giày đã thu; chỉ hỗ trợ nhận diện, không xác định tuyệt đối hoặc thứ tự dấu vết.");
        }

        bool RecordOnce(string id, string provenance, string text)
        {
            // A legacy provider may be readable, but comparison writes must use this adapter's owner.
            return Adapter != null && ReferenceEquals(Session, Adapter.Session) && Adapter.RecordComparison(id, provenance, text);
        }

        public InvestigationSession ReadSessionSnapshot() => !IsBound ? null : InvestigationSerializer.Clone(Session);
        public int SessionGeneration => IsBound && Adapter != null && ReferenceEquals(Session, Adapter.Session) ? Adapter.SessionGeneration : -1;

        // Runtime presentation and Inspector-authored configuration are shared by Editor and Player.
        public GameplayConfiguration Configuration;
        public MechTestConfig Parameters;
        public ConRoi.UI.HypothesisBoardUI NotesView;
        public ConRoi.UI.MechanismBoardUI MechanismView;
        public ConRoi.UI.ConclusionPanelUI ClaimsView;
        bool configurationErrorReported;
        public InvestigationPresentationAdapter Adapter { get; private set; }

        public bool TryBind()
        {
            if (!Application.isPlaying || !isActiveAndEnabled) return false;
            if (!Configuration || !Parameters || !GameplayHost || Configuration.Host != GameplayHost)
            {
                if (!configurationErrorReported)
                    Debug.LogError("Investigation binding is not configured. Assign GameplayHost, Configuration (with the same Host), Parameters and views in the Inspector before Play Mode.", this);
                configurationErrorReported = true;
                return false;
            }
            configurationErrorReported = false;
            if (GameplayHost.Runtime == null) return false;
            if (bound == GameplayHost.Runtime && Adapter != null && !Adapter.IsDisposed) { Adapter.Activate(); return true; }
            Adapter?.Dispose();
            Adapter = new InvestigationPresentationAdapter(Configuration, Parameters.parameters, NotesView, MechanismView, ClaimsView);
            Bind(GameplayHost.Runtime, () => Adapter.Session);
            return true;
        }
        void Update() { if (TryBind()) Adapter.Tick(Time.unscaledDeltaTime); }
        void OnEnable() { if (Application.isPlaying) TryBind(); }
        void OnDisable() { Adapter?.Suspend(); }
        void OnDestroy() { Adapter?.Dispose(); Adapter = null; bound = null; sessionProvider = null; }
    }
}
