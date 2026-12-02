#if UNITY_EDITOR
using UnityEngine;
namespace ConRoi.Interaction
{
    // Authored interaction source. Validation status remains controlled by the investigation catalog.
    public enum InteractionAction { Evidence, Actor, Travel, Page, Appointment }
    [UnityEngine.Scripting.APIUpdating.MovedFrom(true, "ConRoi.Gameplay.TestOnly", "Assembly-CSharp", "FullCasePlayTarget")]
    public sealed class InteractionTarget : MonoBehaviour
    {
        public string Key,StableId,LocationId,Label;
        public TextMesh Sign;public InteractionAction Action;
        public ConRoi.Investigation.V36.R107.FullCaseModal Page;
    }
}
#endif
