using UnityEngine;
using static UnityEngine.Mathf;

public partial class Duel
{
    partial class Fighter
    {
        static readonly System.Collections.Generic.Dictionary<Material,Material> finishes=new();
        static void ApplySurfaces(SkinnedMeshRenderer mesh)
        {
            var materials=mesh.sharedMaterials;
            for(int i=0;i<materials.Length;i++){
                var source=materials[i];
                if(!source)continue;
                string family=source.name switch {
                    "Armor" or "Ivory" or "Brass"=>"Steel",
                    "Silk"=>"Brocade",
                    "Rock" or "Slate"=>"Basalt", _=>null};
                if(family==null)continue;
                if(!finishes.TryGetValue(source,out var mat)||!mat){
                    string path="Forged/"+family;
                    mat=new Material(source);
                    mat.mainTexture=Resources.Load<Texture2D>(path+"Color");
                    mat.SetTexture("_BumpMap",Resources.Load<Texture2D>(path+"Normal"));
                    var mask=Resources.Load<Texture2D>(path+"Mask");
                    mat.SetTexture("_MetallicGlossMap",mask);
                    mat.SetTexture("_OcclusionMap",mask);
                    mat.SetFloat("_GlossMapScale",1);
                    mat.SetFloat("_BumpScale",family=="Steel"?.42f:.65f);
                    mat.EnableKeyword("_METALLICGLOSSMAP");
                    mat.EnableKeyword("_NORMALMAP");
                    finishes[source]=mat;
                }
                materials[i]=mat;
            }
            mesh.sharedMaterials=materials;
        }

        Transform cloak,hem,helm;
        Quaternion baseSpine,baseCape,baseHem,baseHelm;
        bool hasOffset;
        Vector3 previousFacing,previousPoint,priorSpeed;
        Vector2 upper,lower,upperVelocity,lowerVelocity;
        float turn,gaitBlend;
        static void Spring(ref Vector2 angle,ref Vector2 rate,Vector2 target,float frequency,float h)
        {
            rate+=((target-angle)*(frequency*frequency)-rate*(1.48f*frequency))*h;
            angle+=rate*h;
        }
        void SecondaryMotion(float dt,float speed)
        {
            if(!spine)return;
            baseSpine=spine.rotation;
            if(helm)baseHelm=helm.localRotation;
            if(cloak)baseCape=cloak.localRotation;
            if(hem)baseHem=hem.localRotation;
            var displacement=root.position-previousPoint;
            bool resetMotion=!hasOffset||dt>.15f||displacement.sqrMagnitude>4;
            hasOffset=true;
            float yaw=resetMotion?0:Vector3.SignedAngle(previousFacing,root.forward,Vector3.up)/Max(dt,.001f);
            previousFacing=root.forward;previousPoint=root.position;
            if(resetMotion){
                priorSpeed=Vector3.zero;
                upper=lower=upperVelocity=lowerVelocity=Vector2.zero;
                turn=gaitBlend=0;
                return;
            }
            if(dt<=0)return;
            var v=displacement/dt;
            var accel=root.InverseTransformDirection((v-priorSpeed)/dt);
            priorSpeed=v;
            turn=Lerp(turn,Clamp(yaw/510,-1,1),1-Exp(-13*dt));
            gaitBlend=Lerp(gaitBlend,Ready&&!guard?Clamp01(speed):0,1-Exp(-14*dt));
            float breath=Sin(idleTime*PI)*(1-gaitBlend);
            float bank=turn*6*gaitBlend+Sin(stride)*2*gaitBlend;
            var roll=Quaternion.AngleAxis(-bank,root.forward);
            spine.rotation=roll*Quaternion.AngleAxis(breath*(beast?1.6f:.95f),root.right)*spine.rotation;
            if(helm)helm.rotation=Quaternion.AngleAxis(turn*9,root.up)*Quaternion.Slerp(Quaternion.identity,Quaternion.Inverse(roll),.7f)*helm.rotation;
            if(!cloak||!hem)return;
            // Damped angular springs. The hem follows the moving upper panel.
            float drag=Clamp(Vector3.Dot(v,root.forward),0,9);
            var target=new Vector2(Clamp(drag*1.25f+accel.z*.09f,-4,15),Clamp(-turn*15-accel.x*.13f,-21,21));
            int steps=CeilToInt(dt*120);
            for(int i=0;i<steps;i++){
                Spring(ref upper,ref upperVelocity,target,17,dt/steps);
                Spring(ref lower,ref lowerVelocity,upper*.85f+new Vector2(Sin(idleTime*9)*drag*.55f,-turn*6),11,dt/steps);
            }
            cloak.rotation=Quaternion.AngleAxis(upper.y,root.forward)*Quaternion.AngleAxis(upper.x,root.right)*cloak.rotation;
            hem.rotation=Quaternion.AngleAxis(lower.y,root.forward)*Quaternion.AngleAxis(lower.x,root.right)*hem.rotation;
        }
    }
}
