using UnityEngine;
namespace ConRoi.Interaction
{
    // Authored interaction source. Validation status remains controlled by the investigation catalog.
    public enum InteractionAction { Evidence, Actor, Travel, Page, Appointment }
    [UnityEngine.Scripting.APIUpdating.MovedFrom(true, "ConRoi.Gameplay.TestOnly", "Assembly-CSharp", "FullCasePlayTarget")]
    public sealed class InteractionTarget : MonoBehaviour
    {
        public string Key,StableId,LocationId,Label;
        [Header("Optional authored spatial references")]
        [Tooltip("Inspection pose authored in the prefab/scene. No object is found, created or moved when omitted.")]
        public Transform InspectionAnchor;
        [Tooltip("Interaction marker for presentation. Raycast still uses the actual collider and existing layer mask.")]
        public Transform InteractionPoint;
        public Vector3 InteractionPosition => InteractionPoint ? InteractionPoint.position : transform.position;
        public bool TryGetInspectionPose(out Pose pose)
        {
            if (!InspectionAnchor) { pose = default(Pose); return false; }
            pose = new Pose(InspectionAnchor.position, InspectionAnchor.rotation);
            return true;
        }
        public TextMesh Sign;public InteractionAction Action;
        public ConRoi.Investigation.V36.R107.FullCaseModal Page;
    }
}
