using System;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.InputSystem;
#if UNITY_EDITOR
using ConRoi.Core;
using ConRoi.Interaction;
using ConRoi.Investigation.V36.R107;
using ConRoi.PreviewLocal.FunctionalIntegration;
using ConRoi.Investigation;
#endif

namespace ConRoi.Minigames
{
    // Authored uGUI and scene references only. Never creates objects or UI.
    [UnityEngine.Scripting.APIUpdating.MovedFrom(true, "ConRoi.PreviewLocal.Investigation37", "Assembly-CSharp", "PreviewT4RepairMatch37")]
    public sealed class PuppetComparison : MonoBehaviour
    {
        public enum Puppet { Unassigned, R03, R12 }
        [Header("Authored scene sources (assign in Inspector)")]
        public GameObject R03;
        public GameObject R12;
        public GameObject SuspensionSource;
        public GameObject PropLabelSource;
        [Header("Authored uGUI (assign in Inspector)")]
        public GameObject Panel;
        public Button CardButton;
        public Button CordButton;
        public Button LabelButton;
        public Button CheckButton;
        public Button CloseButton;
        public Text Feedback;
        [TextArea(3, 6)] public string RepairCard = "Thẻ buổi sửa: rối sân khấu lớn R-12. Đối chiếu với dây treo còn ở vị trí sửa và nhãn R-12. R-03 là rối tập của xưởng.";
        [Header("Investigation integration — validation pending")]
#if UNITY_EDITOR
        [FormerlySerializedAs("Host")]
        public ConRoi.Core.GameplaySessionHost GameplayHost;
        [FormerlySerializedAs("Context")]
        public PreviewLiveMechanismBinding InvestigationBinding;
#endif
        public UnityEvent ValidatedMatch = new UnityEvent();
        [SerializeField] Puppet card, cord, label;
        [SerializeField] bool completed;
        [SerializeField] int validSubmissions;
        bool open;
#if UNITY_EDITOR
        Action<Rect> previousDraw;
#endif
        public bool Completed => completed;
        public string AssignmentSignature => card + "/" + cord + "/" + label;
        public int ValidSubmissions => validSubmissions;

        // Button actions are authored as persistent UnityEvents in the Inspector.
        void OnDisable() { Close(); }
        void LateUpdate()
        {
#if UNITY_EDITOR
            if (!GameplayHost || GameplayHost.Runtime == null) return;
            if (open && (GameplayHost.Runtime.Modal != FullCaseModal.Comparison || GameplayHost.Runtime.Paused))
            { Close(); return; }
            var keyboard = Keyboard.current;
            if (!open && !GameplayHost.Runtime.Paused && keyboard != null && keyboard.eKey.wasPressedThisFrame &&
                GameplayHost.Focused && (GameplayHost.Focused.StableId == "r03" || GameplayHost.Focused.StableId == "r12")) Open();
#endif
        }
        public void Open()
        {
            if (!Panel || !Feedback || !R03 || !R12 || !SuspensionSource || !PropLabelSource) return;
#if UNITY_EDITOR
            if (!GameplayHost || GameplayHost.Runtime == null || GameplayHost.Runtime.Paused || GameplayHost.Runtime.Location != "workshop") return;
            if (!open) previousDraw = GameplayHost.DrawPanel;
            GameplayHost.DrawPanel = SuppressLegacyBody;
            GameplayHost.Runtime.SetModal(FullCaseModal.Comparison);
#endif
            open = true; Panel.SetActive(true); Show("Chọn con rối cho từng nguồn, rồi bấm Đối chiếu.");
        }
#if UNITY_EDITOR
        void SuppressLegacyBody(Rect area) { }
#endif
        public void Close()
        {
            if (!open) return;
            open = false;
            if (Panel) Panel.SetActive(false);
#if UNITY_EDITOR
            if (GameplayHost)
            {
                GameplayHost.DrawPanel = previousDraw;
                if (GameplayHost.Runtime != null && GameplayHost.Runtime.Modal == FullCaseModal.Comparison) GameplayHost.Runtime.Cancel();
            }
#endif
        }
        static Puppet Next(Puppet value) => (Puppet)(((int)value + 1) % 3);
        public void CycleCard() { if (!open) return; card = Next(card); Show("Đã đổi lựa chọn thẻ."); }
        public void CycleCord() { if (!open) return; cord = Next(cord); Show("Đã đổi lựa chọn dây treo."); }
        public void CycleLabel() { if (!open) return; label = Next(label); Show("Đã đổi lựa chọn nhãn."); }
        public void Check()
        {
            if (!open) return;
            if (card == Puppet.Unassigned || cord == Puppet.Unassigned || label == Puppet.Unassigned)
            { Show("Chưa ghép đủ ba nguồn; chưa ghi nhận quan sát."); return; }
            if (card != Puppet.R12 || cord != Puppet.R12 || label != Puppet.R12)
            { Show("Chưa khớp. Đọc mã trên thẻ, dây treo tại vị trí sửa và nhãn; chưa ghi nhận quan sát."); return; }
            if (!R03 || !R12 || !SuspensionSource || !PropLabelSource)
            { Show("Thiếu reference nguồn; không ghi nhận quan sát."); return; }
            if (!completed) { completed = true; validSubmissions++; ValidatedMatch.Invoke(); }
            bool recorded = RecordValidatedObservation();
            Show("R-03 không khớp buổi sửa R-12. " + (recorded ? "Đã ghi kết quả đối chiếu vào hồ sơ." : "Ghép đúng; chức năng ghi hồ sơ chưa sẵn sàng.") +
                " Không xác định người vận hành D, người gây ngã, thời điểm hay ý định.");
        }
        bool RecordValidatedObservation()
        {
#if UNITY_EDITOR
            if (!completed || !InvestigationBinding || InvestigationBinding.Adapter == null) return false;
            var dossier = InvestigationBinding.Adapter.Session.dossier;
            if (dossier == null || dossier.finalized) return false;
            // Existing RAM list/schema; only this validated source, never P2.staged or T10.
            if (!dossier.observations.Exists(o => o.id == "R03R12"))
                dossier.observations.Add(new ObservationRecord { id = "R03R12", source = "T4_REPAIR_MATCH_TEST_ONLY",
                    kind = "observation", text = "Thẻ buổi sửa, dây treo và nhãn cùng khớp R-12; R-03 là rối tập, không phải rối đang sửa." });
            return true;
#else
            return false;
#endif
        }
        static string PuppetLabel(Puppet puppet) => puppet == Puppet.Unassigned ? "Chưa chọn" : puppet == Puppet.R03 ? "R-03" : "R-12";
        void Show(string message)
        {
            if (Feedback) Feedback.text = "T4 • ĐỐI CHIẾU R-03 / R-12\n" + RepairCard +
                "\nThẻ → " + PuppetLabel(card) + "   |   Dây treo → " + PuppetLabel(cord) + "   |   Nhãn → " + PuppetLabel(label) +
                "\n" + message;
        }
    }
}
