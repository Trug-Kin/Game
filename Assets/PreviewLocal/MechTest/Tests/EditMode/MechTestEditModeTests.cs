using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ConRoi.PreviewLocal.MechTest.Tests
{
    [TestFixture]
    public sealed class MechTestEditModeTests
    {
        const string TestScene = "Assets/PreviewLocal/MechTest/Scenes/MECH_TEST_ONLY.unity";
        const string MainScene = "Assets/_Game/Scenes/Investigation.unity";
        MechTestRig rig;
        string output;
        readonly List<Run> runs = new List<Run>();

        [Serializable] public sealed class Sample
        {
            public double time;
            public float angle, clearance, pushTorque, holdingTorque;
            public bool cLatched, dTaut, mUsed, bodyContact, fallen;
            public Vector3 tu, operatorPosition, desiredTu;
        }
        [Serializable] public sealed class Run
        {
            public string id;
            public MechParameters parameters;
            public float speed, reaction, hold;
            public double t0 = -1, t1 = -1, t2 = -1, t3 = -1, delta = -1;
            public double tuAtP = -1, tuCrossed = -1, operatorAtP = -1;
            public float angleAtP = -1;
            public string outsideModel = "INCONCLUSIVE - no expert criterion/review; not physical validation";
            public List<Sample> samples = new List<Sample>();
        }
        [Serializable] public sealed class Summary
        {
            public string warning = "TEST ONLY. Deterministic model tests, not real-world physical proof. Missing event=-1. Timeout is observation horizon, not acceptance threshold.";
            public string source = "separate scene rig; no production save or presenter";
            public float horizontalDistance, distance3D, pathDistance;
            public List<Run> runs;
        }

        [OneTimeSetUp]
        public void Begin()
        {
            Assert.That(Application.isPlaying, Is.False);
            string project = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            Assert.That(Path.GetFileName(project), Is.EqualTo("ConRoi_PREVIEW_LOCAL_20261111"));
            output = Path.Combine(project, "LocalPreviewEvidence", "MechTest",
                "run_" + DateTime.Now.ToString("yyyyMMdd_HHmmss"));
            Directory.CreateDirectory(output);
            Debug.Log("MECH TEST ONLY BEGIN " + output);
        }

        [SetUp]
        public void OpenRig()
        {
            var scene = EditorSceneManager.OpenScene(TestScene, OpenSceneMode.Single);
            rig = scene.GetRootGameObjects().Select(x => x.GetComponent<MechTestRig>())
                .Single(x => x != null);
            rig.ValidateBindings();
            rig.ResetModel();
        }

        [OneTimeTearDown]
        public void End()
        {
            if (rig && rig.config)
            {
                var p = rig.config.parameters;
                var summary = new Summary { horizontalDistance = p.HorizontalDistance,
                    distance3D = Vector3.Distance(p.dk, p.p), pathDistance = p.PathDistance,
                    runs = runs };
                File.WriteAllText(Path.Combine(output, "summary.json"), JsonUtility.ToJson(summary, true));
            }
            Debug.Log("MECH TEST ONLY END runs=" + runs.Count + " evidence=" + output);
            // Never save a test simulation's mutated transforms.
            EditorSceneManager.OpenScene(MainScene, OpenSceneMode.Single);
        }

        MechInput Idle()
        {
            return new MechInput { tuDesired = rig.model.State.tu,
                operatorDesired = rig.model.State.operatorPosition };
        }
        void Tick(MechInput input, Run run = null)
        {
            rig.Step(input);
            var s = rig.model.State; var p = rig.model.Config;
            float clearance = rig.model.Clearance(s.tu, s.angle);
            Assert.That(clearance, Is.GreaterThanOrEqualTo(p.actorRadius - p.contactSkin),
                "Body penetrated leaf in separate rig at t=" + rig.model.Time);
            Assert.That(rig.l.localRotation.eulerAngles.y, Is.EqualTo(s.angle).Within(.001f));
            Assert.That(rig.tu.localPosition, Is.EqualTo(s.tu));
            Assert.That(rig.model.Clearance(s.operatorPosition, s.angle),
                Is.GreaterThanOrEqualTo(p.actorRadius - p.contactSkin), "Operator penetrated leaf");
            Assert.That(rig.operatorActor.localPosition, Is.EqualTo(s.operatorPosition));
            if (run == null) return;
            run.samples.Add(new Sample { time = rig.model.Time, angle = s.angle,
                clearance = float.IsInfinity(clearance) ? -1 : clearance,
                cLatched = s.latched, dTaut = s.ropeTaut, mUsed = s.hook,
                bodyContact = s.bodyContact, fallen = s.fallen, tu = s.tu,
                operatorPosition = s.operatorPosition, desiredTu = input.tuDesired,
                pushTorque = input.pushTorque, holdingTorque = input.holdingTorque });
        }
        void Open(Run run)
        {
            var p = rig.model.Config;
            int bound = Mathf.CeilToInt(p.runDurationSeconds / p.stepSeconds);
            for (int i = 0; i < bound && rig.model.State.angle < p.releaseAngle - p.contactSkin; i++)
            {
                var input = Idle(); input.pullD = true;
                input.pushTorque = Mathf.Min(p.openingPushTorque, p.returnTorque +
                    (p.releaseAngle - rig.model.State.angle) / (p.mobility * p.stepSeconds));
                Tick(input, run);
            }
            Assert.That(rig.model.State.angle, Is.EqualTo(p.releaseAngle).Within(.001f));
            Assert.That(rig.model.State.latched, Is.False);
        }
        void ApproachLeaf(Run run, float speed)
        {
            var p = rig.model.Config;
            var target = rig.model.ContactPoint(rig.model.State.angle);
            for (int i = 0; i < Mathf.CeilToInt(p.runDurationSeconds / p.stepSeconds) &&
                 Vector3.Distance(rig.model.State.tu, target) > p.contactSkin; i++)
            {
                var input = Idle(); input.pullD = true;
                input.pushTorque = p.returnTorque; // Explicit active fixture force during setup.
                input.tuDesired = Vector3.MoveTowards(rig.model.State.tu, target, speed * p.stepSeconds);
                Tick(input, run);
            }
            Assert.That(Vector3.Distance(rig.model.State.tu, target), Is.LessThanOrEqualTo(p.contactSkin));
        }
        Run NewRun(string id, MechParameters p)
        {
            rig.ResetModel(p);
            var run = new Run { id = id, parameters = p.Copy() };
            runs.Add(run); return run;
        }
        void Observe(Run r, float previous)
        {
            var s = rig.model.State;
            if (r.t1 < 0 && s.angle < previous) r.t1 = rig.model.Time;
            if (r.t2 < 0 && s.angle == 0) r.t2 = rig.model.Time;
            if (r.t3 < 0 && s.latched) { r.t3 = rig.model.Time; r.delta = r.t3 - r.t0; }
        }
        void Write(Run r)
        {
            File.WriteAllText(Path.Combine(output, r.id + ".json"), JsonUtility.ToJson(r, true));
            Debug.Log("MECH " + r.id + " t0=" + r.t0.ToString("F4") +
                " t1=" + r.t1.ToString("F4") + " t2=" + r.t2.ToString("F4") +
                " t3=" + r.t3.ToString("F4") + " delta=" + r.delta.ToString("F4") +
                " TuCrossed=" + r.tuCrossed.ToString("F4") + " outsideModel=INCONCLUSIVE");
        }

        [Test]
        public void ConfigurationAndNormalField()
        {
            var p = rig.config.parameters;
            Assert.That(p.HorizontalDistance, Is.EqualTo(6).Within(.001f));
            Assert.That(Vector3.Distance(p.dk, p.p), Is.EqualTo(Mathf.Sqrt(45)).Within(.001f));
            Assert.That(p.PathDistance, Is.EqualTo(15).Within(.001f));
            Assert.That(rig.model.State.hook, Is.False);
            Assert.That(rig.model.State.latched, Is.True);
            Assert.That(rig.model.State.ropeTaut, Is.False);
            Debug.Log("MECH normal field: no wedge/fault model, M unused, healthy C/return; geometry TEST ONLY");
        }

        [Test]
        public void OrdinaryLeanDoesNotOpenLatchedLeaf()
        {
            var p = rig.model.Config;
            var r = NewRun("ordinary_lean", p);
            for (int i = 0; i < Mathf.CeilToInt(p.runDurationSeconds / p.stepSeconds); i++)
            {
                var input = Idle(); input.pushTorque = p.ordinaryLeanTorque;
                input.tuDesired = rig.model.ContactPoint(0);
                Tick(input, r);
            }
            Assert.That(rig.model.State.angle, Is.Zero);
            Assert.That(rig.model.State.latched, Is.True);
            Write(r);
        }

        [Test]
        public void TautDWithoutPushReturnsButDoesNotLatch()
        {
            var p = rig.model.Config;
            var r = NewRun("taut_no_push", p); Open(r);
            for (int i = 0; i < Mathf.CeilToInt(p.runDurationSeconds / p.stepSeconds); i++)
            {
                var input = Idle(); input.pullD = true; Tick(input, r);
            }
            Assert.That(rig.model.State.angle, Is.Zero);
            Assert.That(rig.model.State.latched, Is.False);
            for (int i = 0; i < Mathf.CeilToInt(p.latchDelaySeconds / p.stepSeconds) + 2; i++)
                Tick(Idle(), r);
            Assert.That(rig.model.State.latched, Is.True);
            Write(r);
        }

        [Test]
        public void ReleaseReturnRelatchRepeatedForEveryMechanicalConfig()
        {
            var source = rig.config.parameters;
            foreach (float torque in source.returnTorques)
            foreach (float mobility in source.mobilities)
            {
                string reference = null;
                for (int repeat = 0; repeat < source.repeats; repeat++)
                {
                    var p = source.Copy(); p.returnTorque = torque; p.mobility = mobility;
                    var r = NewRun("return_T" + torque + "_V" + mobility + "_repeat" + repeat, p);
                    Open(r); r.t0 = rig.model.Time;
                    int n = Mathf.CeilToInt(p.runDurationSeconds / p.stepSeconds);
                    for (int i = 0; i < n; i++)
                    {
                        float previous = rig.model.State.angle;
                        Tick(Idle(), r); Observe(r, previous);
                        if (r.t3 >= 0) break;
                    }
                    Assert.That(r.t1, Is.GreaterThan(r.t0));
                    Assert.That(r.t2, Is.GreaterThanOrEqualTo(r.t1));
                    Assert.That(r.t3, Is.GreaterThanOrEqualTo(r.t2));
                    Assert.That(rig.model.State.angle, Is.Zero);
                    Assert.That(rig.model.State.latched, Is.True);
                    string trace = JsonUtility.ToJson(r.samples.ToArrayWrapper());
                    if (reference == null) reference = trace;
                    else Assert.That(trace, Is.EqualTo(reference), "Repeated state trajectory differs");
                    Write(r);
                }
            }
        }

        [Test]
        public void HookMHoldsDOnlyNotTheLeaf()
        {
            var p = rig.model.Config; var r = NewRun("hook_M", p); Open(r);
            for (int i = 0; i < Mathf.CeilToInt(p.runDurationSeconds / p.stepSeconds); i++)
            {
                var input = Idle(); input.hookM = true; Tick(input, r);
            }
            Assert.That(rig.model.State.angle, Is.Zero);
            Assert.That(rig.model.State.ropeTaut, Is.True);
            Assert.That(rig.model.State.latched, Is.False);
            for (int i = 0; i < Mathf.CeilToInt(p.latchDelaySeconds / p.stepSeconds) + 2; i++)
                Tick(Idle(), r);
            Assert.That(rig.model.State.latched, Is.True);
            Write(r);
        }

        [Test]
        public void TuHoldingAfterReleaseDoesNotGetPenetrated()
        {
            var p = rig.model.Config;
            var r = NewRun("Tu_holding_after_release", p); Open(r);
            ApproachLeaf(r, p.moveSpeeds.Min());
            r.t0 = rig.model.Time;
            float held = rig.model.State.angle;
            for (int i = 0; i < Mathf.CeilToInt(p.reactionSeconds.Max() / p.stepSeconds); i++)
            {
                var input = Idle(); input.holdingTu = true;
                input.holdingTorque = p.openingPushTorque;
                input.tuDesired = rig.model.ContactPoint(rig.model.State.angle);
                float previous = rig.model.State.angle;
                Tick(input, r); Observe(r, previous);
                Assert.That(rig.model.State.angle, Is.EqualTo(held));
            }
            for (int i = 0; i < Mathf.CeilToInt(p.runDurationSeconds / p.stepSeconds); i++)
            {
                var input = Idle();
                input.tuDesired = Vector3.MoveTowards(rig.model.State.tu, p.p,
                    p.moveSpeeds.Min() * p.stepSeconds);
                float previous = rig.model.State.angle;
                Tick(input, r); Observe(r, previous);
                if (r.t3 >= 0) break;
            }
            Assert.That(r.t3, Is.GreaterThan(r.t0));
            Write(r);
        }

        [Test]
        public void PrivateJsonMidReturnRestoresExactStateTrajectory()
        {
            var p = rig.model.Config; var r = NewRun("private_json_roundtrip", p); Open(r);
            for (int i = 0; i < Mathf.CeilToInt(p.reactionSeconds.Max() / p.stepSeconds); i++)
                Tick(Idle(), r);
            string json = rig.model.State.ToTestJson();
            File.WriteAllText(Path.Combine(output, "midreturn_TEST_ONLY.json"), json);
            var expected = new List<string>();
            int count = Mathf.CeilToInt(p.runDurationSeconds / p.stepSeconds);
            for (int i = 0; i < count; i++) { Tick(Idle()); expected.Add(rig.model.State.ToTestJson()); }
            rig.ResetModel(p, MechTestState.FromTestJson(File.ReadAllText(
                Path.Combine(output, "midreturn_TEST_ONLY.json"))));
            for (int i = 0; i < count; i++)
            {
                Tick(Idle());
                Assert.That(rig.model.State.ToTestJson(), Is.EqualTo(expected[i]), "Restore diverged at step " + i);
            }
            Write(r);
        }

        [Test]
        public void OpenReleaseRepositionFallPublishedSweep108()
        {
            var source = rig.config.parameters;
            int count = 0;
            foreach (float torque in source.returnTorques)
            foreach (float mobility in source.mobilities)
            foreach (float speed in source.moveSpeeds)
            foreach (float reaction in source.reactionSeconds)
            foreach (float hold in source.holdingTorques)
            {
                var p = source.Copy(); p.returnTorque = torque; p.mobility = mobility;
                var r = NewRun("alternative_" + count.ToString("D3"), p);
                r.speed = speed; r.reaction = reaction; r.hold = hold;
                Open(r); ApproachLeaf(r, speed); r.t0 = rig.model.Time;
                // Setup trajectory recorded; no teleport/state injection at release.
                int phase = 0, waypoint = 0;
                for (int i = 0; i < Mathf.CeilToInt(p.runDurationSeconds / p.stepSeconds); i++)
                {
                    var s = rig.model.State;
                    var input = Idle();
                    double elapsed = rig.model.Time - r.t0;
                    if (elapsed < reaction)
                    {
                        input.holdingTu = true; input.holdingTorque = hold;
                        input.tuDesired = rig.model.ContactPoint(s.angle);
                    }
                    else
                    {
                        Vector3 target = phase == 0 ? p.repositionVia : phase == 1 ? p.p : p.fallTarget;
                        input.tuDesired = Vector3.MoveTowards(s.tu, target, speed * p.stepSeconds);
                        input.allowFall = phase == 2;
                    }
                    if (waypoint < p.operatorPath.Length)
                        input.operatorDesired = Vector3.MoveTowards(s.operatorPosition,
                            p.operatorPath[waypoint], speed * p.stepSeconds);
                    float previous = s.angle;
                    Tick(input, r); Observe(r, previous);
                    if (waypoint < p.operatorPath.Length &&
                        Vector3.Distance(s.operatorPosition, p.operatorPath[waypoint]) < p.contactSkin)
                    {
                        waypoint++;
                        if (waypoint == p.operatorPath.Length) r.operatorAtP = rig.model.Time;
                    }
                    if (elapsed >= reaction && phase == 0 &&
                        Vector3.Distance(s.tu, p.repositionVia) < p.contactSkin) phase = 1;
                    else if (phase == 1 && Vector3.Distance(s.tu, p.p) < p.contactSkin)
                    { phase = 2; r.tuAtP = rig.model.Time; r.angleAtP = s.angle; }
                    if (r.tuCrossed < 0 && s.fallen) r.tuCrossed = rig.model.Time;
                }
                Write(r); count++;
            }
            Assert.That(count, Is.EqualTo(108));
            Debug.Log("MECH sweep 108 complete; real-world alternative hypothesis INCONCLUSIVE");
        }
    }

    [Serializable] public sealed class SampleArray
    {
        public MechTestEditModeTests.Sample[] items;
    }
    public static class SampleExtensions
    {
        public static SampleArray ToArrayWrapper(this List<MechTestEditModeTests.Sample> source)
        {
            return new SampleArray { items = source.ToArray() };
        }
    }
}
