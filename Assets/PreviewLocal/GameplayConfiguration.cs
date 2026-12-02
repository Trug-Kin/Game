#if UNITY_EDITOR
using System;using UnityEngine;using UnityEngine.UI;using ConRoi.Core;
using ConRoi.Interaction;using ConRoi.Investigation.V36.R107;
namespace ConRoi.Core {
[UnityEngine.Scripting.APIUpdating.MovedFrom(true, "ConRoi.PreviewLocal", "Assembly-CSharp", "PreviewLocalConfiguration")]
public sealed class GameplayConfiguration:MonoBehaviour {
 [Header("Investigation configuration — validation pending")]
 public ConRoi.Investigation.InvestigationData Data;public string ProfileKey="owner-preview-01";
 public ConRoi.Core.GameplaySessionHost Host;public Transform[] Zones,Spawns;public string[] LocationIds;
 public ConRoi.Interaction.InteractionTarget[] Targets;public string[] ModelIds;public GameObject[] Models;
 public Canvas Canvas;public GameObject ModalRoot;public Text Header,Goal,Prompt,Footer,EndingText;
 public ConRoi.UI.MechanismView TrialView,ClipView;public Transform EndingStage;public Camera PlayerCamera; public UnityEngine.EventSystems.EventSystem EventSystem;
 [NonSerialized] public Action<string> Command;
 public void Notebook()=>Command?.Invoke("Inspect");public void Cipher()=>Command?.Invoke("Cipher");public void Compare()=>Command?.Invoke("Comparison");public void Media()=>Command?.Invoke("Media");public void Reconstruction()=>Command?.Invoke("Reconstruction");public void Conclusions()=>Command?.Invoke("Conclusions");
 public void Back()=>Command?.Invoke("back");public void Pause()=>Command?.Invoke("pause");public void Save()=>Command?.Invoke("save");public void Load()=>Command?.Invoke("load");public void DebugPanel()=>Command?.Invoke("debug");
}
}
#endif
