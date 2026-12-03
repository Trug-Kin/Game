#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using ConRoi.Investigation;
using ConRoi.PreviewLocal.FunctionalIntegration;
namespace ConRoi.UI
{
    // Logic for Inspector-authored controls. Editor-bound composition remains pending.
    public sealed class ConclusionPanelUI : MonoBehaviour
    {
        public ConRoi.Investigation.InvestigationSessionBinding Context;
        public GameObject Panel;
        public Text Selection, Status;
        public Button DraftButton, PreviousObservationButton, NextObservationButton, GroundButton;
        public Button InsufficientButton, KhaiButton, OtherButton;
        public Button ConfirmButton, FinalizeButton, CloseButton;
        bool configurationErrorReported;
        public bool IsConfigured => Context && Context.Configuration && Context.Configuration.EventSystem && Context.ClaimsView==this &&
            Panel && Panel!=gameObject && Selection && Status && DraftButton && PreviousObservationButton && NextObservationButton && GroundButton &&
            InsufficientButton && KhaiButton && OtherButton && ConfirmButton && FinalizeButton && CloseButton;
        public bool IsPresenting(InvestigationPresentationAdapter adapter) => isActiveAndEnabled && IsConfigured && Context.Adapter==adapter && adapter.ClaimsOpen;
        InvestigationPresentationAdapter OpenAdapter => IsConfigured && Context.Adapter!=null && IsPresenting(Context.Adapter)?Context.Adapter:null;
        void LateUpdate()
        {
            if(!IsConfigured)
            {
                if(Panel&&Panel.activeSelf)Panel.SetActive(false);
                if(!configurationErrorReported)Debug.LogError("Conclusion panel is not configured. Assign context, panel, text and buttons in the Inspector before Play Mode.",this);
                configurationErrorReported=true;return;
            }
            configurationErrorReported=false;var a=Context.Adapter;bool visible=a!=null&&IsPresenting(a);bool opened=visible&&!Panel.activeSelf;
            if(Panel.activeSelf!=visible)Panel.SetActive(visible);
            if(!visible)return;
            if(opened)Context.Configuration.EventSystem.SetSelectedGameObject(DraftButton.gameObject);
            Selection.text=a.DraftSelectionText();Status.text=a.DraftStatusText();
            GroundButton.interactable=a.CanToggleDraftGround;
            InsufficientButton.interactable=KhaiButton.interactable=OtherButton.interactable=ConfirmButton.interactable=a.CanEditClaims;
            FinalizeButton.interactable=a.CanFinalizeDraft;
        }
        public void NextDraft()=>OpenAdapter?.MoveDraft();
        public void PreviousObservation()=>OpenAdapter?.MoveDraftObservation(-1);
        public void NextObservation()=>OpenAdapter?.MoveDraftObservation(1);
        public void ToggleGround()=>OpenAdapter?.ToggleDraftGround();
        public void ChooseInsufficient()=>OpenAdapter?.SetDraftClaim("");
        public void ChooseKhai()=>OpenAdapter?.SetDraftClaim("khai");
        public void ChooseOther()=>OpenAdapter?.SetDraftClaim("other");
        public void Confirm()=>OpenAdapter?.ConfirmDraft();
        public void FinalizeRecord()=>OpenAdapter?.FinalizeDraft();
        public void Close(){var a=OpenAdapter;if(a!=null)a.Runtime.Cancel();}
        void OnDisable(){if(Panel)Panel.SetActive(false);}
    }
}
#endif
