using UnityEngine;
using static UnityEngine.Mathf;

public partial class Duel
{
    const string ember="FF5326", basalt="383346", ash="65546A";
    static void PrepareGlow()
    {
        foreach(string key in new[]{ember,"FFDB76"})
        {
            var m=new Material(Shader.Find("Standard")){color=C(key)};
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor",C(key)*1.6f);
            palette[key]=m;
        }
    }
    void Ruins()
    {
        PrepareGlow();
        var gate=Resources.Load<GameObject>("Forged/SolsticeGate");
        builtCourt=BuildCourt(gate);
        if(builtCourt)return;
        Shape(transform,basalt,new(0,-.43f,0),new(24,.4f,24),PrimitiveType.Cylinder);
        Shape(transform,gold,new(0,-.03f,0),new(19,.025f,19),PrimitiveType.Cylinder);
        Shape(transform,"625D70",new(0,-.02f,0),new(18.65f,.02f,18.65f),PrimitiveType.Cylinder);
        Shape(transform,"84707A",new(0,0,0),new(8,.004f,8),PrimitiveType.Cylinder);
        for(int i=0;i<40;i++)
        {
            var t=Node("Citadel",transform,Vector3.zero);
            t.localEulerAngles=new(0,i*9,0);
            Shape(t,gold,new(0,.012f,4),new(.57f,.01f,.065f));
            Shape(t,"C29C7A",new(0,.01f,8),new(.09f,.01f,i%5==0?2:.48f));
            Shape(t,basalt,new(0,-.7f,11),new(1.78f,1.8f,1));
            float h=4+i*13%9;
            Shape(t,"54455D",new(0,-3,30+i%4),new(7,h*2,7)).localEulerAngles=new(13,20,22);
            if(i%5==0)
            {
                if(gate)
                {
                    var arch=Instantiate(gate,t,false).transform;
                    arch.localPosition=new Vector3(0,-.4f,18);
                    arch.localRotation=Quaternion.Euler(0,180,0)*arch.localRotation;
                    continue;
                }
                for(int s=-1;s<=1;s+=2)
                {
                    Shape(t,ash,new(s*2.5f,3,18),new(1.45f,7,1.6f));
                    Shape(t,basalt,new(s*2.5f,6.4f,18),new(1.94f,.6f,2));
                    Shape(t,ember,new(s*2.5f,4,17.18f),new(.12f,3,.06f));
                    Shape(t,ash,new(s*1.78f,6,18),new(.95f,2.7f,1.3f)).localEulerAngles=new(0,0,45*s);
                }
                Shape(t,basalt,new(0,7.1f,18),new(7.4f,1,2));
                Shape(t,"FFDB76",new(0,7,16.94f),new(.74f,.74f,.13f)).localEulerAngles=new(0,0,45);
            }
            else
            {
                Shape(t,ash,new(0,h*.22f-1,17),new(1.6f,h*.5f,1.6f)).localEulerAngles=new(0,0,i%3*7-7);
                Shape(t,i%2==0?ember:basalt,new(0,.3f,11),new(.32f,.68f,.32f)).localEulerAngles=new(15,0,28);
            }
        }
    }

