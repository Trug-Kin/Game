using System;using System.IO;using System.Linq;using Newtonsoft.Json.Linq;using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;using ConRoi.Core;
using ConRoi.Interaction;
namespace ConRoi.PreviewLocal { public static partial class PreviewLocalEditor {
const string F6Dir="LocalPreviewEvidence/feedback-06";
static void Feedback06Audit(){var cfg=UnityEngine.Object.FindAnyObjectByType<ConRoi.Core.GameplayConfiguration>();if(!cfg||cfg.gameObject.scene.path!=ScenePath)throw new Exception("Preview only");Directory.CreateDirectory(F6Dir);var zones=new JArray();foreach(var z in cfg.Zones){zones.Add(new JObject{["path"]=PathOf(z),["position"]=z.position.ToString("F3"),["nodes"]=new JArray(z.GetComponentsInChildren<Transform>(true).Where(t=>t.GetComponent<Renderer>()||t.GetComponent<ConRoi.Interaction.InteractionTarget>()).Select(t=>new JObject{["path"]=PathOf(t),["position"]=t.position.ToString("F3"),["local"]=t.localPosition.ToString("F3"),["scale"]=t.localScale.ToString("F3"),["active"]=t.gameObject.activeInHierarchy,["enabled"]=t.GetComponent<Renderer>()?t.GetComponent<Renderer>().enabled:false,["mesh"]=t.GetComponent<MeshFilter>()?AssetDatabase.GetAssetPath(t.GetComponent<MeshFilter>().sharedMesh):"",["bounds"]=t.GetComponent<Renderer>()?t.GetComponent<Renderer>().bounds.ToString():""}))});}File.WriteAllText(F6Dir+"/audit.json",new JObject{["scene"]=cfg.gameObject.scene.path,["dirty"]=cfg.gameObject.scene.isDirty,["playing"]=EditorApplication.isPlaying,["zones"]=zones}.ToString());Report();}
static void Feedback06PathProbe(){Physics.SyncTransforms();var hits=Physics.RaycastAll(new Vector3(966.3f,13f,306.86f),Vector3.right,15).OrderBy(h=>h.distance);File.WriteAllText(F6Dir+"/homestay-obstruction.json",new JArray(hits.Select(h=>new JObject{["path"]=PathOf(h.collider.transform),["distance"]=h.distance,["point"]=h.point.ToString("F3")})).ToString());}
static void Feedback06Fix(){
if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Edit only; preserve Play first");
var cfg=UnityEngine.Object.FindAnyObjectByType<ConRoi.Core.GameplayConfiguration>();if(!cfg||cfg.gameObject.scene.path!=ScenePath||cfg.gameObject.scene.isDirty)throw new Exception("Saved preview only");
if(GameObject.Find("World/TrinhBay_Feedback06"))throw new Exception("Already authored; preserve existing scene");
Directory.CreateDirectory("Assets/PreviewLocal/Feedback06");AssetDatabase.Refresh();var changes=new JArray();
var marker=GO("TrinhBay_Feedback06",GameObject.Find("World").transform);
var story=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/Gameplay/LakeMarketV34/StoryProps.fbx");var desk=story.transform.Find("CR_Hub/CR_Desk").gameObject;
var map=GameObject.Find("World/Map_r107_reused_LOCAL");var chair=map.GetComponentsInChildren<Transform>(true).First(t=>t.name=="Ghe_Sinh_Vien_V37").gameObject;
wood=ArtMaterial("Areas03_Go_cu",new Color(.25f,.16f,.10f));iron=ArtMaterial("Areas03_Sat_son",new Color(.15f,.18f,.17f));
foreach(var zone in cfg.Zones){string loc=cfg.LocationIds[Array.IndexOf(cfg.Zones,zone)];var root=GO("TrinhBay_Feedback06",zone).transform;
// Compact the preview-only route signs; logical targets/colliders/references stay registered.
if(loc!="office"&&loc!="workshop"){
float boardZ=loc=="garden"?-7.2f:-6.5f;int i=0;foreach(var t in cfg.Targets.Where(t=>t.LocationId==loc&&t.Action==ConRoi.Interaction.InteractionAction.Travel)){var before=FRow(t.transform);int col=i%5,row=i/5;i++;t.transform.localPosition=new Vector3(4.6f+col*.84f,1.05f+row*.52f,boardZ);t.transform.localRotation=Quaternion.identity;
var box=t.GetComponent<BoxCollider>();box.size=new Vector3(.79f,.46f,.12f);box.center=Vector3.zero;
var board=t.transform.Find("Bien_chi_duong");board.localPosition=Vector3.zero;board.localScale=new Vector3(.79f,.46f,.08f);
var label=t.transform.Find("Ten_diem_den");label.localPosition=new Vector3(0,0,-.047f);var txt=label.GetComponent<TextMesh>();txt.characterSize=.065f;txt.fontSize=48;txt.alignment=TextAlignment.Center;
changes.Add(new JObject{["kind"]="compact-preview-travel",["before"]=before,["after"]=FRow(t.transform)});}
Part("Bang_diem_den",root,new Vector3(6.28f,1.31f,boardZ+.07f),new Vector3(4.5f,1.3f,.1f),wood);foreach(float x in new[]{4.6f,8f})Part("Chan_bang",root,new Vector3(x,.65f,boardZ+.1f),new Vector3(.09f,1.3f,.09f),iron);
}
// Source beams were below the plafond. Recombine the same source parts into a private mesh.
var area=zone.Find("KienTruc_Areas03");if(area&&loc!="garden"){
var merged=area.GetComponentsInChildren<MeshFilter>(true).FirstOrDefault(f=>f.name=="Mesh_Areas03_Go_cu");
foreach(var beam in area.GetComponentsInChildren<Transform>(true).Where(t=>t.name=="Xa_go")){var before=FRow(beam);beam.localPosition+=Vector3.up*1.14f;changes.Add(new JObject{["kind"]="roof-beam-height",["before"]=before,["after"]=FRow(beam)});}
if(merged){var parts=area.GetComponentsInChildren<MeshRenderer>(true).Where(r=>r.gameObject.isStatic&&!r.name.StartsWith("Mesh_")&&r.name!="Va_cham_ghe"&&r.name!="Bien_rao"&&r.sharedMaterial==merged.GetComponent<Renderer>().sharedMaterial&&r.GetComponent<MeshFilter>()).ToArray();
var mesh=new Mesh{name=loc+"_wood_feedback06",indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};mesh.CombineMeshes(parts.Select(r=>new CombineInstance{mesh=r.GetComponent<MeshFilter>().sharedMesh,transform=area.worldToLocalMatrix*r.transform.localToWorldMatrix}).ToArray(),true,true);
AssetDatabase.CreateAsset(mesh,"Assets/PreviewLocal/Feedback06/"+mesh.name+".asset");merged.sharedMesh=mesh;foreach(var r in parts)r.enabled=false;}
}
if(loc=="office"){
Reuse(desk,"Ban_ho_so",root,new Vector3(4,.05f,8),2.2f);Reuse(chair,"Ghe_ho_so",root,new Vector3(4,.05f,6.6f),1.0f);
Reuse(desk,"Ban_lam_viec",root,new Vector3(8,.05f,8),2.2f);Reuse(chair,"Ghe_lam_viec",root,new Vector3(8,.05f,6.6f),1.0f);
FeedbackShelf(root,new Vector3(7,.05f,12),4.4f);Bench(root,new Vector3(-6,.05f,10.8f),2.4f);
var phone=story.transform.Find("CR_Hub/CR_Phone");if(phone)Reuse(phone.gameObject,"Dien_thoai_trang_tri",root,new Vector3(4,1.15f,8),.25f);
}else if(loc=="workshop"){
Reuse(desk,"Ban_do_nghe",root,new Vector3(-5,.05f,12),2.4f);Reuse(chair,"Ghe_tho",root,new Vector3(-5,.05f,10.7f),1f);FeedbackShelf(root,new Vector3(8,.05f,12),4);
foreach(string id in new[]{"r03","r12"}){var target=cfg.Targets.Single(t=>t.Key=="evidence."+id);var model=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/InvestigationV36/R104/"+id.ToUpperInvariant()+".fbx");if(model){var paper=target.transform.Find("Tai_lieu_tren_ban");if(paper)paper.gameObject.SetActive(false);var table=target.transform.Find("Ban_vat_chung");float y=ArtBounds(table.gameObject).max.y;var at=target.transform.InverseTransformPoint(new Vector3(target.transform.position.x,y+.015f,target.transform.position.z));Reuse(model,"Roi_mau_"+id+"_TEST_ONLY",target.transform,at,.65f);changes.Add(new JObject{["kind"]="existing-prototype-puppet-visual",["id"]=id,["source"]=AssetDatabase.GetAssetPath(model),["featureReview"]="TEST ONLY not C3"});}}
}else if(loc=="market"){
var stall=GO("Quay_Ha_trang_tri",root).transform;stall.localPosition=new Vector3(-3,.05f,2);
Part("Mat_quay",stall,new Vector3(0,.95f,0),new Vector3(2.7f,.12f,.9f),wood);
foreach(float x in new[]{-1.2f,1.2f})Part("Chan_quay",stall,new Vector3(x,.45f,0),new Vector3(.12f,.9f,.65f),wood);
foreach(float x in new[]{-1.6f,1.6f})foreach(float z in new[]{-.6f,2f})Part("Cot_hien_quay",stall,new Vector3(x,1.4f,z),new Vector3(.09f,2.8f,.09f),iron);
var mat=ArtMaterial("Mai_quay_vai",new Color(.32f,.28f,.20f));for(int side=-1;side<=1;side+=2){var canopy=Part("Mai_quay",stall,new Vector3(side*.85f,2.9f,.7f),new Vector3(1.8f,.08f,3.3f),mat,false);canopy.transform.localRotation=Quaternion.Euler(0,0,-side*9f);}
// Neutral closed parcels are decor only, not evidence or a claim about receipt contents.
foreach(float x in new[]{-.9f,.7f})Part("Goi_hang_trang_tri",stall,new Vector3(x,1.16f,.05f),new Vector3(.4f,.28f,.35f),ArtMaterial("Goi_hang_giay",new Color(.48f,.42f,.31f)),false);
}else if(loc=="theatre"){
FeedbackShelf(root,new Vector3(-5,.05f,11.7f),3);Reuse(chair,"Ghe_doc_so",root,new Vector3(1,.05f,8.5f),1);
}else if(loc=="homestay"){
var positions=new System.Collections.Generic.Dictionary<string,Vector3>{{"coat",new Vector3(8.6f,1.3f,9.4f)},{"shoe",new Vector3(8.6f,1.3f,5.4f)},{"M6",new Vector3(3.6f,1.3f,11f)},{"paper.khai",new Vector3(.5f,1.3f,11f)}};
foreach(var kv in positions){var t=cfg.Targets.Single(t=>t.Key=="evidence."+kv.Key);var before=FRow(t.transform);t.transform.localPosition=kv.Value;changes.Add(new JObject{["kind"]="guest-room-evidence-layout",["before"]=before,["after"]=FRow(t.transform)});}
FeedbackShelf(root,new Vector3(10.8f,.05f,10.5f),1.3f);Reuse(chair,"Ghe_ban_doc",root,new Vector3(2,.05f,9.2f),1);
}else if(loc=="garden"){
// Keep the small entrance courtyard; do not invent an expanded Lan property.
Reuse(chair,"Ghe_hien",root,new Vector3(-5,.05f,10.2f),1);Reuse(desk,"Ban_chau_canh",root,new Vector3(7,.05f,11),1.5f);
}else if(loc=="station"){
// Keep presentation area small and avoid duplicated overlapping summary tables.
var old=zone.Find("BoTri_Preview/Ban_tom_tat_cuoc_hen");if(old)old.gameObject.SetActive(false);
var table=cfg.Targets.Single(t=>t.Key=="table.station");var duplicate=table.transform.Find("Ban_thao_tac");if(duplicate)duplicate.gameObject.SetActive(false);
Bench(root,new Vector3(-7,.05f,9),2.5f);
}
PrefabUtility.SaveAsPrefabAsset(root.gameObject,"Assets/PreviewLocal/Feedback06/Trang_tri_"+loc+".prefab");
}
Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(cfg.gameObject.scene);EditorSceneManager.SaveScene(cfg.gameObject.scene,ScenePath);AssetDatabase.SaveAssets();File.WriteAllText(F6Dir+"/changes.json",changes.ToString());Validate();Report();
}
static void FeedbackShelf(Transform root,Vector3 at,float width){var g=GO("Ke_go",root).transform;g.localPosition=at;foreach(float x in new[]{-width/2,width/2})Part("Hong_ke",g,new Vector3(x,1.1f,0),new Vector3(.08f,2.2f,.42f),wood,false);foreach(float y in new[]{.1f,.8f,1.5f,2.2f})Part("Tang_ke",g,new Vector3(0,y,0),new Vector3(width,.07f,.42f),wood,false);for(int i=0;i<4;i++)Part("Hop_ho_so_trang_tri",g,new Vector3(-width*.32f+i*width*.2f,.97f,0),new Vector3(width*.12f,.28f,.32f),ArtMaterial("Hop_ho_so_nau",new Color(.37f,.32f,.23f)),false);var hit=g.gameObject.AddComponent<BoxCollider>();hit.center=new Vector3(0,1.1f,0);hit.size=new Vector3(width+.1f,2.2f,.48f);}

}}
