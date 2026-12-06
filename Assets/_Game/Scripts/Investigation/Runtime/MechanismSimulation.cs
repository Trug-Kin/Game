using System;
using System.Collections.Generic;
using UnityEngine;
using ConRoi.PreviewLocal.MechTest;

namespace ConRoi.Investigation
{
    [Serializable] public sealed class T9Scenario
    {
        public string id,label,expected;
        public bool pull,lean,hook,wedge,startOpen,release,personAtP;
    }
    [Serializable] public sealed class MechanismScenarioCatalog
    {
        public int version; public string warning; public T9Scenario[] scenarios;
        public static MechanismScenarioCatalog Load()
        {
            var asset=Resources.Load<TextAsset>("MechanismScenarioCatalog");
            if(!asset)throw new InvalidOperationException("Missing MechanismScenarioCatalog");
            var d=JsonUtility.FromJson<MechanismScenarioCatalog>(asset.text);
            if(d.version!=37||d.scenarios==null||d.scenarios.Length!=8)throw new InvalidOperationException("T9 needs exactly eight cases");
            var ids=new HashSet<string>();
            foreach(var s in d.scenarios)if(!ids.Add(s.id))throw new InvalidOperationException("Duplicate T9 ID");
            return d;
        }
    }
    [Serializable] public sealed class T9Frame
    {
        public double time; public float angle,clearance;
        public bool latched,rope,hook,contact,markerAcross;
        public Vector3 tu,operatorPosition;
        public string dHolder;
    }
    [Serializable] public sealed class T9Snapshot
    {
        public T9Scenario scenario; public MechParameters parameters; public MechTestState state;
        public bool released,holdsCleared;
        public float accumulator;
        public int endTick;
        public double t0=-1,t1=-1,t2=-1,t3=-1;
        public List<T9Frame> frames=new List<T9Frame>();
    }
    // The immutable MechTest is only consumed as a library. No ragdoll/free-fall.
    public sealed class MechanismSimulation
    {
        public T9Snapshot Snapshot {get;private set;}
        public MechTestModel Model {get;private set;}
        public bool Done=>Model.State.tick>=Snapshot.endTick;
        // Presentation/audio notification only. Payloads never alias saved simulation frames.
        public event Action<T9Frame> FrameAdvanced;
        public T9Frame ReadCurrentFrame()
        {
            if (Snapshot.frames.Count == 0) return null;
            return CopyFrame(Snapshot.frames[Snapshot.frames.Count - 1]);
        }
        static T9Frame CopyFrame(T9Frame frame) => new T9Frame {
            time=frame.time, angle=frame.angle, clearance=frame.clearance, latched=frame.latched,
            rope=frame.rope, hook=frame.hook, contact=frame.contact, markerAcross=frame.markerAcross,
            tu=frame.tu, operatorPosition=frame.operatorPosition, dHolder=frame.dHolder
        };
        public MechanismSimulation(T9Scenario scenario,MechParameters parameters)
        {
            var s=new MechTestState {tu=parameters.p,operatorPosition=scenario.personAtP?parameters.p:parameters.dk};
            if(scenario.startOpen){s.angle=parameters.releaseAngle;s.latched=false;s.ropeTaut=scenario.pull;}
            Model=new MechTestModel(parameters,s);
            if(scenario.startOpen&&scenario.lean)s.tu=Model.ContactPoint(s.angle);
            Snapshot=new T9Snapshot {scenario=JsonUtility.FromJson<T9Scenario>(JsonUtility.ToJson(scenario)),
                parameters=Model.Config.Copy(),state=s,endTick=Mathf.CeilToInt(parameters.runDurationSeconds/parameters.stepSeconds)};
            Record();
        }
        public MechanismSimulation(T9Snapshot saved)
        {
            if(saved==null||saved.scenario==null||saved.parameters==null||saved.state==null||
                saved.frames==null||saved.state.tick<0||saved.accumulator<0||
                float.IsNaN(saved.accumulator)||float.IsInfinity(saved.accumulator)||
                saved.endTick<saved.state.tick||saved.state.fallen||saved.state.angle<0||saved.state.angle>saved.parameters.maximumAngle)
                throw new ArgumentException("Invalid v37 T9 snapshot");
            Snapshot=InvestigationSerializer.Clone(saved);
            Model=new MechTestModel(Snapshot.parameters,Snapshot.state);
        }
        public void Release()
        {
            if(Snapshot.t0<0)Snapshot.t0=Model.Time;
            ExtendIfDone();Snapshot.released=true;
        }
        void ExtendIfDone()
        {
            if(Done)Snapshot.endTick=Model.State.tick+Mathf.CeilToInt(Model.Config.runDurationSeconds/Model.Config.stepSeconds);
        }
        public void ClearHolds(){ExtendIfDone();Snapshot.holdsCleared=true;}
        public void Advance(float seconds)
        {
            if(seconds<=0||float.IsNaN(seconds)||float.IsInfinity(seconds)||Done)return;
            Snapshot.accumulator+=seconds;
            while(Snapshot.accumulator+1e-7f>=Model.Config.stepSeconds&&!Done)
            {
                Snapshot.accumulator=Mathf.Max(0,Snapshot.accumulator-Model.Config.stepSeconds);
                Step();
            }
            if(Done)Snapshot.accumulator=0;
        }
        void Step()
        {
            var v=Snapshot;var c=v.scenario;var s=Model.State;var p=Model.Config;
            if(c.release&&!v.released)Release();
            bool hook=c.hook&&!v.holdsCleared&&!v.released;
            // A person at P has no reach to D. This is independent of the identity of Tu.
            bool pull=c.pull&&!c.personAtP&&!v.released;
            bool lean=c.lean&&!v.holdsCleared;
            bool wedge=c.wedge&&!v.holdsCleared;
            bool keeping=lean&&v.released;
            var input=new MechInput {pullD=pull,hookM=hook,allowFall=false,
                tuDesired=lean?Model.ContactPoint(s.angle):p.p,
                operatorDesired=c.personAtP?p.p:p.dk,
                holdingTu=keeping,holdingTorque=keeping?p.openingPushTorque:0,
                pushTorque=wedge?p.returnTorque:lean&&!keeping?p.openingPushTorque:0};
            float before=s.angle;Model.Step(input);v.state=Model.State;
            if(v.t0>=0)
            {
                if(v.t1<0&&s.angle<before)v.t1=Model.Time;
                if(v.t2<0&&s.angle==0)v.t2=Model.Time;
                if(v.t3<0&&s.latched){v.t3=Model.Time;}
            }
            Record();
            if (FrameAdvanced != null) FrameAdvanced(ReadCurrentFrame());
        }
        void Record()
        {
            var s=Model.State;var c=Snapshot.scenario;
            Snapshot.frames.Add(new T9Frame {time=Model.Time,angle=s.angle,latched=s.latched,rope=s.ropeTaut,
                hook=s.hook,contact=s.bodyContact,tu=s.tu,operatorPosition=s.operatorPosition,
                clearance=Model.Clearance(s.tu,s.angle),
                markerAcross=s.tu.z<0, dHolder=s.ropeTaut?(s.hook?"MECH_M":"operator@MECH_DK"):"none"});
        }
        public string Report=>"chưa nghiệm thu "+Snapshot.scenario.id+" | MECH_D "+(Model.State.ropeTaut?"căng":"chùng")+
            " | MECH_C "+(Model.State.latched?"cài":"nhả")+" | MECH_L "+Model.State.angle.ToString("F2")+
            " | t0="+Snapshot.t0+" t1="+Snapshot.t1+" t2="+Snapshot.t2+" t3="+Snapshot.t3+
            " Δt="+(Snapshot.t3>=0&&Snapshot.t0>=0?(Snapshot.t3-Snapshot.t0).ToString("F3"):"chưa có")+
            " | Không kiểm chứng vật lý hoặc suy luận ngoài đời.";
    }
}