    partial class Fighter
    {
        Transform claw,warning;
        public bool beast,slam;
        int attacks;
        public void Beast(Transform parent,float z)
        {
            beast=true; hp=180;
            root=Node("Cinderhorn",parent,new(0,0,z));
            body=Node("Carapace",root,Vector3.up*1.4f);
            Shape(body,basalt,new(0,.15f,0),new(1.58f,1.6f,1.26f),PrimitiveType.Sphere);
            Shape(body,ember,new(0,0,.58f),new(.45f,.45f,.15f)).localEulerAngles=new(0,0,45);
            Sculpt(body,"Skull",iron,new(0,.63f,.55f),new(-.34f,.27f,.28f,.05f),new(-.04f,.5f,.44f,.05f),new(.24f,.54f,.44f,0),new(.43f,.28f,.31f,-.08f));
            Sculpt(body,"Muzzle",ash,new(0,.39f,.94f),new(-.21f,.26f,.17f,0),new(.03f,.4f,.27f,0),new(.17f,.33f,.23f,-.03f));
            for(int s=-1;s<=1;s+=2)
            {
                Shape(body,"FFDB76",new(s*.23f,.72f,.96f),new(.28f,.09f,.07f)).localEulerAngles=new(0,0,s*22);
                Facet(body,steel,new(s*.25f,.41f,1.12f),.084f,0,.34f).localEulerAngles=new(170,0,0);
                Sculpt(body,"Horn",gold,new(s*.36f,.81f,.45f),new(0,.21f,.2f,0),new(.38f,.16f,.16f,0),new(.74f,.1f,.12f,-.1f)).localEulerAngles=new(0,0,-s*47);
                Sculpt(body,"Horn hook","FFDB76",new(s*.88f,1.29f,.35f),new(0,.112f,.13f,0),new(.18f,.092f,.105f,-.05f),new(.34f,.052f,.062f,-.04f)).localEulerAngles=new(0,0,-s*9);
                var leg=Node("Hock",root,new(.44f*s,1,0));
                if(s<0)left=leg;else right=leg;
                Sculpt(leg,"Haunch",basalt,Vector3.zero,new(-.8f,.24f,.24f,-.08f),new(-.49f,.27f,.32f,.04f),new(-.15f,.37f,.385f,0),new(.1f,.27f,.31f,0));
                Sculpt(leg,"Paw",iron,Vector3.zero,new(-1,.32f,.425f,.14f),new(-.91f,.36f,.46f,.14f),new(-.72f,.31f,.33f,.04f),new(-.62f,.23f,.24f,-.04f));
                var fist=Node("Claw",body,new(s*.91f,.4f,0));
                if(s<0)claw=fist;else arm=fist;
                Sculpt(fist,"Shoulder plate",ash,Vector3.zero,new(-.36f,.38f,.39f,0),new(.02f,.51f,.48f,0),new(.33f,.38f,.37f,0),new(.44f,.16f,.17f,0));
                Sculpt(fist,"Gauntlet",basalt,Vector3.zero,new(-1.2f,.32f,.34f,.21f),new(-.84f,.415f,.41f,.17f),new(-.6f,.27f,.27f,.14f),new(0,.32f,.34f,0));
                Facet(fist,ember,new(0,-.84f,.17f),.43f,.37f,.09f,12);
                for(int j=-1;j<=1;j++)
                    Facet(fist,steel,new(j*.21f,-1.08f,.39f),.108f,0,.49f).localEulerAngles=new(145,0,0);
            }
            warning=Node("Impact radius",root,Vector3.up*.04f);
            for(int i=0;i<48;i++)
            {
                float r=i*PI/24;
                Shape(warning,ember,new(Sin(r)*DuelRules.Radius,0,Cos(r)*DuelRules.Radius),new(.39f,.035f,.11f)).localEulerAngles=new(0,i*7.5f,0);
            }
            warning.gameObject.SetActive(false);
        }
        public void Collapse()
        {
            if(warning)warning.gameObject.SetActive(false);
            if(lane)lane.gameObject.SetActive(false);
            root.localRotation=Quaternion.Euler(-85,root.eulerAngles.y,0);
            root.position+=Vector3.up*.53f;
        }
        void AnimateBeast(float phase,float speed)
        {
            warning.gameObject.SetActive(slam && swing>0 && !hit);
            float lift=swing<=0?0:SmoothStep(0,1,phase/.39f)*(1-SmoothStep(0,1,InverseLerp(.39f,.53f,phase)));
            float step=Ready?Sin(stride)*speed*38:0;
            left.localEulerAngles=new(step,0,0); right.localEulerAngles=new(-step,0,0);
            body.localPosition=Vector3.up*(1.4f+.06f*Sin(Time.time*4)+.19f*lift);
            body.localEulerAngles=new(stun>0?-24:hit && swing>0?28*(1-phase):8-18*lift,slam?0:lift*32,0);
            arm.localEulerAngles=new(-14-lift*127-step*.4f,0,0);
            claw.localEulerAngles=new(-14-(slam?lift*127:0)+step*.4f,0,0);
        }
    }
}
