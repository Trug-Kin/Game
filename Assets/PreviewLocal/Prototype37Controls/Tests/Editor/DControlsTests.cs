using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

namespace ConRoi.PreviewLocal.Prototype37Controls.Tests
{
    public sealed class DControlsTests
    {
        static object Call(string method,params object[] args)
        {
            var type=Type.GetType("ConRoi.PreviewLocal.Prototype37Controls.DControlsHarness, Assembly-CSharp-Editor",true);
            try{return type.GetMethod(method).Invoke(null,args);}
            catch(TargetInvocationException e){throw e.InnerException??e;}
        }
        [OneTimeSetUp] public void Begin()=>Call("Begin");
        [TestCase(0)][TestCase(1)][TestCase(2)][TestCase(3)]
        [TestCase(4)][TestCase(5)][TestCase(6)][TestCase(7)]
        public void ManualReachProbeThenHookWedgeCombination(int index)
        {
            string row=(string)Call("ExecuteCase",index);
            Assert.That(row,Does.Contain("\"manualProbePass\":true"),row);
            Assert.That(row,Does.Contain("\"mechanicalPass\":true"),row);
        }
        [OneTimeTearDown] public void End()=>Call("WriteReports");
    }
    [InitializeOnLoad] static class DControlsTestRequests
    {
        const string Root="LocalPreviewEvidence/V37_controls_20261125/";
        static TestRunnerApi api;
        [Serializable] sealed class Request {public string nonce,action;}
        [Serializable] sealed class Counts {public int errors,warnings,logs;}
        [Serializable] sealed class Result
        {
            public string nonce,status,unity,output,mode="EditMode",suiteStatus,message,stackTrace;public int passed,failed,skipped;
            public Counts consoleBefore,consoleAfter;
        }
        static Counts ConsoleCounts()
        {
            var type=Type.GetType("ConRoi.Investigation.InvestigationValidationChecks, Assembly-CSharp-Editor",true);
            return JsonUtility.FromJson<Counts>(type.GetMethod("ConsoleSnapshot").Invoke(null,null).ToString());
        }
        static DControlsTestRequests(){EditorApplication.update+=Poll;}
        static void Poll()
        {
            if(EditorApplication.isPlaying||EditorApplication.isCompiling||EditorApplication.isUpdating||
                !File.Exists(Root+"test-command.json"))return;
            var request=JsonUtility.FromJson<Request>(File.ReadAllText(Root+"test-command.json"));
            if(request==null||request.action!="run"||!Regex.IsMatch(request.nonce??"",@"^[A-Za-z0-9_-]+$"))return;
            if(SessionState.GetString("DControls.LastNonce","")==request.nonce)return;
            if(File.Exists(Root+"test-result.json")&&JsonUtility.FromJson<Result>(
                File.ReadAllText(Root+"test-result.json")).nonce==request.nonce)return;
            SessionState.SetString("DControls.LastNonce",request.nonce);
            var result=new Result {nonce=request.nonce,status="RUNNING_NO_RETRY",unity=Application.unityVersion,
                output=Root+"run_"+request.nonce,consoleBefore=ConsoleCounts()};
            File.WriteAllText(Root+"test-result.json",JsonUtility.ToJson(result,true));
            SessionState.SetString("DControls.Output",result.output);
            api=ScriptableObject.CreateInstance<TestRunnerApi>();api.RegisterCallbacks(new Callback(result));
            api.Execute(new ExecutionSettings(new Filter {testMode=TestMode.EditMode,
                assemblyNames=new[]{"ConRoi.PreviewLocal.Prototype37Controls.Tests"}}));
        }
        sealed class Callback : ICallbacks
        {
            readonly Result result;
            public Callback(Result row){result=row;}
            public void RunStarted(ITestAdaptor test){Debug.Log("DCONTROL37_UTF BEGIN only eight separate controls; no profile IO");}
            public void TestStarted(ITestAdaptor test){}
            public void TestFinished(ITestResultAdaptor r)
            {if(!r.Test.IsSuite)Debug.Log("DCONTROL37_UTF TEST "+r.Test.FullName+" "+r.TestStatus+" "+r.Message);}
            public void RunFinished(ITestResultAdaptor r)
            {
                result.passed=r.PassCount;result.failed=r.FailCount;result.skipped=r.SkipCount;
                result.consoleAfter=ConsoleCounts();
                result.suiteStatus=r.TestStatus.ToString();result.message=r.Message;result.stackTrace=r.StackTrace;
                result.status=r.PassCount==8&&r.FailCount==0&&result.suiteStatus=="Passed"?"PASS":"FAIL";
                File.WriteAllText(Root+"test-result.json",JsonUtility.ToJson(result,true));
                Debug.Log("DCONTROL37_UTF END "+result.status+" passed="+r.PassCount+" failed="+r.FailCount);
            }
        }
    }
}
