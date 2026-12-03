using System;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using ConRoi.Core;
using ConRoi.Interaction;
using ConRoi.Investigation.V36.R107;
using ConRoi.PreviewLocal.FunctionalIntegration;
using ConRoi.Investigation;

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
        [FormerlySerializedAs("Host")]
        public ConRoi.Core.GameplaySessionHost GameplayHost;
        [FormerlySerializedAs("Context")]
        public ConRoi.Investigation.InvestigationSessionBinding InvestigationBinding;
        public UnityEvent ValidatedMatch = new UnityEvent();
        [SerializeField] Puppet card, cord, label;
        [SerializeField] bool completed;
        [SerializeField] int validSubmissions;
        bool open;
        Action<Rect> previousDraw;
        public bool IsOpen => open;
        public bool IsConfigured => GameplayHost && InvestigationBinding && Panel && Panel != gameObject &&
            Feedback && R03 && R12 && SuspensionSource && PropLabelSource &&
            CardButton && CordButton && LabelButton && CheckButton && CloseButton;
        public bool CanRecordObservation => open && completed && card == Puppet.R12 && cord == Puppet.R12 && label == Puppet.R12;
        public bool Completed => completed;
        public string AssignmentSignature => card + "/" + cord + "/" + label;
        public int ValidSubmissions => validSubmissions;

        // Button actions are authored as persistent UnityEvents in the Inspector.
        void OnDisable() { Close(); }
        void LateUpdate()
        {
            if (!GameplayHost || GameplayHost.Runtime == null) return;
            if (open && (GameplayHost.Runtime.Modal != FullCaseModal.Comparison || GameplayHost.Runtime.Paused))
            { Close(); return; }
            var keyboard = Keyboard.current;
            if (!open && !GameplayHost.Runtime.Paused && keyboard != null && keyboard.eKey.wasPressedThisFrame &&
                GameplayHost.Focused && (GameplayHost.Focused.StableId == "r03" || GameplayHost.Focused.StableId == "r12")) Open();
        }
        public void Open()
        {
            if (!IsConfigured || !InvestigationBinding.IsBound) return;
            if (!GameplayHost || GameplayHost.Runtime == null || GameplayHost.Runtime.Paused || GameplayHost.Runtime.Location != "workshop") return;
            if (!open) previousDraw = GameplayHost.DrawPanel;
            GameplayHost.DrawPanel = SuppressLegacyBody;
            GameplayHost.Runtime.SetModal(FullCaseModal.Comparison);
            open = true; Panel.SetActive(true); Show("Chọn con rối cho từng nguồn, rồi bấm Đối chiếu.");
        }
        void SuppressLegacyBody(Rect area) { }
        public void Close()
        {
            if (!open) return;
            open = false;
            if (Panel) Panel.SetActive(false);
            if (GameplayHost)
            {
                GameplayHost.DrawPanel = previousDraw;
                if (GameplayHost.Runtime != null && GameplayHost.Runtime.Modal == FullCaseModal.Comparison) GameplayHost.Runtime.Cancel();
            }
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
            return InvestigationBinding && InvestigationBinding.TryRecordPuppetComparison(this);
        }
        static string PuppetLabel(Puppet puppet) => puppet == Puppet.Unassigned ? "Chưa chọn" : puppet == Puppet.R03 ? "R-03" : "R-12";
        void Show(string message)
        {
            if (Feedback) Feedback.text = "ĐỐI CHIẾU RỐI SỬA • R-03 / R-12\n" + RepairCard +
                "\nThẻ → " + PuppetLabel(card) + "   |   Dây treo → " + PuppetLabel(cord) + "   |   Nhãn → " + PuppetLabel(label) +
                "\n" + message;
        }
    }
}
