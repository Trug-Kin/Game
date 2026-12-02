
using System;using System.IO;using System.Linq;using Newtonsoft.Json.Linq;using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;using ConRoi.Core;
using ConRoi.Interaction;
namespace ConRoi.PreviewLocal {public static partial class PreviewLocalEditor {
const string F9="LocalPreviewEvidence/feedback-09";
static void Feedback09Audit(){var cfg=UnityEngine.Object.FindAnyObjectByType<ConRoi.Core.GameplayConfiguration>();if(!cfg)throw new Exception("Preview scene required");var rr=UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include,FindObjectsSortMode.None);var rows=new JArray();foreach(var r in rr){if(r.GetComponent<TextMesh>())continue;var b=r.bounds;if(!r.gameObject.activeInHierarchy||!r.enabled)continue;if(true){var mf=r.GetComponent<MeshFilter>();rows.Add(new JObject{["path"]=PathOf(r.transform),["position"]=r.transform.position.ToString("F4"),["scale"]=r.transform.lossyScale.ToString("F4"),["min"]=b.min.ToString("F4"),["max"]=b.max.ToString("F4"),["mesh"]=mf?AssetDatabase.GetAssetPath(mf.sharedMesh):"skin",["meshMin"]=mf&&mf.sharedMesh?mf.sharedMesh.bounds.min.ToString():"",["meshMax"]=mf&&mf.sharedMesh?mf.sharedMesh.bounds.max.ToString():"",["collider"]=r.GetComponent<Collider>()?r.GetComponent<Collider>().GetType().Name:"none"});}}File.WriteAllText(F9+"/geometry-audit.json",rows.ToString());Report();}
}}
