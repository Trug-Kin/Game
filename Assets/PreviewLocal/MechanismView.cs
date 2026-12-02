#if UNITY_EDITOR
using UnityEngine;using ConRoi.Core;
using ConRoi.Interaction;using ConRoi.Investigation.V36.R107;
namespace ConRoi.UI {
// Read-only presentation of the existing bounded mechanism. Does not simulate/award progress.
[UnityEngine.Scripting.APIUpdating.MovedFrom(true, "ConRoi.PreviewLocal", "Assembly-CSharp", "PreviewLocalMechanismView")]
public sealed class MechanismView:MonoBehaviour {
 public ConRoi.Core.GameplaySessionHost Host;public bool Clip;public ReturnGateMechanism Gate;public Camera ViewCamera;public RenderTexture Output;public Transform Actor;public AnimationClip ActorMotion;
 Vector3 actorAt;Quaternion actorRotation;void Awake(){if(Actor){actorAt=Actor.localPosition;actorRotation=Actor.localRotation;}}
 void Update(){var r=Host?Host.Runtime:null;if(r==null){ViewCamera.enabled=false;return;}bool visible=r.Modal==(Clip?FullCaseModal.Media:FullCaseModal.Reconstruction);ViewCamera.enabled=visible&&!r.Paused;if(!visible||r.Paused)return;float t=Clip?r.MediaTime:r.TrialTime;Gate.state=Clip?MechanismPresentation.At("event",t):r.TrialState;Gate.Apply();
 if(Actor&&Clip&&ActorMotion)ActorMotion.SampleAnimation(Actor.gameObject,t);
 if(Actor&&!Clip){string id=r.TrialId;var at=actorAt;float fallAt=MechanismPresentation.FallAt(id);bool fall=(id=="hold"||id=="hook"||id=="help")&&t>fallAt;if(id=="release"&&t>2.5f){float u=t<5.5f?(t-2.5f)/3:1-(t-5.5f)/3;at=Vector3.Lerp(actorAt,actorAt+new Vector3(1.65f,0,1.65f),Mathf.Clamp01(u));}if(fall){float elapsed=t-fallAt;at=new Vector3(actorAt.x,Mathf.Max(.2f,actorAt.y-Mathf.Max(0,elapsed-.35f)*2),Mathf.Lerp(actorAt.z,1.05f,Mathf.Clamp01(elapsed/.35f)));}Actor.localPosition=at;Actor.localRotation=actorRotation*Quaternion.Euler(fall?Mathf.Min(85,(t-fallAt)*100):0,0,0);}
 }
 void OnDisable(){if(ViewCamera)ViewCamera.enabled=false;}
}
}
#endif
