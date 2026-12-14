using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

namespace ConRoi.Tests.InvestigationRam.Editor
{
    // Reflection crosses into the existing predefined Editor assembly, avoiding
    // runtime assembly rewrites. No test File/Directory/ProfileStore calls.
    public sealed class InvestigationRamTests
    {
        static object Call(string name,params object[] args)
        {
            var t=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType(
                "ConRoi.Investigation.InvestigationRamDiagnostics")).First(x=>x!=null);
            try{return t.GetMethod(name,BindingFlags.Static|BindingFlags.Public).Invoke(null,args);}
            catch(TargetInvocationException e){throw e.InnerException??e;}
        }
        [Test] public void OriginalTimestampPrecisionFaultReproducesInRam()
        {
            string result=(string)Call("Execute",false);
            Assert.That(result,Does.Contain("\"samePayload\":false"));
            Assert.That(result,Does.Contain("$.mechanism.frames[6].time"));
            Assert.That(result,Does.Contain("$.mechanism.frames[21].time"));
        }
        [Test] public void CorrectedPayloadAndEveryTypedFieldRoundTripExactlyInRam()
        {
            string result=(string)Call("Execute",true);
            Assert.That(result,Does.Contain("\"samePayload\":true"));
            Assert.That(result,Does.Contain("\"typedFieldDiffs\":[]"));
        }
        [Test] public void AllEightMidTrialSnapshotsPreserveFutureTrajectoryInRam()
        {Assert.That((bool)Call("Continuation"),Is.True);}
        [Test] public void NotesAndMidConclusionConfirmationPreserveStateAndGradeInRam()
        {Assert.That((bool)Call("Notes"),Is.True);}
    }
    static class RamRun
    {
        static TestRunnerApi api;
        [MenuItem("CON RỐI/Validation/Investigation/Run RAM tests")]
        static void RunRequested()
        {
            if(Application.isPlaying)return;
            api=ScriptableObject.CreateInstance<TestRunnerApi>();api.RegisterCallbacks(new Callback());
            api.Execute(new ExecutionSettings(new Filter {
                testMode=TestMode.EditMode,assemblyNames=new[]{"ConRoi.Tests.InvestigationRam.Editor"}}));
        }
        sealed class Callback : ICallbacks
        {
            public void RunStarted(ITestAdaptor t){Debug.Log("RAM37_UTF BEGIN only new RAM assembly; no profile IO");}
            public void TestStarted(ITestAdaptor t){}
            public void TestFinished(ITestResultAdaptor r)
            {if(!r.Test.IsSuite)Debug.Log("RAM37_UTF TEST "+r.Test.FullName+" result="+r.TestStatus+" "+r.Message);}
            public void RunFinished(ITestResultAdaptor r)
            {Debug.Log("RAM37_UTF END passed="+r.PassCount+" failed="+r.FailCount+" skipped="+r.SkipCount);}
        }
    }
}
