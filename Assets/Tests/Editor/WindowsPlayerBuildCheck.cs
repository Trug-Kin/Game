using System;
using System.IO;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace ConRoi.Development.Testing
{
    // Build diagnostic only: does not construct scenes, change settings or open profile IO.
    public static class WindowsPlayerBuildCheck
    {
        [MenuItem(ConRoi.Gameplay.EditorChecks.InvestigationEditorMenus.WindowsBuild)]
        static void Run()
        {
            if(Path.GetFullPath(Application.dataPath)!=@"D:\ConRoi_Game\Assets" || Application.isPlaying || EditorApplication.isCompiling)
                throw new InvalidOperationException("Require production project in idle Edit Mode");
            const string scene="Assets/_Game/Scenes/Investigation.unity";
            if(SceneManager.GetActiveScene().path!=scene || SceneManager.GetActiveScene().isDirty)
                throw new InvalidOperationException("Require saved Investigation scene");
            string nonce=Guid.NewGuid().ToString("N");
            string evidence="LocalPreviewEvidence/WindowsBuild/"+nonce;
            Directory.CreateDirectory(evidence);
            var result=new JObject {["utc"]=DateTime.UtcNow.ToString("O"),["unity"]=Application.unityVersion,
                ["scene"]=scene,["activeTarget"]=EditorUserBuildSettings.activeBuildTarget.ToString(),
                ["settingsChangedByDiagnostic"]=false,["playerExecuted"]=false};
            if(EditorUserBuildSettings.activeBuildTarget!=BuildTarget.StandaloneWindows64)
            {
                result["status"]="BLOCKED";result["reason"]="Active target is not Windows64; no target/settings switch authorized";
                File.WriteAllText(evidence+"/result.json",result.ToString());return;
            }
            string output=Path.GetFullPath("Builds/Verification/"+nonce+"/ConRoi.exe");
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            try
            {
                var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {scenes=new[]{scene},
                    target=BuildTarget.StandaloneWindows64,locationPathName=output,options=BuildOptions.None});
                result["status"]=report.summary.result==BuildResult.Succeeded?"PASS":"FAIL";
                result["buildResult"]=report.summary.result.ToString();result["errors"]=report.summary.totalErrors;
                result["warnings"]=report.summary.totalWarnings;result["bytes"]=report.summary.totalSize;
                result["output"]=output;result["duration"]=report.summary.totalTime.ToString();
                var messages=new JArray();foreach(var step in report.steps)foreach(var message in step.messages)
                    if(message.type==LogType.Error || message.type==LogType.Exception)messages.Add(message.content);
                result["errorMessages"]=messages;
            }
            catch(Exception ex){result["status"]="FAIL";result["exception"]=ex.ToString();}
            File.WriteAllText(evidence+"/result.json",result.ToString());
            Debug.Log("Windows build verification finished: "+evidence);
        }
    }
}
