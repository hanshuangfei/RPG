using UnityEngine;
using static UnityEngine.Mathf;
public partial class Duel
{
    partial class Fighter
    {
        public BeastBrain brain;
        public BeastMove pending;
        public bool landed;
        public bool FollowUp=>beast && brain.Action==BeastMove.FollowUp;
        public float Contact=>beast?(slam?.59f:BeastBrain.ChargeStart):chain==3?.46f:.39f;
        public float Windup=>swing>0&&!hit?Clamp01((1-swing/duration)/Contact):0;
        public string Cue=>rushing?"冲撞   ·   横向闪避":slam?"蓄力砸地   ·   离开红圈":FollowUp?"追击   ·   侧闪":"爪击   ·   举盾格挡";
        public void AttackPose(float phase)
        {
            if(!spine)return;
            if(!beast){
                if(dodge>0){
                    float t=Clamp01(1-dodge/.32f);
                    var direction=root.InverseTransformDirection(evade);
                    float lean=Sin(PI*t);
                    spine.rotation=Quaternion.AngleAxis(-direction.x*lean*22,root.forward)
                        *Quaternion.AngleAxis((direction.z-1)*lean*20,root.right)*spine.rotation;
                }else if(swing>0){
                    float settle=Sin(PI*InverseLerp(Contact,1,phase));
                    float weight=chain==3?9:4;
                    spine.rotation=Quaternion.AngleAxis(weight*settle,root.right)*spine.rotation;
                }
                return;
            }
            if(swing<=0){
                if(Ready&&leftThigh&&rightThigh){
                    float step=root.InverseTransformDirection(locomotion).x*Sin(stride)*34;
                    leftThigh.rotation=Quaternion.AngleAxis(-step,root.forward)*leftThigh.rotation;
                    rightThigh.rotation=Quaternion.AngleAxis(step,root.forward)*rightThigh.rotation;
                }
                return;
            }
            float lift=SmoothStep(0,1,InverseLerp(0,.34f,phase));
            float drop=SmoothStep(0,1,InverseLerp(Contact-.11f,Contact+.04f,phase));
            float relax=1-SmoothStep(0,1,InverseLerp(Contact+.07f,1,phase));
            float load=lift*(1-drop);
            float pitch=rushing?(-9*load+24*drop*relax):slam?(-8*load+9*drop*relax):0;
            float twist=slam||rushing?0:(FollowUp?-1:1)*(load*13-drop*relax*14);
            spine.rotation=Quaternion.AngleAxis(pitch,root.right)*Quaternion.AngleAxis(twist,root.up)*spine.rotation;
        }
    }
    Vector3 Decide(float dt,Vector3 f,float dist,Vector3 side,out bool strike)
    {
        var brain=b.brain;
        brain.Advance(dt,a.guard,b.stun>0||b.hunt.down>0);
        strike=false;
        if(!b.Ready)return Vector3.zero;
        var p=b.root.position;
        // The player can stand closer to a pillar than the larger monster.
        bool clear=Corridor(p,a.root.position,1.519f);
        bool reach=clear || (dist<2.36f && Corridor(p,a.root.position,.9f));
        bool facing=Vector3.Dot(b.root.forward,-f)>.88f;
        bool rush=b.hunt.CanRush(dist)&&Corridor(p,a.root.position,1.55f);
        var move=brain.Choose(dist,facing,reach,rush,a.riposte>0);
        Vector3 input=Vector3.zero;
        switch(move){
            case BeastMove.Wait:break;
            case BeastMove.Chase:
                input=Navigate(dt,f,dist,side);
                if(clear)input=-f*(b.Enraged?.88f:stage==1?.59f:.74f);
                break;
            case BeastMove.Circle:
            case BeastMove.Retreat:
                input=move==BeastMove.Retreat?f*.84f:side*brain.Side*.42f;
                var next=p+input*.65f;
                if(next.sqrMagnitude>78 || !Corridor(p,next,1.52f))
                    input=dist>2.3f?-f*.48f:Vector3.zero;
                break;
            default:
                strike=true;
                if(move==BeastMove.Charge)b.root.forward=-f;
                break;
        }
        if(!strike){
            var heading=!reach&&input.sqrMagnitude>.01f?input.normalized:-f;
            b.root.forward=Vector3.RotateTowards(b.root.forward,heading,dt*(b.Enraged?4.6f:3.4f),0);
        }else b.pending=move;
        return input;
    }
}
