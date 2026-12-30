using UnityEngine;
using static UnityEngine.Mathf;

public partial class Duel
{
    static readonly string[] partNames={"双角","左爪","右爪","腿部","胸核"};
    static readonly string[] rewards={"封锁冲撞","爪击减半，砸地减伤","爪击前摇变长","击倒 3 秒","永久开核，虚弱 5 秒"};
    partial class Fighter
    {
        public HuntRules hunt;
        public Quarry selected=Quarry.Legs,aim;
        public bool rushing;
        public float noticeTime;
        public string notice,lastCut;
        public Vector3 point;
        public bool fracture;
        readonly SphereCollider[] zones=new SphereCollider[7];
        Transform lane;
        Transform swordShoulder;
        // Rotate the existing swing toward the locked zone only around contact.
        public void AimSwing(Fighter target,float phase)
        {
            if(swing<=0 || !blade || target.hp<=0)return;
            if(!targeting && Vector3.Dot(root.forward,(target.root.position-root.position).normalized)<.55f)return;
            float contact=chain==3?.46f:.39f;
            float weight=SmoothStep(0,1,1-Abs(phase-contact)/.19f);
            if(weight<=0)return;
            if(!swordShoulder)
            {
                swordShoulder=arm;
                if(skin)foreach(var bone in joints)if(bone.name=="mainArm"){swordShoulder=bone;break;}
            }
            var offset=target.Target(aim,root.position,out bool valid)-swordShoulder.position;
            if(!valid)return;
            Vector3 reach=blade.transform.position-swordShoulder.position;
            Quaternion adjust=Quaternion.FromToRotation(reach,offset);
            swordShoulder.rotation=Quaternion.RotateTowards(Quaternion.identity,adjust,53*weight)*swordShoulder.rotation;
        }
        public void BeginHunt()
        {
            hunt=new HuntRules();hp=trials[tier].health;
            if(skin){restPosition=skin.transform.localPosition;restRotation=skin.transform.localRotation;}
            void Zone(int index,string bone,Transform fallback,Vector3 center,float radius)
            {
                var anchor=fallback;
                if(skin)foreach(var j in joints)if(j.name==bone){anchor=j;break;}
                var t=Node("Hurt_"+index,anchor,Vector3.zero);
                t.position=root.TransformPoint(center);
                var zone=t.gameObject.AddComponent<SphereCollider>();
                zone.isTrigger=true;zone.radius=radius/Max(.001f,Abs(t.lossyScale.x));
                zones[index]=zone;
            }
            Zone(0,"torso",body,new(-.7f,2.52f,.51f),.49f);
            Zone(1,"secondClaw",claw,new(-1.11f,.84f,.57f),.56f);
            Zone(2,"mainArm",arm,new(1.11f,.84f,.57f),.56f);
            Zone(3,"leftHip",left,new(-.50f,.59f,.24f),.46f);
            Zone(4,"torso",body,new(0,1.52f,.65f),.34f);
            Zone(5,"torso",body,new(.7f,2.52f,.51f),.49f);
            Zone(6,"rightHip",right,new(.50f,.59f,.24f),.46f);
            lane=Node("Charge warning",root,Vector3.zero);
            for(int s=-1;s<=1;s+=2)
                Shape(lane,ember,new(s*.81f,.055f,3.4f),new(.062f,.032f,6.8f));
            lane.gameObject.SetActive(false);
        }
        public void HuntInput(float dt)
        {
            hunt.Advance(dt);noticeTime-=dt;
            if(Input.GetKeyDown(KeyCode.Q))selected=(Quarry)(((int)selected+4)%5);
            if(Input.GetKeyDown(KeyCode.E))selected=(Quarry)(((int)selected+1)%5);
            for(int i=0;i<5;i++)if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i)))selected=(Quarry)i;
        }
        public Vector3 Target(Quarry part,Vector3 from,out bool connected)
        {
            int i=(int)part;
            int other=i==0?5:i==3?6:i;
            var z=zones[i];
            if((zones[other].transform.position-from).sqrMagnitude<(z.transform.position-from).sqrMagnitude)z=zones[other];
            var dir=(from-root.position).normalized;
            var center=z.transform.position;
            float reach=z.radius*Abs(z.transform.lossyScale.x)+2.16f;
            connected=HuntRules.Accessible(part,Vector3.Dot(dir,root.forward),Vector3.Dot(dir,root.right))
                && (center-from-Vector3.up*1.32f).sqrMagnitude<=reach*reach
                && Corridor(from,center,.88f);
            return center;
        }
        public int PartHit(Quarry part,Vector3 from,int normal)
        {
            point=Target(part,from,out bool connected);
            bool sealedCore=part==Quarry.Core && !hunt.Open;
            int damage=hunt.Cut(part,normal,connected,out fracture);
            lastCut=!connected?"擦伤":sealedCore?"护甲":partNames[(int)part];
            if(!connected)point=root.position+Vector3.up*1.15f;
            if(fracture)
            {
                notice=partNames[(int)part]+"破坏  ·  "+rewards[(int)part];noticeTime=1.65f;
                if(part==Quarry.Legs || (part==Quarry.Horns && rushing))
                {
                    swing=buffer=0;push=Vector3.zero;rushing=slam=false;
                    lane.gameObject.SetActive(false);warning.gameObject.SetActive(false);
                    stun=Max(stun,.26f);
                }
            }
            return Max(0,hp-damage);
        }
        public void ShowHunt()
        {
            lane.gameObject.SetActive(rushing && swing>0 && !hit);
            float fall=Min(Clamp01((3-hunt.down)*6),Clamp01(hunt.down*3));

            var visual=skin?skin.transform:body;
            if(skin)
            {
                visual.localPosition=restPosition+Vector3.down*(.49f*fall);
                visual.localRotation=Quaternion.Euler(20*fall,0,20*fall)*restRotation;
            }
            else body.localPosition+=Vector3.down*(.78f*fall);
        }
        public Vector3 restPosition;
        public Quaternion restRotation;
    }

    void HuntHud(float w,float h)
    {
        var hunt=b.hunt;
        float x=w-231;
        bool expanded=partTime>0 || map;
        if(expanded)
        {
        Wash(x-38,34,284,302,1);
        RectFill(x,70,209,227,ink,.64f);
        RectFill(x+12,106,185,1,sand,.6f);
        Type(x+104,91,"部位选择    Q / E",16,sand);
        int index=(int)b.selected;
        for(int i=0;i<5;i++)
        {
            float y=122+i*29;
            int value=hunt.remaining[i];
            Color c=value==0?aqua:i==index?sand:muted;
            if(i==index)RectFill(x+4,y-13,201,27,c,.14f);
            Type(x+13,y,(i+1)+"   "+partNames[i],15,c,TextAnchor.MiddleLeft);
            if(value>0)
            {
                RectFill(x+93,y-3,61,6,ink);
                RectFill(x+93,y-3,61f*value/HuntRules.MaxDurability[i],6,c);
            }
            Type(x+196,y,value==0?"已破":value.ToString(),14,c,TextAnchor.MiddleRight);
        }
        Type(x+104,272,rewards[index],14,ivory);
        }
        else
        {
            int i=(int)b.selected;
            int current=hunt.remaining[i];
            Wash(x-37,58,282,67);
            Jewel(x+13,87,7,current==0?aqua:sand);
            Type(x+30,87,partNames[i]+"   "+(current==0?"已破":current+" / "+HuntRules.MaxDurability[i]),15,ivory,TextAnchor.MiddleLeft);
            Type(x+197,87,"Q / E",13,sand,TextAnchor.MiddleRight);
            RectFill(x+12,105,185,3,ink);
            RectFill(x+12,105,185f*current/HuntRules.MaxDurability[i],3,sand);
        }
        var focus=a.swing>0 && !a.hit?a.aim:b.selected;
        Vector3 target=b.Target(focus,a.root.position,out bool inRange);
        Vector3 pt=cam.WorldToScreenPoint(target)/unit;
        bool armored=focus==Quarry.Core&&!hunt.Open;
        Color tint=armored?coral:inRange?aqua:sand;
        if(pt.z>0 && !ended && !overview && pt.x>40 && pt.x<w-40 && h-pt.y>150 && pt.y>90)
        {
            float y=h-pt.y;
            for(int s=-1;s<=1;s+=2){
                RectFill(pt.x+12*s-1,y-7,2,14,tint);
                RectFill(pt.x+9*s-3,y-7,6,2,tint);
                RectFill(pt.x+9*s-3,y+5,6,2,tint);
            }
        }
        string status=hunt.down>0?$"倒地 {hunt.down:F1}s   ·   按 5 攻核":
            hunt.weakness>0?$"虚弱 {hunt.weakness:F1}s   ·   全身增伤":
            hunt.Broken(Quarry.Core)?"核心已破   ·   弱点常驻":
            hunt.Open?$"核心暴露 {hunt.exposure:F1}s   ·   按 5 攻核":
            armored?"核心受护   ·   破腿或等砸地结束":"目标 "+partNames[(int)focus]+(inRange?"   ·   可命中":"   ·   靠近或绕侧");
        if(expanded || hunt.Open || armored)
        {
            float y=expanded?299:118;
            Wash(x-36,y-5,281,45);
            Type(x+104,y+17,status,14,hunt.Open?aqua:tint);
        }
        if(b.noticeTime>0)Type(w/2,h-105,b.notice,19,sand);
    }
}
