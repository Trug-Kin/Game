using System;
using UnityEngine;

namespace ConRoi.PreviewLocal.MechTest
{
    // Private test format only. No references to production save/schema.
    [Serializable]
    public sealed class MechTestState
    {
        public int tick;
        public float angle;
        public bool latched = true, ropeTaut, hook, bodyContact, fallen;
        public int closedTick = -1;
        public float verticalVelocity;
        public Vector3 tu, operatorPosition;
        public string ToTestJson() { return JsonUtility.ToJson(this, true); }
        public static MechTestState FromTestJson(string json)
        {
            return JsonUtility.FromJson<MechTestState>(json);
        }
    }

    [Serializable]
    public struct MechInput
    {
        public bool pullD, hookM, holdingTu, allowFall;
        public float pushTorque, holdingTorque;
        public Vector3 tuDesired, operatorDesired;
    }
}
