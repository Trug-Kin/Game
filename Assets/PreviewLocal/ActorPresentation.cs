#if UNITY_EDITOR
using UnityEngine;
using ConRoi.Core;
using ConRoi.Interaction;
using ConRoi.Investigation.V36.R107;
namespace ConRoi.Dialogue {
// Visual consumer only. Never emits gameplay rewards, statements, gates or save changes.
[UnityEngine.Scripting.APIUpdating.MovedFrom(true, "ConRoi.PreviewLocal", "Assembly-CSharp", "PreviewLocalActorPresentation")]
public sealed class ActorPresentation:MonoBehaviour {
 public ConRoi.Core.GameplaySessionHost Host;public Animator Animator;public Transform Head,HandSocket;public GameObject HandProp;public string LocationId,ActorId;public bool EndingCast;
 object context;int heard,records;Quaternion headRest;bool ready,receipt;float offerRemaining;
 void Awake(){if(Head)headRest=Head.localRotation;}
 void OnEnable(){ready=false;}
 void Update(){var r=Host?Host.Runtime:null;if(r==null||!Animator)return;
 bool visible=r.Location==LocationId;foreach(var renderer in GetComponentsInChildren<Renderer>(true))renderer.enabled=visible;
 if(!visible)return;
 int h=r.GetHeardStatements().Length,n=r.GetRecords().Length;
 if(!ready||context!=r.DataContext){context=r.DataContext;heard=h;records=n;receipt=r.HasEvidence("receipt.channel");Animator.Rebind();Animator.Update(0);offerRemaining=0;ready=true;}
 bool talk=!EndingCast&&r.Modal==FullCaseModal.Conversation&&Host.LastWorldKey=="actor."+LocationId;
 bool ticking=!r.Paused&&(Host.Visible==null||Host.Visible());Animator.speed=ticking?1:0;Animator.SetBool("Talking",talk);
 bool nowReceipt=r.HasEvidence("receipt.channel");if(ticking&&nowReceipt&&!receipt&&ActorId=="npc.ha"){Animator.SetTrigger("Offer");offerRemaining=1.5f;}
 if(ticking)offerRemaining=Mathf.Max(0,offerRemaining-Time.unscaledDeltaTime);
 receipt=nowReceipt;heard=h;records=n;if(HandProp)HandProp.SetActive(offerRemaining>0);
 }
 void LateUpdate(){if(!ready||!Head||!Host||Host.Runtime==null||Host.Runtime.Paused)return;var d=Host.Eye.transform.position-Head.position;if(d.magnitude>5)return;var local=transform.InverseTransformDirection(d);float yaw=Mathf.Clamp(Mathf.Atan2(local.x,local.z)*Mathf.Rad2Deg,-25,25);Head.localRotation*=Quaternion.Euler(0,yaw*.35f,0);}
}
}
#endif
