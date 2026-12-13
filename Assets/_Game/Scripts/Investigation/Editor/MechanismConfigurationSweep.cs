using System;
using System.IO;
using System.Linq;
using System.Globalization;
using System.Text;
using UnityEditor;
using UnityEngine;
using ConRoi.PreviewLocal.MechTest;

namespace ConRoi.Investigation
{
    // Instrumented replay of the published input protocol, not a new hypothesis sweep.
    // Two actors are Tu and an unnamed DK operator; no inferred suspect identity.
    public static class MechanismConfigurationSweep
    {
        static readonly CultureInfo C=CultureInfo.InvariantCulture;
        static string N(double v)=>v.ToString("R",C);
        static string N(float v)=>v.ToString("R",C);
        [MenuItem(ConRoi.Gameplay.EditorChecks.InvestigationEditorMenus.Sweep)]
        public static void Run()
        {
            if(Application.isPlaying)throw new InvalidOperationException("EditMode only");
            var root=Path.GetFullPath(Path.Combine(Application.dataPath,".."));
            if(root!=@"C:\ConRoi_PREVIEW_LOCAL_20261111")throw new InvalidOperationException("Wrong project");
            string output=Path.Combine(root,"LocalPreviewEvidence/V37_followup_20261124/sweep108");
            if(Directory.Exists(output))throw new InvalidOperationException("Never overwrite evidence");
            Directory.CreateDirectory(output);
            var source=AssetDatabase.LoadAssetAtPath<MechTestConfig>("Assets/PreviewLocal/MechTest/Config/MECH_TEST_ONLY.asset").parameters;
            var csv=new StringBuilder("id,returnTorque,mobility,speed,reaction,holdingTorque,stepSeconds,releaseAngle,latchTolerance,openingPushTorque,t0,t1,t2,t3,delta,tuAtP,angleAtP,tuCrossed,operatorAtP,samples,D_holder_sequence,M_used,Tu_holds_D_from_P,D_holder_at_crossing,tu_cross_x,tu_cross_y,tu_cross_z,operator_cross_x,operator_cross_y,operator_cross_z,classification_protocol,identity_conclusion,setup_push_source\n");
            int count=0,crossed=0;
            using(var trace=new StreamWriter(Path.Combine(output,"per-step.csv"),false,new UTF8Encoding(false)))
            {
                trace.WriteLine("id,phase,t,angle,C_latched,D_taut,pullD,M_used,D_holder,D_holder_identity,tu_x,tu_y,tu_z,operator_x,operator_y,operator_z,pushTorque,holdingTorque,fallen");
                foreach(float torque in source.returnTorques)
                foreach(float mobility in source.mobilities)
                foreach(float speed in source.moveSpeeds)
                foreach(float reaction in source.reactionSeconds)
                foreach(float hold in source.holdingTorques)
                {
                    var p=source.Copy();p.returnTorque=torque;p.mobility=mobility;
                    var m=new MechTestModel(p);string id="alternative_"+count.ToString("D3");
                    int samples=0;bool invalidRole=false,usedM=false,tuD=false;
                    Action<MechInput,string> tick=(input,phase)=>{
                        // Attribution is explicit instrumentation of the input provider.
                        string provider=input.hookM?"M":input.pullD?"DK_operator":"none";
                        if(input.pullD&&m.State.operatorPosition!=p.dk)invalidRole=true;
                        m.Step(input);samples++;var s=m.State;usedM|=s.hook;
                        trace.WriteLine(string.Join(",",id,phase,N(m.Time),N(s.angle),s.latched,s.ropeTaut,input.pullD,
                            s.hook,provider,"UNASSIGNED",N(s.tu.x),N(s.tu.y),N(s.tu.z),
                            N(s.operatorPosition.x),N(s.operatorPosition.y),N(s.operatorPosition.z),
                            N(input.pushTorque),N(input.holdingTorque),s.fallen));
                    };
                    Func<MechInput> idle=()=>new MechInput {tuDesired=m.State.tu,operatorDesired=m.State.operatorPosition};
                    int bound=Mathf.CeilToInt(p.runDurationSeconds/p.stepSeconds);
                    for(int i=0;i<bound&&m.State.angle<p.releaseAngle-p.contactSkin;i++)
                    {
                        var input=idle();input.pullD=true;
                        input.pushTorque=Mathf.Min(p.openingPushTorque,p.returnTorque+
                            (p.releaseAngle-m.State.angle)/(p.mobility*p.stepSeconds));
                        tick(input,"setup_open_fixture");
                    }
                    var contact=m.ContactPoint(m.State.angle);
                    for(int i=0;i<bound&&Vector3.Distance(m.State.tu,contact)>p.contactSkin;i++)
                    {
                        var input=idle();input.pullD=true;input.pushTorque=p.returnTorque;
                        input.tuDesired=Vector3.MoveTowards(m.State.tu,contact,speed*p.stepSeconds);
                        tick(input,"setup_approach_fixture");
                    }
                    double t0=m.Time,t1=-1,t2=-1,t3=-1,atP=-1,cross=-1,opAtP=-1;
                    float angleAtP=-1;int stage=0,waypoint=0;
                    Vector3 tuCross=Vector3.zero,opCross=Vector3.zero;string holderCross="not_crossed";
                    for(int i=0;i<bound;i++)
                    {
                        var s=m.State;var input=idle();double elapsed=m.Time-t0;
                        if(elapsed<reaction){input.holdingTu=true;input.holdingTorque=hold;input.tuDesired=m.ContactPoint(s.angle);}
                        else
                        {
                            var target=stage==0?p.repositionVia:stage==1?p.p:p.fallTarget;
                            input.tuDesired=Vector3.MoveTowards(s.tu,target,speed*p.stepSeconds);
                            input.allowFall=stage==2;
                        }
                        if(waypoint<p.operatorPath.Length)
                            input.operatorDesired=Vector3.MoveTowards(s.operatorPosition,p.operatorPath[waypoint],speed*p.stepSeconds);
                        float previous=s.angle;
                        tick(input,"released_reposition_"+stage);
                        if(t1<0&&s.angle<previous)t1=m.Time;
                        if(t2<0&&s.angle==0)t2=m.Time;
                        if(t3<0&&s.latched)t3=m.Time;
                        if(waypoint<p.operatorPath.Length&&Vector3.Distance(s.operatorPosition,p.operatorPath[waypoint])<p.contactSkin)
                        {waypoint++;if(waypoint==p.operatorPath.Length)opAtP=m.Time;}
                        if(elapsed>=reaction&&stage==0&&Vector3.Distance(s.tu,p.repositionVia)<p.contactSkin)stage=1;
                        else if(stage==1&&Vector3.Distance(s.tu,p.p)<p.contactSkin){stage=2;atP=m.Time;angleAtP=s.angle;}
                        if(cross<0&&s.fallen){cross=m.Time;tuCross=s.tu;opCross=s.operatorPosition;holderCross=s.hook?"M":s.ropeTaut?"unknown":"none";}
                    }
                    if(cross>=0)crossed++;
                    // This protocol has no alternative human identity binding; do not label it (b).
                    string category=invalidRole?"INCONCLUSIVE_provider_outside_DK":"INCONCLUSIVE_identity_not_tested";
                    csv.AppendLine(string.Join(",",id,N(torque),N(mobility),N(speed),N(reaction),N(hold),
                        N(p.stepSeconds),N(p.releaseAngle),N(p.latchToleranceDegrees),N(p.openingPushTorque),
                        N(t0),N(t1),N(t2),N(t3),N(t3>=0?t3-t0:-1),N(atP),N(angleAtP),N(cross),N(opAtP),
                        samples,"DK_operator_then_none",usedM,tuD,holderCross,N(tuCross.x),N(tuCross.y),N(tuCross.z),
                        N(opCross.x),N(opCross.y),N(opCross.z),category,"INCONCLUSIVE_identity_unassigned","active_fixture_not_identity_evidence"));
                    count++;
                }
            }
            File.WriteAllText(Path.Combine(output,"per-configuration.csv"),csv.ToString(),new UTF8Encoding(false));
            if(count!=108)throw new InvalidOperationException("Published sweep requires108 configurations");
            Debug.Log("SWEEP37 PASS engine protocol runs="+count+" crossed="+crossed+
                "; D holder role DK_operator -> none; human identity UNASSIGNED; outside-model INCONCLUSIVE; "+output);
        }
    }
}
