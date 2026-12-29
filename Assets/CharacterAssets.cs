using UnityEngine;
public partial class Duel
{
    partial class Fighter
    {
        public Fighter(Transform parent,bool monster,float z,bool authoring=false)
        {
            string key=monster?"Cinderhorn":"Warden";
            var template=authoring?null:Resources.Load<GameObject>("Characters/"+key+"Art");
            if(!authoring && !template)template=Resources.Load<GameObject>("Characters/"+key);
            if(template && template.TryGetComponent<CombatRig>(out var rig) && rig.Complete(monster))
            {
                var r=Object.Instantiate(rig,parent,false);
                root=r.transform;root.localPosition=Vector3.forward*z;
                body=r.torso;arm=r.mainArm;left=r.leftHip;right=r.rightHip;
                beast=monster;hp=monster?180:100;
                head=r.helmet;shield=r.shieldArm;forearm=r.elbow;weapon=r.grip;mantle=r.cape;
                knees[0]=r.leftKnee;knees[1]=r.rightKnee;feet[0]=r.leftBoot;feet[1]=r.rightBoot;
                blade=r.swordTrail;claw=r.secondClaw;warning=r.warningRing;
                if(blade)blade.Clear();
                return;
            }
            if(!authoring)Debug.LogWarning(key+" prefab missing or incomplete. Using procedural fallback.");
            if(monster){Beast(parent,z);Spines();AnimateBeast(0,0);}
            else {Warden(parent,z);Pose(Vector3.zero,0);}
        }
        public GameObject Author()
        {
            var r=root.gameObject.AddComponent<CombatRig>();
            r.monster=beast;r.torso=body;r.mainArm=arm;r.leftHip=left;r.rightHip=right;
            r.helmet=head;r.shieldArm=shield;r.elbow=forearm;r.grip=weapon;r.cape=mantle;
            r.leftKnee=knees[0];r.rightKnee=knees[1];r.leftBoot=feet[0];r.rightBoot=feet[1];
            r.swordTrail=blade;r.secondClaw=claw;r.warningRing=warning;
            if(!r.Complete(beast))throw new System.InvalidOperationException("Incomplete combat rig");
            return root.gameObject;
        }
    }
#if UNITY_EDITOR
    public static GameObject CreateCharacterAsset(Transform staging,bool boss)
    {
        if(!palette.TryGetValue("FFDB76",out var glow)||!glow)PrepareGlow();
        return new Fighter(staging,boss,0,true).Author();
    }
#endif
}

