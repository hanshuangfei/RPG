using UnityEngine;
using static UnityEngine.Mathf;

public partial class Duel
{
    // One baked take per character. Each range includes both endpoints at 30 fps.
    partial class Fighter
    {
        GameObject skin;
        AnimationClip motion;
        Transform[] joints;
        Quaternion[] previous;
        Vector3[] positions;
        float idleTime,transition,blockTime;
        int lastStart=-1;
        Transform leftThigh,rightThigh,spine,rightFist,leftFist;
        float fadeSeconds;

        public void Dress()
        {
            string path=beast?"Forged/"+trials[tier].model:"Forged/DawnKnight";
            var prefab=Resources.Load<GameObject>(path);
            if(!prefab)return;
            foreach(var clip in Resources.LoadAll<AnimationClip>(path))
                if(!clip.name.StartsWith("__preview__") && clip.length>=(beast?178:155)/30f)motion=clip;
            if(!motion){Debug.LogWarning("No full animation take for "+path);return;}
            skin=Instantiate(prefab,root,false);
            var animator=skin.GetComponent<Animator>();
            if(animator)animator.enabled=false;
            var mesh=skin.GetComponentInChildren<SkinnedMeshRenderer>();
            if(!mesh){Destroy(skin);skin=null;return;}
            mesh.updateWhenOffscreen=true;
            if(beast)GuardianSkin(mesh);else ApplySurfaces(mesh);
            joints=skin.GetComponentsInChildren<Transform>();
            foreach(var bone in joints)
            {
                if(bone.name=="leftHip")leftThigh=bone;
                if(bone.name=="rightHip")rightThigh=bone;
                if(bone.name=="torso")spine=bone;
                if(bone.name=="mainArm")rightFist=bone;
                if(bone.name=="secondClaw")leftFist=bone;
                if(bone.name=="cape")cloak=bone;
                if(bone.name=="hem")hem=bone;
                if(bone.name=="helmet")helm=bone;
            }
            positions=new Vector3[joints.Length];previous=new Quaternion[joints.Length];
            foreach(var r in root.GetComponentsInChildren<MeshRenderer>(true))
                if(!r.transform.IsChildOf(skin.transform) && (!warning || !r.transform.IsChildOf(warning)))r.enabled=false;
            if(blade)
                foreach(var j in joints)if(j.name=="BladeTip"){blade.transform.SetParent(j,false);blade.transform.localPosition=Vector3.zero;blade.Clear();break;}
            SamplePose(0,0,0);
            PrepareGait();
        }
        public void SamplePose(float dt,float speed,float phase)
        {
            if(!skin)return;
            // Remove the prior frame's additive pose before recording a crossfade.
            if(hasOffset){
                spine.rotation=baseSpine;
                if(helm)helm.localRotation=baseHelm;
                if(cloak)cloak.localRotation=baseCape;
                if(hem)hem.localRotation=baseHem;
            }
            idleTime+=dt;
            blockTime=MoveTowards(blockTime,guard?1:0,dt*6);
            int first=0,last=60;
            float t=Repeat(idleTime*.5f,1);
            if(stun>0){
                first=beast?169:146;last=first+10;t=1-stun/(beast?.17f:.22f);
            }else if(rushing && swing>0){
                if(phase<Contact){first=0;last=60;t=Repeat(idleTime*.5f,1);}
                else {first=61;last=85;t=Repeat(stride/(2*PI),1);}
            }else if(hunt!=null && hunt.down>0){
                first=169;last=179;t=.5f;
            }else if(swing>0){
                float contact=Contact;
                float key=beast?(slam?26f/50:16f/31):chain==3?8f/18:5f/12;
                t=BeastBrain.Sample(phase,contact,key,beast&&slam);
                if(beast){first=slam?118:86;last=slam?168:117;}
                else{first=chain==3?106:chain==2?93:80;last=first+(chain==3?18:12);}
            }else if(dodge>0){
                first=135;last=145;
                float progress=Clamp01(1-dodge/.32f);
                t=progress*(1.45f-.45f*progress);
            }
            else if(guard){first=125;last=134;t=blockTime;}
            else if(beast&&speed>.01f){first=61;last=85;t=Repeat(stride/(2*PI),1);}
            if(first!=lastStart)
            {
                fadeSeconds=stun>0?.045f:dodge>0?.064f:swing>0?.078f:guard?.09f:.145f;
                transition=lastStart<0?0:1;lastStart=first;
                for(int i=0;i<joints.Length;i++){previous[i]=joints[i].localRotation;positions[i]=joints[i].localPosition;}
            }
            motion.SampleAnimation(skin,Lerp(first,last,t)*motion.length/(beast?179:156));
            if(FollowUp && swing>0 && rightFist && leftFist){
                // Both claw bones use parallel rest axes. Reflect rotation about the sagittal plane.
                Quaternion Mirror(Quaternion q)=>new Quaternion(q.x,-q.y,-q.z,q.w);
                var rightPose=rightFist.localRotation;
                rightFist.localRotation=Mirror(leftFist.localRotation);
                leftFist.localRotation=Mirror(rightPose);
            }
            if(!beast)TravelPose(dt);
            transition=Max(0,transition-dt/fadeSeconds);
            float weight=SmoothStep(0,1,transition);
            if(transition>0)
            for(int i=0;i<joints.Length;i++)
            {
                var j=joints[i];
                j.localRotation=Quaternion.Slerp(j.localRotation,previous[i],weight);
                j.localPosition=Vector3.Lerp(j.localPosition,positions[i],weight);
            }
            SecondaryMotion(dt,speed);
            AttackPose(phase);
        }
    }
}
