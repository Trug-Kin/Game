#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using ConRoi.Investigation;
using ConRoi.PreviewLocal.FunctionalIntegration;

namespace ConRoi.UI
{
    // Presentation for existing simulation data and Inspector-authored uGUI only.
    // Editor-bound composition remains a separate migration task.
    public sealed class MechanismBoardUI : MonoBehaviour
    {
        public ConRoi.Investigation.InvestigationSessionBinding Context;
        public GameObject Panel;
        public Text Selection, Report;
        public RectTransform Diagram, Door;
        public Text RepairPoint, ControlPoint, Person;
        public Button PreviousButton, NextButton, StartButton, ReleaseButton;
        public Button ClearHoldsButton, FastForwardButton, ToggleRunningButton;
        public Button RecordButton, NotesButton, CloseButton;
        int selectedScenario;
        bool configurationErrorReported;

        public bool IsConfigured => Context && Context.Configuration && Context.Configuration.EventSystem &&
            Context.MechanismView == this && Panel && Panel != gameObject && Selection && Report &&
            Diagram && Door && RepairPoint && ControlPoint && Person &&
            PreviousButton && NextButton && StartButton && ReleaseButton && ClearHoldsButton &&
            FastForwardButton && ToggleRunningButton && RecordButton && NotesButton && CloseButton;
        public bool IsPresenting(InvestigationPresentationAdapter adapter) =>
            isActiveAndEnabled && IsConfigured && Context.Adapter == adapter && adapter.MechanismOpen;
        InvestigationPresentationAdapter OpenAdapter =>
            IsConfigured && Context.Adapter != null && IsPresenting(Context.Adapter) ? Context.Adapter : null;

        void LateUpdate()
        {
            if (!IsConfigured)
            {
                if (Panel && Panel.activeSelf) Panel.SetActive(false);
                if (!configurationErrorReported)
                    Debug.LogError("Mechanism board UI is not configured. Assign its context, panel, text, diagram and buttons in the Inspector before Play Mode.", this);
                configurationErrorReported = true;
                return;
            }
            configurationErrorReported = false;
            var adapter = Context.Adapter;
            bool visible = adapter != null && IsPresenting(adapter);
            bool opened = visible && !Panel.activeSelf;
            if (Panel.activeSelf != visible) Panel.SetActive(visible);
            if (!visible) return;
            if (opened) Context.Configuration.EventSystem.SetSelectedGameObject(PreviousButton.gameObject);
            selectedScenario = Mathf.Clamp(selectedScenario, 0, adapter.BoardScenarioCount - 1);
            Selection.text = adapter.BoardSelectionText(selectedScenario);
            var kernel = adapter.Kernel;
            bool hasModel = kernel != null;
            ReleaseButton.interactable = hasModel;
            ClearHoldsButton.interactable = hasModel;
            FastForwardButton.interactable = hasModel;
            ToggleRunningButton.interactable = hasModel;
            RecordButton.interactable = hasModel && kernel.Done && !adapter.Session.dossier.finalized;
            if (Diagram.gameObject.activeSelf != hasModel) Diagram.gameObject.SetActive(hasModel);
            if (!hasModel)
            {
                Report.text = "Chọn một trong tám tình huống rồi bắt đầu. Chỉ ghi quan sát mô hình sau khi lượt thử hoàn tất.";
                Report.text += "\n" + adapter.PresentationNotice;
                return;
            }
            Report.text = kernel.Report + "\n" + kernel.Snapshot.scenario.expected +
                "\nTư=" + kernel.Model.State.tu + " • người tại ĐK=" + kernel.Model.State.operatorPosition;
            Report.text += "\n" + adapter.PresentationNotice;
            var model = kernel.Model;
            var config = model.Config;
            Vector2 hinge = Plot(config.Hinge), tip = Plot(model.Tip(model.State.angle));
            var delta = tip - hinge;
            Door.anchoredPosition = hinge;
            Door.sizeDelta = new Vector2(delta.magnitude, Door.sizeDelta.y);
            Door.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);
            RepairPoint.rectTransform.anchoredPosition = Plot(config.p) + new Vector2(12, -8);
            ControlPoint.rectTransform.anchoredPosition = Plot(config.dk);
            Person.rectTransform.anchoredPosition = Plot(model.State.tu);
        }

        // Reposition only the existing diagram elements as the model changes.
        static Vector2 Plot(Vector3 point) => new Vector2(-300 + point.x * 60, 20 + point.z * 60);
        public void PreviousScenario() { var a = OpenAdapter; if (a != null) selectedScenario = (selectedScenario + a.BoardScenarioCount - 1) % a.BoardScenarioCount; }
        public void NextScenario() { var a = OpenAdapter; if (a != null) selectedScenario = (selectedScenario + 1) % a.BoardScenarioCount; }
        public void StartScenario() => OpenAdapter?.StartBoardScenario(selectedScenario);
        public void Release() { var a = OpenAdapter; if (a?.Kernel == null) return; a.Kernel.Release(); a.Session.running = true; }
        public void ClearHolds() { var a = OpenAdapter; if (a?.Kernel == null) return; a.Kernel.ClearHolds(); a.Session.running = true; }
        public void FastForward() => OpenAdapter?.FastForwardBoard();
        public void ToggleRunning() { var a = OpenAdapter; if (a?.Kernel != null) a.Session.running = !a.Session.running; }
        public void RecordObservation() => OpenAdapter?.RecordModel();
        public void OpenNotes() { if (OpenAdapter != null) Context.Configuration.Media(); }
        public void Close() { var a = OpenAdapter; if (a != null) a.Runtime.Cancel(); }
        void OnDisable() { if (Panel) Panel.SetActive(false); }
    }
}
#endif
