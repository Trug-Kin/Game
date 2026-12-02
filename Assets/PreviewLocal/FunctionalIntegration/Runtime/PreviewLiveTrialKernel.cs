using System;
using System.Collections.Generic;
using UnityEngine;
using ConRoi.PreviewLocal.MechTest;
using ConRoi.Investigation.V36.R107;

namespace ConRoi.PreviewLocal.FunctionalIntegration
{
    // TEST ONLY: prescribed inputs to the immutable B2 kernel, never sampled presentation.
    [Serializable] public sealed class LiveTrialFrame
    {
        public double time;
        public float angle;
        public bool latched, rope, hook, contact, fallen, wedge;
        public Vector3 tu, operatorPosition;
    }
    [Serializable] public sealed class LiveTrialSnapshot
    {
        public string id;
        public MechParameters parameters;
        public MechTestState state;
        public int phase, waypoint;
        public bool opened, cleared, priorPull;
        public float accumulator, previousAngle;
        public double t0=-1, t1=-1, t2=-1, t3=-1, delta=-1;
        public List<LiveTrialFrame> frames=new List<LiveTrialFrame>();
    }
    public sealed class PreviewLiveTrialKernel
    {
        public LiveTrialSnapshot Snapshot { get; private set; }
        public MechTestModel Model { get; private set; }
        public bool Done => Model.Time >= Model.Config.runDurationSeconds;
        public bool CanClear => Snapshot.opened && !Snapshot.cleared &&
            (Snapshot.id=="hold" || Snapshot.id=="help" || Snapshot.id=="hook" || Snapshot.id=="wedge");
        public bool Wedge => Snapshot.id=="wedge" && Snapshot.opened && !Snapshot.cleared;
        public PreviewLiveTrialKernel(string id, MechParameters parameters)
        {
            if(Array.IndexOf(new[]{"release","help","hold","hook","wedge","after"},id)<0)
                throw new ArgumentException("Unknown TEST ONLY trial ID");
            var state=new MechTestState { tu=parameters.p, operatorPosition=parameters.dk };
            if(id=="after") { state.tu=new Vector3(parameters.p.x,0,parameters.fallTarget.z); state.fallen=true; }
            Model=new MechTestModel(parameters,state);
            Snapshot=new LiveTrialSnapshot { id=id, parameters=Model.Config.Copy(), state=Model.State,
                opened=id=="after", phase=id=="after"?2:0 };
            Record();
        }
        public PreviewLiveTrialKernel(LiveTrialSnapshot snapshot)
        {
            if(snapshot==null || snapshot.state==null || snapshot.parameters==null ||
                snapshot.frames==null || snapshot.accumulator<0 || snapshot.state.tick<0 ||
                snapshot.state.angle<0 || snapshot.state.angle>snapshot.parameters.maximumAngle)
                throw new ArgumentException("Invalid functional trial snapshot");
            Snapshot=JsonUtility.FromJson<LiveTrialSnapshot>(JsonUtility.ToJson(snapshot));
            Model=new MechTestModel(Snapshot.parameters,Snapshot.state);
        }
        public void Clear() { if(!CanClear)throw new InvalidOperationException("No active hold"); Snapshot.cleared=true; }
        public void Advance(float dt)
        {
            if(float.IsNaN(dt)||float.IsInfinity(dt)||dt<=0)return;
            Snapshot.accumulator+=dt;
            while(Snapshot.accumulator+1e-7f>=Model.Config.stepSeconds && !Done)
            { Snapshot.accumulator-=Model.Config.stepSeconds; if(Snapshot.accumulator<0)Snapshot.accumulator=0; Step(); }
        }
        void Step()
        {
            var p=Model.Config;var s=Model.State;var v=Snapshot;
            var input=new MechInput { tuDesired=s.tu,operatorDesired=s.operatorPosition };
            float speed=p.moveSpeeds[Mathf.Min(1,p.moveSpeeds.Length-1)];
            if(!v.opened)
            {
                input.pullD=true;
                if(s.angle<p.releaseAngle-.001f)
                    input.pushTorque=Mathf.Min(p.openingPushTorque,p.returnTorque+
                        (p.releaseAngle-s.angle)/(p.mobility*p.stepSeconds));
                else
                {
                    input.pushTorque=p.returnTorque;
                    Vector3 at=Model.ContactPoint(s.angle);
                    input.tuDesired=Vector3.MoveTowards(s.tu,at,speed*p.stepSeconds);
                    if(Vector3.Distance(s.tu,at)<=p.contactSkin*2) v.opened=true;
                }
            }
            else
            {
                bool hold=!v.cleared&&(v.id=="help"||v.id=="hold");
                input.pullD=v.id=="hold"&&!v.cleared;
                input.hookM=v.id=="hook"&&!v.cleared;
                input.holdingTu=hold;input.holdingTorque=hold?p.openingPushTorque:0;
                // A named static wedge supplies only the closing reaction at its contact angle.
                // No hidden passive-open state and no pretending the wedge is Tu.
                if(Wedge)input.pushTorque=p.returnTorque;
                if(!hold && v.id!="after")
                {
                    var target=v.phase==0?p.repositionVia:v.phase==1?p.p:p.fallTarget;
                    input.tuDesired=Vector3.MoveTowards(s.tu,target,speed*p.stepSeconds);
                    input.allowFall=v.phase==2;
                    if(Vector3.Distance(s.tu,target)<=p.contactSkin*2 && v.phase<2)v.phase++;
                }
                if(v.waypoint<p.operatorPath.Length)
                {
                    var target=p.operatorPath[v.waypoint];
                    input.operatorDesired=Vector3.MoveTowards(s.operatorPosition,target,speed*p.stepSeconds);
                    if(Vector3.Distance(s.operatorPosition,target)<=p.contactSkin*2)v.waypoint++;
                }
            }
            if(v.priorPull&&!input.pullD && v.t0<0)v.t0=Model.Time;
            v.previousAngle=s.angle;
            Model.Step(input);v.priorPull=input.pullD;v.state=Model.State;
            if(v.t0>=0)
            {
                if(v.t1<0&&s.angle<v.previousAngle)v.t1=Model.Time;
                if(v.t2<0&&s.angle==0)v.t2=Model.Time;
                if(v.t3<0&&s.latched){v.t3=Model.Time;v.delta=v.t3-v.t0;}
            }
            Record();
        }
        void Record()
        {
            var s=Model.State;
            Snapshot.frames.Add(new LiveTrialFrame {time=Model.Time,angle=s.angle,latched=s.latched,
                rope=s.ropeTaut,hook=s.hook,contact=s.bodyContact,fallen=s.fallen,wedge=Wedge,
                tu=s.tu,operatorPosition=s.operatorPosition});
        }
        public GateState ViewState => new GateState {angle=Model.State.angle,
            velocity=(Model.State.angle-Snapshot.previousAngle)/Model.Config.stepSeconds,
            rope=Model.State.ropeTaut,hook=Model.State.hook,latched=Model.State.latched,
            bodyForce=Model.State.bodyContact && !Snapshot.cleared &&
                (Snapshot.id=="hold"||Snapshot.id=="help"),wedge=Wedge};
        public string Report => "TEST ONLY, kernel B2; t0="+Snapshot.t0+"; t1="+Snapshot.t1+
            "; t2="+Snapshot.t2+"; t3="+Snapshot.t3+"; delta="+Snapshot.delta+
            "; Tu.fallen="+Model.State.fallen+
            (Snapshot.id=="after"?"; ban dau sau nga, khong mo phong nguyen nhan":"")+
            ". Chuoi gay nga INCONCLUSIVE; khong dinh danh hay suy y dinh.";
    }
}
