using System;
using UnityEngine;

namespace ConRoi.PreviewLocal.MechTest
{
    // TEST ONLY: overdamped angular mobility, kinematic body contact.
    // No inertial/friction/biomechanical calibration. No production/presenter dependency.
    public sealed class MechTestModel
    {
        public MechParameters Config { get; private set; }
        public MechTestState State { get; private set; }
        public double Time { get { return (double)State.tick * Config.stepSeconds; } }
        public MechTestModel(MechParameters config, MechTestState restored = null)
        {
            Config = config.Copy();
            if (Config.stepSeconds <= 0 || Config.returnTorque <= 0 || Config.mobility <= 0 ||
                Config.actorRadius <= 0 || Config.contactAngularStep <= 0)
                throw new ArgumentException("Invalid TEST ONLY configuration");
            State = restored ?? new MechTestState { tu = Config.p, operatorPosition = Config.dk };
        }
        public Vector3 Tip(float angle)
        {
            float r = angle * Mathf.Deg2Rad;
            return Config.Hinge + new Vector3(Mathf.Cos(r), 0, -Mathf.Sin(r)) * Config.leafWidth;
        }
        public Vector3 ContactPoint(float angle)
        {
            float r = angle * Mathf.Deg2Rad;
            return (Config.Hinge + Tip(angle)) / 2 +
                new Vector3(Mathf.Sin(r), 0, Mathf.Cos(r)) *
                (Config.actorRadius + Config.contactSkin);
        }
        Vector3 Closest(Vector3 body, float angle)
        {
            Vector3 a = Config.Hinge, edge = Tip(angle) - a;
            body.y = a.y;
            return a + edge * Mathf.Clamp01(Vector3.Dot(body - a, edge) / edge.sqrMagnitude);
        }
        bool VerticalOverlap(Vector3 body)
        {
            return body.y < Config.galleryHeight + Config.leafHeight &&
                   body.y + Config.actorHeight > Config.galleryHeight;
        }
        public float Clearance(Vector3 body, float angle)
        {
            if (!VerticalOverlap(body)) return float.PositiveInfinity;
            var closest = Closest(body, angle); body.y = closest.y;
            return Vector3.Distance(body, closest);
        }
        Vector3 ResolveBody(Vector3 body, float angle)
        {
            if (Clearance(body, angle) >= Config.actorRadius + Config.contactSkin) return body;
            float r = angle * Mathf.Deg2Rad;
            // Gallery-side normal: contact never teleports a body through the leaf.
            Vector3 normal = new Vector3(Mathf.Sin(r), 0, Mathf.Cos(r));
            var nearest = Closest(body, angle); nearest.y = body.y;
            return nearest + normal * (Config.actorRadius + Config.contactSkin);
        }

        public void Step(MechInput input)
        {
            var s = State; var c = Config;
            s.tick++;
            s.hook = input.hookM;
            s.ropeTaut = input.pullD || s.hook;
            if (s.ropeTaut) s.latched = false;
            s.operatorPosition = ResolveBody(input.operatorDesired, s.angle);
            if (!s.fallen) s.tu = ResolveBody(input.tuDesired, s.angle);
            s.bodyContact =
                Clearance(s.tu, s.angle) <= c.actorRadius + 2 * c.contactSkin;

            float previous = s.angle;
            if (!s.latched)
            {
                float resistance = s.bodyContact && input.holdingTu ? Mathf.Min(c.returnTorque,
                    Mathf.Max(0, input.holdingTorque)) : 0;
                float net = input.pushTorque - c.returnTorque + resistance;
                float target = Mathf.Clamp(s.angle + net * c.mobility * c.stepSeconds,
                    0, c.maximumAngle);
                int steps = Mathf.Max(1, Mathf.CeilToInt(Mathf.Abs(target - previous) /
                    c.contactAngularStep));
                for (int i = 1; i <= steps; i++)
                {
                    float next = Mathf.Lerp(previous, target, (float)i / steps);
                    if (next < s.angle && Clearance(s.tu, next) < c.actorRadius + c.contactSkin &&
                        input.holdingTu && input.holdingTorque >= c.returnTorque)
                    {
                        s.bodyContact = true; break;
                    }
                    s.angle = next;
                    s.tu = ResolveBody(s.tu, s.angle);
                    s.operatorPosition = ResolveBody(s.operatorPosition, s.angle);
                }
                if (s.angle <= c.latchToleranceDegrees)
                {
                    // Snap only if the final small sweep does not intersect a holding body.
                    if (Clearance(s.tu, 0) >= c.actorRadius + c.contactSkin ||
                        input.holdingTorque < c.returnTorque)
                    {
                        s.angle = 0;
                        s.tu = ResolveBody(s.tu, 0);
                        s.operatorPosition = ResolveBody(s.operatorPosition, 0);
                    }
                }
            }
            if (s.angle == 0)
            {
                if (s.closedTick < 0) s.closedTick = s.tick;
                if (!s.ropeTaut && (s.tick - s.closedTick) * c.stepSeconds >= c.latchDelaySeconds)
                    s.latched = true;
            }
            else s.closedTick = -1;

            // Crossing must occur geometrically before deterministic vertical descent starts.
            if (input.allowFall && !s.fallen && s.tu.z < -c.actorRadius &&
                Clearance(s.tu, s.angle) >= c.actorRadius)
                s.fallen = true;
            if (s.fallen)
            {
                s.verticalVelocity -= c.gravity * c.stepSeconds;
                s.tu.y = Mathf.Max(0, s.tu.y + s.verticalVelocity * c.stepSeconds);
                if (s.tu.y == 0) s.verticalVelocity = 0;
            }
            s.bodyContact = Clearance(s.tu, s.angle) <= c.actorRadius + 2 * c.contactSkin;
        }
    }
}
