using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEditor.SceneManagement;
using ConRoi.PreviewLocal.MechTest;

namespace ConRoi.PreviewLocal.Functional.Tests
{
    [TestFixture]
    public sealed class PreviewFunctionalMechanismTests
    {
        const string ScenePath = "Assets/PreviewLocal/FunctionalMechanism/Scenes/FUNCTIONAL_MECHANISM_TEST_ONLY.unity";
        const string MainPath = "Assets/_Game/Scenes/Investigation.unity";
        PreviewFunctionalMechanism gate;
        string output;
        int traceNumber;
        readonly List<string> results = new List<string>();

        [OneTimeSetUp] public void StartEvidence()
        {
            Assert.That(Application.isPlaying, Is.False);
            string root = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            Assert.That(Path.GetFileName(root), Is.EqualTo("ConRoi_PREVIEW_LOCAL_20261111"));
            output = Path.Combine(root, "LocalPreviewEvidence", "FunctionalMechanism",
                "B2_" + DateTime.UtcNow.ToString("yyyyMMdd_HHmmss") + "_" + Guid.NewGuid().ToString("N").Substring(0,8));
            Directory.CreateDirectory(output);
        }
        [SetUp] public void OpenOwnScene()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            gate = UnityEngine.Object.FindAnyObjectByType<PreviewFunctionalMechanism>();
            Assert.That(gate, Is.Not.Null, "The NEW test scene needs its persistent component");
            Assert.That(gate.Rig, Is.Not.Null, "Assign Rig through Inspector");
            gate.ResetEngine();
        }
        [TearDown] public void PreserveTrace()
        {
            results.Add(TestContext.CurrentContext.Test.Name + " | " + TestContext.CurrentContext.Result.Outcome.Status + " | " + TestContext.CurrentContext.Result.Message);
            if (gate && gate.Trace != null)
                File.WriteAllText(Path.Combine(output, (++traceNumber).ToString("D3") + "_" +
                    TestContext.CurrentContext.Test.MethodName + ".json"), JsonUtility.ToJson(gate.Trace, true));
            EditorSceneManager.OpenScene(MainPath, OpenSceneMode.Single);
        }
        [OneTimeTearDown] public void FinishEvidence()
        {
            if (!string.IsNullOrEmpty(output)) File.WriteAllLines(Path.Combine(output, "test-results.txt"), results);
            if (!string.IsNullOrEmpty(output))
                File.WriteAllText(Path.Combine(output, "scope.txt"),
                    "TEST ONLY. Real EditMode execution of a live scene component using the immutable kernel. " +
                    "No gameplay/presenter/production save. Not physical validation. Counterfactual broken latch, " +
                    "broken return and wedge not supported by this immutable kernel: NOT_TESTED. " +
                    "All outside-model hypotheses remain UNRESOLVED/INCONCLUSIVE.");
        }
        MechInput Idle() { return new MechInput { tuDesired = gate.Model.State.tu,
            operatorDesired = gate.Model.State.operatorPosition }; }
        int Horizon { get { return Mathf.CeilToInt(gate.Model.Config.runDurationSeconds /
            gate.Model.Config.stepSeconds); } }
        void OpenLeaf()
        {
            var p = gate.Model.Config;
            for (int i = 0; i < Horizon && gate.Model.State.angle < p.releaseAngle - .001f; i++)
            {
                var input = Idle(); input.pullD = true;
                input.pushTorque = Mathf.Min(p.openingPushTorque, p.returnTorque +
                    (p.releaseAngle - gate.Model.State.angle) / (p.mobility * p.stepSeconds));
                gate.Step(input);
            }
            Assert.That(gate.Model.State.angle, Is.EqualTo(p.releaseAngle).Within(.001f));
            Assert.That(gate.Model.State.latched, Is.False);
        }
        void ReturnToLatch()
        {
            for (int i = 0; i < Horizon && !gate.Model.State.latched; i++) gate.Step(Idle());
            Assert.That(gate.Model.State.latched, Is.True,
                "Not settled in observation horizon; not a forensic time threshold");
        }
        [Test] public void B2_01_NormalGeometryAndLiveBindings()
        {
            gate.Rig.ValidateBindings();
            Assert.That(gate.Model.Config.HorizontalDistance, Is.EqualTo(6).Within(.001f));
            Assert.That(gate.Model.Config.PathDistance, Is.EqualTo(15).Within(.001f));
            Assert.That(gate.Model.State.latched && !gate.Model.State.hook && !gate.Model.State.ropeTaut);
            var input = Idle(); input.pullD = true; input.pushTorque = gate.Model.Config.openingPushTorque;
            gate.Step(input);
            Assert.That(gate.Model.State.angle, Is.GreaterThan(0));
            Assert.That(Quaternion.Angle(gate.Rig.l.localRotation,
                Quaternion.Euler(0, gate.Model.State.angle, 0)), Is.LessThan(.001f));
        }
        [Test] public void B2_02_OrdinaryLeanCannotPassLatchedLeaf()
        {
            for (int i = 0; i < 100; i++)
            { var input = Idle(); input.pushTorque = gate.Model.Config.ordinaryLeanTorque; gate.Step(input); }
            Assert.That(gate.Model.State.angle, Is.Zero); Assert.That(gate.Model.State.latched);
        }
        [Test] public void B2_03_TautDWithoutPushReturnsButDoesNotLatch()
        {
            OpenLeaf();
            for (int i = 0; i < Horizon; i++)
            { var input = Idle(); input.pullD = true; gate.Step(input); }
            Assert.That(gate.Model.State.angle, Is.Zero);
            Assert.That(gate.Model.State.latched, Is.False);
            ReturnToLatch(); Assert.That(gate.Trace.delta, Is.GreaterThan(0));
        }
        [Test] public void B2_04_ReleaseReturnRelatchThreeIdenticalRuns()
        {
            string reference = null;
            for (int run = 0; run < 3; run++)
            {
                gate.ResetEngine(); OpenLeaf(); ReturnToLatch();
                var t = gate.Trace;
                Assert.That(t.t1, Is.GreaterThan(t.t0)); Assert.That(t.t2, Is.GreaterThanOrEqualTo(t.t1));
                Assert.That(t.t3, Is.GreaterThanOrEqualTo(t.t2));
                string serialized = JsonUtility.ToJson(t);
                if (reference == null) reference = serialized; else Assert.That(serialized, Is.EqualTo(reference));
                File.WriteAllText(Path.Combine(output, "repeat_" + run + ".json"), serialized);
            }
        }
        [Test] public void B2_05_MHoldsDNotTheLeaf()
        {
            OpenLeaf();
            for (int i = 0; i < Horizon; i++)
            { var input = Idle(); input.hookM = true; gate.Step(input); }
            Assert.That(gate.Model.State.angle, Is.Zero);
            Assert.That(gate.Model.State.ropeTaut && !gate.Model.State.latched);
            ReturnToLatch();
        }
        [Test] public void B2_06_TuActiveHoldBlocksClosingWithoutPenetration()
        {
            OpenLeaf(); var p = gate.Model.Config;
            var target = gate.Model.ContactPoint(gate.Model.State.angle);
            for (int i = 0; i < Horizon && Vector3.Distance(gate.Model.State.tu, target) > p.contactSkin; i++)
            {
                var input = Idle(); input.pullD = true; input.pushTorque = p.returnTorque;
                input.tuDesired = Vector3.MoveTowards(gate.Model.State.tu, target, p.moveSpeeds.Min() * p.stepSeconds);
                gate.Step(input);
            }
            float angle = gate.Model.State.angle;
            for (int i = 0; i < 30; i++)
            {
                var input = Idle(); input.holdingTu = true; input.holdingTorque = p.openingPushTorque;
                gate.Step(input);
                Assert.That(gate.Model.State.angle, Is.EqualTo(angle));
                Assert.That(gate.Model.Clearance(gate.Model.State.tu, angle), Is.GreaterThanOrEqualTo(p.actorRadius));
            }
            ReturnToLatch();
        }
        [Test] public void B2_07_PrivateMidReturnJsonRestoresTrajectory()
        {
            OpenLeaf(); for (int i = 0; i < 8; i++) gate.Step(Idle());
            string json = gate.PrivateStateJson(); var p = gate.Model.Config.Copy();
            var expected = new List<string>();
            for (int i = 0; i < 100; i++) { gate.Step(Idle()); expected.Add(gate.PrivateStateJson()); }
            gate.RestorePrivateState(json, p);
            for (int i = 0; i < 100; i++) { gate.Step(Idle()); Assert.That(gate.PrivateStateJson(), Is.EqualTo(expected[i])); }
        }
        [TestCase(1)] [TestCase(2)] [TestCase(3)]
        public void B2_08_PublishedSensitivityOnly_NoStoryThreshold(int id)
        {
            var p = gate.Model.Config.Copy();
            p.returnTorque = id == 3 ? 10 : 4; p.mobility = id == 1 ? 5 : 2;
            float speed = id == 2 ? .9f : 1.8f, reaction = id == 1 ? .25f : 0;
            gate.ResetEngine(p); OpenLeaf();
            Vector3 target = gate.Model.ContactPoint(gate.Model.State.angle);
            for (int i = 0; i < Horizon && Vector3.Distance(gate.Model.State.tu, target) > p.contactSkin; i++)
            {
                var input = Idle(); input.pullD = true; input.pushTorque = p.returnTorque;
                input.tuDesired = Vector3.MoveTowards(gate.Model.State.tu, target, speed * p.stepSeconds);
                gate.Step(input);
            }
            double release = gate.Model.Time; int phase = 0, waypoint = 0;
            for (int i = 0; i < Horizon; i++)
            {
                var s = gate.Model.State; var input = Idle();
                if (gate.Model.Time - release < reaction) input.holdingTu = true;
                else
                {
                    var at = phase == 0 ? p.repositionVia : phase == 1 ? p.p : p.fallTarget;
                    input.tuDesired = Vector3.MoveTowards(s.tu, at, speed * p.stepSeconds);
                    input.allowFall = phase == 2;
                }
                if (waypoint < p.operatorPath.Length)
                    input.operatorDesired = Vector3.MoveTowards(s.operatorPosition, p.operatorPath[waypoint],
                        speed * p.stepSeconds);
                gate.Step(input);
                if (waypoint < p.operatorPath.Length &&
                    Vector3.Distance(gate.Model.State.operatorPosition, p.operatorPath[waypoint]) < p.contactSkin) waypoint++;
                if (gate.Model.Time - release >= reaction && phase == 0 &&
                    Vector3.Distance(gate.Model.State.tu, p.repositionVia) < p.contactSkin) phase = 1;
                else if (phase == 1 && Vector3.Distance(gate.Model.State.tu, p.p) < p.contactSkin) phase = 2;
            }
            File.WriteAllText(Path.Combine(output, "AN0" + id + ".json"), JsonUtility.ToJson(gate.Trace, true));
            Assert.That(gate.Trace.frames.Count, Is.GreaterThan(1));
        }
    }
}
