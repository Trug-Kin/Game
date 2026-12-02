using System;
using UnityEngine;

namespace ConRoi.PreviewLocal.MechTest
{
    [AddComponentMenu("Con Roi/TEST ONLY/Mech Test Rig")]
    public sealed class MechTestRig : MonoBehaviour
    {
        public MechTestConfig config;
        public Transform g, l, c, d, m, dk, p, tu, operatorActor;
        [NonSerialized] public MechTestModel model;

        public void ValidateBindings()
        {
            string[] ids = { "MECH_G", "MECH_L", "MECH_C", "MECH_D", "MECH_M",
                "MECH_DK", "MECH_P", "Tu_TEST_ONLY", "Operator_TEST_ONLY" };
            Transform[] nodes = { g, l, c, d, m, dk, p, tu, operatorActor };
            if (!config) throw new InvalidOperationException("Missing TEST ONLY config");
            for (int i = 0; i < nodes.Length; i++)
                if (!nodes[i] || !nodes[i].name.StartsWith(ids[i], StringComparison.Ordinal))
                    throw new InvalidOperationException("Missing or wrong binding: " + ids[i]);
        }
        public void ResetModel(MechParameters parameters = null, MechTestState restored = null)
        {
            ValidateBindings();
            model = new MechTestModel(parameters ?? config.parameters, restored);
            Apply();
        }
        public void Step(MechInput input)
        {
            if (model == null) ResetModel();
            model.Step(input); Apply();
        }
        public void Apply()
        {
            var a = model.Config; var s = model.State;
            // Only transforms of this separate test rig, never main-scene objects/colliders.
            g.localPosition = new Vector3(0, a.galleryHeight, a.walkwayWidth / 2);
            g.localScale = new Vector3(a.leafWidth, a.contactSkin, a.walkwayWidth);
            l.localPosition = a.Hinge;
            l.localRotation = Quaternion.Euler(0, s.angle, 0);
            c.localPosition = new Vector3(a.leafWidth / 2, a.galleryHeight + a.leafHeight / 2, 0);
            c.localRotation = Quaternion.Euler(0, 0, s.latched ? 0 : a.maximumAngle);
            d.localPosition = a.dk; m.localPosition = a.dk;
            dk.localPosition = a.dk; p.localPosition = a.p;
            tu.localPosition = s.tu; operatorActor.localPosition = s.operatorPosition;
        }
        void OnDrawGizmos()
        {
            if (!config) return;
            var a = model != null ? model.Config : config.parameters;
            float angle = model != null ? model.State.angle : 0;
            Vector3 hinge = a.Hinge, tip = hinge + Quaternion.Euler(0, angle, 0) *
                Vector3.right * a.leafWidth;
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(new Vector3(0, a.galleryHeight, a.walkwayWidth / 2),
                new Vector3(a.leafWidth, a.contactSkin, a.walkwayWidth));
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(hinge, tip); Gizmos.DrawLine(hinge + Vector3.up * a.leafHeight,
                tip + Vector3.up * a.leafHeight);
            Gizmos.DrawLine(hinge, hinge + Vector3.up * a.leafHeight);
            Gizmos.DrawLine(tip, tip + Vector3.up * a.leafHeight);
            Gizmos.color = Color.green;
            Vector3 last = a.dk;
            foreach (var next in a.operatorPath) { Gizmos.DrawLine(last, next); last = next; }
            if (tu) Gizmos.DrawWireSphere(tu.localPosition + Vector3.up * a.actorHeight / 2, a.actorRadius);
            if (operatorActor) Gizmos.DrawWireSphere(operatorActor.localPosition +
                Vector3.up * a.actorHeight / 2, a.actorRadius);
        }
    }
}
