using UnityEngine;
using static UnityEngine.Mathf;

public partial class Duel
{
    partial class Fighter
    {
        Transform pelvis,shieldJoint,wrist;
        Vector3 pelvisRest,travelAxis;
        float walkWeight,runWeight,cycle;
        public bool walking;
        sealed class Leg
        {
            public Transform hip,knee,boot;
            public Quaternion flat;
            public Vector3 anchor;
            public bool planted;
        }
        readonly Leg[] legs={new Leg(),new Leg()};
        void PrepareGait()
        {
            if(beast)return;
            foreach(var j in joints){
                switch(j.name){
                    case "Base":pelvis=j;break;
                    case "shieldArm":shieldJoint=j;break;
                    case "grip":wrist=j;break;
                    case "leftKnee":legs[0].knee=j;break;
                    case "rightKnee":legs[1].knee=j;break;
                    case "leftBoot":legs[0].boot=j;break;
                    case "rightBoot":legs[1].boot=j;break;
                }
            }
            legs[0].hip=leftThigh;legs[1].hip=rightThigh;
            if(!pelvis)return;
            pelvisRest=pelvis.localPosition;
            foreach(var leg in legs){
                if(!leg.hip||!leg.knee||!leg.boot){pelvis=null;return;}
                leg.flat=Quaternion.Inverse(root.rotation)*leg.boot.rotation;
            }
        }
        void TravelPose(float dt)
        {
            if(!pelvis)return;
            pelvis.localPosition=pelvisRest;
            if(!Ready){
                walkWeight=runWeight=0;
                foreach(var leg in legs)leg.planted=false;
                return;
            }
            float speed=locomotion.magnitude*4.35f;
            float mix=1-Exp(-dt*18);
            walkWeight=Lerp(walkWeight,Clamp01(speed/1.3f),mix);
            runWeight=Lerp(runWeight,SmoothStep(0,1,InverseLerp(1.9f,5.5f,speed)),mix);
            if(speed>.04f){
                var dir=locomotion.normalized;
                travelAxis=Vector3.Dot(travelAxis,dir)<0?dir:Vector3.Lerp(travelAxis,dir,mix).normalized;
            }
            if(walkWeight<.006f){
                foreach(var leg in legs)leg.planted=false;
                return;
            }
            cycle=Repeat(cycle+speed*dt/StepCycle.Length(runWeight),1);
            float angle=cycle*PI*2;
            float swingWave=Cos(angle)*walkWeight;
            float load=Cos((cycle-StepCycle.Stance(runWeight)*.5f)*PI*2);
            float dip=.5f+.5f*Cos(angle*2);
            // Extend the stance leg at mid-step. Running keeps a deeper compression.
            float lower=.026f+.052f*runWeight+(.062f-.022f*runWeight)*dip;
            float shift=-load*Lerp(.034f,.014f,runWeight);
            pelvis.position+=walkWeight*(root.right*shift-root.up*lower);
            var local=root.InverseTransformDirection(travelAxis);
            float twist=swingWave*(5+6*runWeight)*local.z;
            float lean=walkWeight*(3+10*runWeight)*local.z;
            spine.rotation=Quaternion.AngleAxis(twist,root.up)*Quaternion.AngleAxis(lean,root.right)*
                Quaternion.AngleAxis(-local.x*walkWeight*8,root.forward)*spine.rotation;
            if(helm)helm.rotation=Quaternion.AngleAxis(-twist*.74f,root.up)*Quaternion.AngleAxis(-lean*.6f,root.right)*helm.rotation;
            float arms=guard?.16f:1;
            float swingAngle=arms*Cos(angle-.29f)*walkWeight*(10+13*runWeight)*local.z;
            if(rightFist)rightFist.rotation=Quaternion.AngleAxis(-swingAngle,root.right)*rightFist.rotation;
            if(shieldJoint)shieldJoint.rotation=Quaternion.AngleAxis(swingAngle*.8f,root.right)*shieldJoint.rotation;
            if(wrist)wrist.rotation=Quaternion.AngleAxis(arms*Sin(angle-.45f)*walkWeight*8,root.right)*wrist.rotation;
            for(int i=0;i<2;i++)PlaceFoot(legs[i],Repeat(cycle+i*.5f,1),i==0?-1:1,local.x);
        }
        void PlaceFoot(Leg leg,float phase,int side,float lateral)
        {
            StepCycle.Sample(phase,runWeight,out float reach,out float lift,out float roll);
            var hip=leg.hip;var knee=leg.knee;var boot=leg.boot;
            var direction=travelAxis-root.right*lateral*.55f;
            float pitch=roll*Vector3.Dot(root.forward,travelAxis);
            float toeClearance=Max(0,Sin(pitch*Deg2Rad)*.235f);
            var goal=root.position+root.right*(side*.158f)+root.up*(.103f+Max(lift,toeClearance))+direction*reach;
            bool stance=phase<StepCycle.Stance(runWeight)&&walkWeight>.65f;
            if(stance){
                if(!leg.planted)leg.anchor=goal;
                // Release a planted foot on sharp turns before the legs cross.
                goal+=Vector3.ClampMagnitude(leg.anchor-goal,.095f);
            }
            leg.planted=stance;
            float upper=Vector3.Distance(hip.position,knee.position);
            float lower=Vector3.Distance(knee.position,boot.position);
            var axis=(goal-hip.position).normalized;
            float d=Clamp(Vector3.Distance(goal,hip.position),Abs(upper-lower)+.001f,upper+lower-.001f);
            float along=(upper*upper-lower*lower+d*d)/(2*d);
            var pole=Vector3.ProjectOnPlane(root.forward+root.right*(side*.12f),axis).normalized;
            var bend=axis*along+pole*Sqrt(Max(0,upper*upper-along*along));
            var originalBoot=boot.rotation;
            hip.rotation=Quaternion.Slerp(Quaternion.identity,Quaternion.FromToRotation(knee.position-hip.position,bend),walkWeight)*hip.rotation;
            knee.rotation=Quaternion.Slerp(Quaternion.identity,Quaternion.FromToRotation(boot.position-knee.position,goal-knee.position),walkWeight)*knee.rotation;
            var flat=Quaternion.AngleAxis(pitch,root.right)*root.rotation*leg.flat;
            boot.rotation=Quaternion.Slerp(originalBoot,flat,walkWeight);
        }
    }
}
