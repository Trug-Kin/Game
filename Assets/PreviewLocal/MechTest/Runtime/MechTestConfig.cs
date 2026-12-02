using System;
using UnityEngine;

namespace ConRoi.PreviewLocal.MechTest
{
    [Serializable]
    public sealed class MechParameters
    {
        public float stepSeconds = .02f;
        public float galleryHeight = 3f, walkwayWidth = 1.2f;
        public float leafWidth = 1.5f, leafHeight = 1.1f;
        public Vector3 p = new Vector3(0, 3, .5f);
        public Vector3 dk = new Vector3(6, 0, .5f);
        public Vector3[] operatorPath = {
            new Vector3(6, 3, 4.5f), new Vector3(0, 3, 4.5f),
            new Vector3(0, 3, .5f)
        };
        public Vector3 repositionVia = new Vector3(0, 3, 1);
        public Vector3 fallTarget = new Vector3(0, 3, -1);
        public float returnTorque = 8, mobility = 2;
        public float ordinaryLeanTorque = 2, openingPushTorque = 24;
        public float releaseAngle = 60, maximumAngle = 90;
        public float latchToleranceDegrees = .2f, latchDelaySeconds = .04f;
        public float actorRadius = .18f, actorHeight = 1.7f;
        public float contactAngularStep = .2f, contactSkin = .0001f;
        public float gravity = 9.81f, runDurationSeconds = 30;
        public float[] returnTorques = { 4, 8, 12 };
        public float[] mobilities = { 2, 5 };
        public float[] moveSpeeds = { .6f, 1.2f, 1.8f };
        public float[] reactionSeconds = { 0, .5f };
        public float[] holdingTorques = { 0, 8, 16 };
        public int repeats = 3;
        public MechParameters Copy()
        {
            return JsonUtility.FromJson<MechParameters>(JsonUtility.ToJson(this));
        }
        public Vector3 Hinge { get { return new Vector3(-leafWidth / 2, galleryHeight, 0); } }
        public float HorizontalDistance { get {
            return Vector2.Distance(new Vector2(p.x, p.z), new Vector2(dk.x, dk.z));
        } }
        public float PathDistance { get {
            float distance = 0; Vector3 last = dk;
            foreach (var next in operatorPath) { distance += Vector3.Distance(last, next); last = next; }
            return distance;
        } }
    }

    [CreateAssetMenu(fileName = "MECH_TEST_ONLY",
        menuName = "Con Roi/TEST ONLY Mechanism Configuration")]
    public sealed class MechTestConfig : ScriptableObject
    {
        [TextArea] public string warning =
            "TEST ONLY. Deterministic constrained model; not real-world physics or forensic proof.";
        public MechParameters parameters = new MechParameters();
    }
}
