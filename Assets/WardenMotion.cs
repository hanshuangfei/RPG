using UnityEngine;
using static UnityEngine.Mathf;
public partial class Duel
{
    partial class Fighter
    {
        public float rollQueue;
        float breathing;
        Vector3 travel;
        void Pose(Vector3 input,float dt)
        {
            float smooth=1-Exp(-18*dt);
            breathing+=dt*3;
            Vector3 dir=root.InverseTransformDirection(input);
            travel=Vector3.Lerp(travel,Ready?dir:Vector3.zero,smooth);
            gait=travel.magnitude;
            brace=Lerp(brace,guard?1:0,smooth);
            float dash=Sin(PI*Clamp01(dodge/.32f));
            float phase=swing>0?1-swing/duration:0;
            bool heavy=chain==3;
            float contact=heavy?.46f:.39f;
            float load=SmoothStep(0,1,phase/.23f);
            float release=SmoothStep(0,1,InverseLerp(.61f,1,phase));
            float cut=SmoothStep(0,1,InverseLerp(contact-.15f,contact+.15f,phase));
            float strength=load*(1-release);
            float sweep=(chain==2?-1:1)*(1-2*cut);
            float twist=heavy?24*(1-2*cut):sweep*42;
            float lean=stun>0?-22:travel.z*9+dash*43+brace*10+strength*(heavy?Lerp(-16,27,cut):9);
            float bob=.029f*Abs(Sin(stride))*gait-.188f*dash-.052f*brace-.065f*strength*cut;
            body.localPosition=new(0,.96f+bob+.009f*Sin(breathing),.09f*strength);
            body.localEulerAngles=new(lean,Lerp(-11+Sin(stride)*gait*9,twist,strength),-travel.x*10-sweep*strength*8);
            head.localEulerAngles=new(-lean*.55f,-twist*strength*.58f,0);
            mantle.localEulerAngles=new(11+gait*23+dash*27+Sin(breathing*2)*3,-twist*strength*.42f,travel.x*14);
            for(int i=0;i<2;i++)
            {
                float step=stride+i*PI;
                float lift=Max(0,Sin(step))*gait;
                float reach=Cos(step);
                float bend=12+lift*49+dash*54+brace*19+strength*cut*18;
                var hip=i==0?left:right;
                float thigh=-bend*.5f-reach*travel.z*32+(i==0?-1:1)*(5+strength*12);
                float lateral=reach*travel.x*29+(i==0?-4:4);
                hip.localPosition=new(hip.localPosition.x,.91f+bob,0);
                hip.localEulerAngles=new(thigh,0,lateral);
                knees[i].localEulerAngles=new(bend,0,0);
                feet[i].localPosition=Vector3.down*.405f;
                feet[i].rotation=root.rotation*Quaternion.Euler(lift*21,0,0);
                // Ground the stance foot while keeping the swing foot free.

                feet[i].position+=Vector3.up*Clamp(.095f+lift*.13f-feet[i].position.y,-.055f,.055f);
            }
            shield.localEulerAngles=new(-brace*55+gait*Sin(stride)*18+strength*18,brace*35,-12+brace*33);
            float arc=heavy?Lerp(-92,22,SmoothStep(0,1,InverseLerp(.24f,.55f,phase))):Lerp(chain==2?16:-30,chain==2?-28:18,cut);
            arm.localEulerAngles=new(Lerp(58+gait*Sin(stride)*18,arc,strength),Lerp(23,heavy?-8:sweep*45-15,strength),0);
            forearm.localEulerAngles=new(Lerp(-49,-11,strength),0,0);
            weapon.localEulerAngles=new(Lerp(-45,heavy?-4:0,strength),Lerp(9,heavy?0:sweep*24,strength),0);
            blade.emitting=strength>.6f && phase>contact-.15f && phase<contact+.19f;
        }
    }
}


