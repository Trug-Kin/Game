using System;
using System.Collections.Generic;
using UnityEngine;
using ConRoi.PreviewLocal.MechTest;

namespace ConRoi.PreviewLocal.Functional
{
    // TEST ONLY. Live input -> immutable kernel -> scene rig. Never samples a presenter.
    // This is a constrained software model, not real-world physical validation.
    public sealed class PreviewFunctionalMechanism : MonoBehaviour
    {
        public MechTestRig Rig;
        // IMGUI local window number only; never a mechanism/state identity.
        const int ControlsWindowId = 331207;
        public bool ShowControls = true;
        public bool RunFixedSteps;
        [NonSerialized] public MechInput Input;
        [NonSerialized] public RunTrace Trace;
        [NonSerialized] bool priorPull;
        Rect window = new Rect(12, 12, 440, 450);

        [Serializable] public sealed class Frame
        {
            public double time;
            public float angle, clearance;
            public bool cLatched, dTaut, mUsed, fallen, contact;
            public Vector3 tu, operatorPosition;
        }
        [Serializable] public sealed class RunTrace
        {
            public string warning = "TEST ONLY; live deterministic component, not forensic/real-world proof";
            public string source = "immutable MechTestModel via scene MechTestRig; no playback";
            public string[] objectIds = { "MECH_G", "MECH_L", "MECH_C", "MECH_D", "MECH_M", "MECH_DK", "MECH_P" };
            public MechParameters parameters;
            public double t0 = -1, t1 = -1, t2 = -1, t3 = -1, delta = -1;
            public List<Frame> frames = new List<Frame>();
        }

        public MechTestModel Model { get { return Rig ? Rig.model : null; } }
        public void ResetEngine(MechParameters parameters = null, MechTestState state = null)
        {
            if (!Rig) throw new InvalidOperationException("Assign the separate scene rig in Inspector");
            Rig.ValidateBindings();
            var p = parameters ?? Rig.config.parameters;
            if (state != null && (state.tick < 0 || state.angle < 0 || state.angle > p.maximumAngle ||
                (state.latched && (state.angle != 0 || state.ropeTaut || state.hook))))
                throw new ArgumentException("Inconsistent private TEST ONLY state");
            Rig.ResetModel(p, state);
            Input = new MechInput { tuDesired = Model.State.tu,
                operatorDesired = Model.State.operatorPosition };
            priorPull = false;
            Trace = new RunTrace { parameters = Model.Config.Copy() };
            Record();
        }
        public void Step(MechInput input)
        {
            if (Model == null) ResetEngine();
            bool released = priorPull && !input.pullD;
            if (released && Trace.t0 < 0) Trace.t0 = Model.Time;
            float before = Model.State.angle;
            Rig.Step(input);
            Input = input;
            priorPull = input.pullD;
            if (Trace.t0 >= 0)
            {
                if (Trace.t1 < 0 && Model.State.angle < before) Trace.t1 = Model.Time;
                if (Trace.t2 < 0 && Model.State.angle == 0) Trace.t2 = Model.Time;
                if (Trace.t3 < 0 && Model.State.latched)
                { Trace.t3 = Model.Time; Trace.delta = Trace.t3 - Trace.t0; }
            }
            Record();
        }
        void Record()
        {
            var s = Model.State;
            Trace.frames.Add(new Frame { time = Model.Time, angle = s.angle,
                clearance = Model.Clearance(s.tu, s.angle), cLatched = s.latched,
                dTaut = s.ropeTaut, mUsed = s.hook, fallen = s.fallen,
                contact = s.bodyContact, tu = s.tu, operatorPosition = s.operatorPosition });
        }
        public string PrivateStateJson() { return Model.State.ToTestJson(); }
        public void RestorePrivateState(string json, MechParameters parameters)
        { ResetEngine(parameters, MechTestState.FromTestJson(json)); }
        void Start() { if (Rig) ResetEngine(); }
        void FixedUpdate()
        {
            // FixedUpdate schedules ticks; simulation time is tick * configured step, never wall time.
            if (RunFixedSteps && Rig) Step(Input);
        }
        void OnGUI()
        {
            if (!Application.isPlaying || !ShowControls) return;
            window = GUILayout.Window(ControlsWindowId, window, DrawControls,
                "TEST ONLY - live mechanism, rubric NOT REVIEWED");
        }
        void DrawControls(int id)
        {
            if (!Rig) { GUILayout.Label("Assign Rig in Inspector. No automatic binding."); return; }
            if (Model == null) ResetEngine();
            GUILayout.Label("Separate test scene. No profile Save/Load.");
            RunFixedSteps = GUILayout.Toggle(RunFixedSteps, "Run fixed simulation steps");
            Input.pullD = GUILayout.Toggle(Input.pullD, "Pull D");
            Input.hookM = GUILayout.Toggle(Input.hookM, "Use M (holds D, not L)");
            bool push = GUILayout.Toggle(Input.pushTorque > 0, "Push L from gallery side");
            Input.pushTorque = push ? Model.Config.openingPushTorque : 0;
            Input.holdingTu = GUILayout.Toggle(Input.holdingTu, "Tu actively holds L");
            Input.holdingTorque = Input.holdingTu ? Model.Config.openingPushTorque : 0;
            if (GUILayout.Button("One fixed step")) Step(Input);
            if (GUILayout.Button("Reset TEST ONLY model")) { RunFixedSteps = false; ResetEngine(); }
            GUILayout.Label("tick=" + Model.State.tick + " L=" + Model.State.angle.ToString("F3") +
                " C=" + Model.State.latched + " D=" + Model.State.ropeTaut);
            GUILayout.Label("t0=" + Trace.t0 + " t1=" + Trace.t1 + " t2=" + Trace.t2 +
                " t3=" + Trace.t3 + " delta=" + Trace.delta);
            GUILayout.Label("Outside-model interpretation: INCONCLUSIVE");
            GUI.DragWindow();
        }
    }
}
