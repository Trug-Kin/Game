#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using ConRoi.Investigation;
using ConRoi.PreviewLocal.FunctionalIntegration;

namespace ConRoi.UI
{
    // Controls only the panel, text and buttons authored in the Unity Editor.
    // The current composition is Editor-bound; this does not certify Player support.
    public sealed class HypothesisBoardUI : MonoBehaviour
    {
        [Header("Assign all design references in the Inspector")]
        public ConRoi.Investigation.InvestigationSessionBinding Context;
        public GameObject Panel;
        public Text Selection;
        public Text Notes;
        public Button PreviousHypothesisButton, NextHypothesisButton;
        public Button PreviousObservationButton, NextObservationButton;
        public Button ContradictionButton, CompatibleButton, UndifferentiatedButton;
        public Button PreviousNotesButton, NextNotesButton, CloseButton;
        const int NotesPerPage = 2;
        int notesPage;
        bool configurationErrorReported;

        public bool IsConfigured => Context && Context.Configuration && Context.Configuration.EventSystem &&
            Context.NotesView == this && Panel && Panel != gameObject && Selection && Notes &&
            PreviousHypothesisButton && NextHypothesisButton &&
            PreviousObservationButton && NextObservationButton &&
            ContradictionButton && CompatibleButton && UndifferentiatedButton &&
            PreviousNotesButton && NextNotesButton && CloseButton;

        public bool IsPresenting(InvestigationPresentationAdapter adapter) =>
            isActiveAndEnabled && IsConfigured && Context.Adapter == adapter && adapter.NotesOpen;

        void LateUpdate()
        {
            if (!IsConfigured)
            {
                if (Panel && Panel.activeSelf) Panel.SetActive(false);
                if (!configurationErrorReported)
                {
                    Debug.LogError("Hypothesis board UI is not configured. Assign its panel, text, buttons and investigation context in the Inspector before Play Mode.", this);
                    configurationErrorReported = true;
                }
                return;
            }
            configurationErrorReported = false;
            var adapter = Context.Adapter;
            bool visible = adapter != null && IsPresenting(adapter);
            bool becameVisible = visible && !Panel.activeSelf;
            if (Panel.activeSelf != visible) Panel.SetActive(visible);
            if (!visible) return;
            if (becameVisible)
                Context.Configuration.EventSystem.SetSelectedGameObject(PreviousHypothesisButton.gameObject);
            Selection.text = adapter.NotesSelectionText();
            int pageCount = Mathf.Max(1, (adapter.Session.dossier.notes.Count + NotesPerPage - 1) / NotesPerPage);
            notesPage = Mathf.Clamp(notesPage, 0, pageCount - 1);
            Notes.text = adapter.NotesPageText(notesPage, NotesPerPage);
            bool canMark = adapter.CanMarkNote;
            ContradictionButton.interactable = canMark;
            CompatibleButton.interactable = canMark;
            UndifferentiatedButton.interactable = canMark;
            PreviousNotesButton.interactable = notesPage > 0;
            NextNotesButton.interactable = notesPage + 1 < pageCount;
        }

        InvestigationPresentationAdapter OpenAdapter =>
            IsConfigured && Context.Adapter != null && IsPresenting(Context.Adapter) ? Context.Adapter : null;

        // Every fixed action below is a persistent UnityEvent set in the Inspector.
        public void PreviousHypothesis() => OpenAdapter?.MoveNoteHypothesis(-1);
        public void NextHypothesis() => OpenAdapter?.MoveNoteHypothesis(1);
        public void PreviousObservation() => OpenAdapter?.MoveNoteObservation(-1);
        public void NextObservation() => OpenAdapter?.MoveNoteObservation(1);
        public void MarkContradiction() => OpenAdapter?.MarkNote("mâu thuẫn");
        public void MarkCompatible() => OpenAdapter?.MarkNote("phù hợp");
        public void MarkUndifferentiated() => OpenAdapter?.MarkNote("chưa phân biệt");
        public void PreviousNotesPage() { if (OpenAdapter != null) notesPage = Mathf.Max(0, notesPage - 1); }
        public void NextNotesPage() { if (OpenAdapter != null) notesPage++; }
        public void Close() { var adapter = OpenAdapter; if (adapter != null) adapter.Runtime.Cancel(); }
        void OnDisable() { if (Panel) Panel.SetActive(false); }
    }
}
#endif
