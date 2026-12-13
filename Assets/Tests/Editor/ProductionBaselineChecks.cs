using System;
using System.Collections;
using System.IO;
using System.Reflection;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;
using ConRoi.Investigation;
namespace ConRoi.Development.Testing
{
    // Diagnostic adapter only. Never constructs or configures gameplay objects.
    public static class ProductionBaselineChecks
    {
        static TestRunnerApi api;
        static string output;
        [MenuItem(ConRoi.Gameplay.EditorChecks.InvestigationEditorMenus.Baseline)]
        static void Run()
        {
            if (Application.isPlaying || EditorApplication.isCompiling) return;
            // Identify the published project by its stable entry GUID, not a developer drive.
            if (AssetDatabase.GUIDToAssetPath("9f6a9df69d947fc41b9511f7e89be802") !=
                "Assets/_Game/Scenes/Investigation.unity")
                throw new InvalidOperationException("CON ROI development baseline scene is missing");
            output="LocalPreviewEvidence/ProductionBaseline/"+Guid.NewGuid().ToString("N");
            Directory.CreateDirectory(output);
            var type=typeof(InvestigationValidationChecks);
            var checks=(IList)type.GetField("checks",BindingFlags.Static|BindingFlags.NonPublic).GetValue(null);
            foreach (string phase in new[]{"T9","B4"})
            {
                checks.Clear();
                try
                {
                    type.GetMethod(phase,BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,
                        phase=="T9"?new object[]{output}:null);
                    File.WriteAllText(output+"/"+phase+".json",new JObject {
                        ["status"]="PASS",["scope"]="Existing unmodified engine API assertions; not native UI",
                        ["unity"]=Application.unityVersion,["utc"]=DateTime.UtcNow.ToString("O"),
                        ["checks"]=JArray.FromObject(checks)}.ToString());
                }
                catch(Exception ex)
                {
                    File.WriteAllText(output+"/"+phase+"-FAIL.txt",ex.ToString());
                    Debug.LogError("Production baseline FAIL; no retry: "+ex);return;
                }
            }
            api=ScriptableObject.CreateInstance<TestRunnerApi>();
            api.RegisterCallbacks(new Callback());
            api.Execute(new ExecutionSettings(new Filter { testMode=TestMode.EditMode,
                assemblyNames=new[]{"ConRoi.Tests.InvestigationRam.Editor"}}));
        }
        sealed class Callback:ICallbacks
        {
            public void RunStarted(ITestAdaptor t){}
            public void TestStarted(ITestAdaptor t){}
            public void TestFinished(ITestResultAdaptor r){}
            public void RunFinished(ITestResultAdaptor r)
            {
                TestRunnerApi.SaveResultToFile(r,Path.GetFullPath(output+"/ram.xml"));
                File.WriteAllText(output+"/ram-summary.json",new JObject {
                    ["utc"]=DateTime.UtcNow.ToString("O"),["passed"]=r.PassCount,
                    ["failed"]=r.FailCount,["skipped"]=r.SkipCount,
                    ["status"]=r.PassCount==4&&r.FailCount==0&&r.SkipCount==0?"PASS":"FAIL"}.ToString());
                Debug.Log("Production baseline RAM complete: "+output);
            }
        }
    }
}
