using UnityEngine;
using static UnityEngine.Mathf;

public partial class Duel
{
    Material eveningSky,swordLight;
    void DetailBlade()
    {
        if(!a.blade)return;
        var shader=Resources.Load<Shader>("Meridian/LightTrail");
        if(!shader || !shader.isSupported)return;
        if(!swordLight)swordLight=new Material(shader);
        var t=a.blade;
        t.sharedMaterial=swordLight;t.time=.145f;t.minVertexDistance=.024f;
        t.numCornerVertices=3;t.numCapVertices=3;t.alignment=LineAlignment.View;
        t.textureMode=LineTextureMode.Stretch;
        t.widthCurve=new AnimationCurve(new Keyframe(0,.22f),new Keyframe(.26f,.34f),new Keyframe(1,0));
        t.widthMultiplier=1;
        var tail=C("129DAD");tail.a=0;
        t.startColor=C("C7FFF5");t.endColor=tail;
    }
    readonly System.Collections.Generic.Dictionary<string,Material> courtMaterials=new();
    bool builtCourt;
    Transform SetPiece(GameObject prefab,Transform parent)
    {
        var instance=Instantiate(prefab,parent,false);
        foreach(var renderer in instance.GetComponentsInChildren<MeshRenderer>())
        {
            var list=renderer.sharedMaterials;
            for(int i=0;i<list.Length;i++)
            {
                if(!list[i])continue;
                string id=list[i].name;
                if(!courtMaterials.TryGetValue(id,out var material))
                {
                    bool rock=id=="BlueStone" || id=="Rain" || id=="SlateTile" || id=="Pearl" || id=="Grout";
                    var shader=rock?Resources.Load<Shader>("Meridian/Travertine"):null;
                    if(!shader || !shader.isSupported)shader=Shader.Find("Standard");
                    material=new Material(shader){name=id,color=list[i].color};
                    if(material.HasProperty("_Metallic"))
                    {
                        bool metal=id=="GoldLeaf" || id=="Bronze";
                        material.SetFloat("_Metallic",metal?.62f:.06f);
                        material.SetFloat("_Glossiness",metal?.56f:.23f);
                    }
                    if(id=="Sun" || id=="Jade")
                    {
                        material.EnableKeyword("_EMISSION");
                        material.SetColor("_EmissionColor",material.color*1.65f);
                    }
                    courtMaterials.Add(id,material);
                }
                list[i]=material;
            }
            renderer.sharedMaterials=list;
        }
        return instance.transform;
    }
    bool BuildCourt(GameObject gate)
    {
        var floor=Resources.Load<GameObject>("Meridian/MeridianCourt");
        var ridge=Resources.Load<GameObject>("Meridian/AutumnRidge");
        var leaves=Resources.Load<GameObject>("Meridian/CourtyardLeaves");
        if(!gate || !floor || !ridge || !leaves)return false;
        SetPiece(floor,transform);
        SetPiece(leaves,transform);
        SetPiece(ridge,transform);
        for(int i=0;i<4;i++)
        {
            var holder=Node("Sun gate",transform,Vector3.zero);
            holder.localRotation=Quaternion.Euler(0,i*90,0);
            var arch=Instantiate(gate,holder,false).transform;
            arch.localPosition=new Vector3(0,-.4f,16);
            arch.localRotation=Quaternion.Euler(0,180,0)*arch.localRotation;
        }
        return true;
    }
    void Evening(Light sun)
    {
        var sky=Resources.Load<Shader>("Meridian/Sky");
        if(sky && sky.isSupported)
        {
            eveningSky=new Material(sky);
            RenderSettings.skybox=eveningSky;
            cam.clearFlags=CameraClearFlags.Skybox;
        }
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor=C("B9CCE7");
        RenderSettings.ambientEquatorColor=C("9389A0");
        RenderSettings.ambientGroundColor=C("665458");
        RenderSettings.fogColor=C("E8AC86");
        RenderSettings.fogStartDistance=10;
        RenderSettings.fogEndDistance=43;
        sun.transform.rotation=Quaternion.LookRotation(new Vector3(.54f,-.49f,-.69f));
        sun.color=C("FFDBAA");sun.intensity=1.32f;sun.shadowStrength=.81f;
        sun.shadowBias=.035f;sun.shadowNormalBias=.23f;
        var fill=Node("Cool fill",transform,Vector3.zero).gameObject.AddComponent<Light>();
        fill.type=LightType.Directional;fill.intensity=.46f;fill.color=C("A5DFFF");
        fill.transform.rotation=Quaternion.Euler(29,-136,0);
        RenderSettings.sun=sun;
    }
    void OnDestroy()
    {
        if(eveningSky)Destroy(eveningSky);
        if(swordLight)Destroy(swordLight);
        foreach(var mat in courtMaterials.Values)Destroy(mat);
        if(hudFont)Destroy(hudFont);
        if(chart)Destroy(chart);
        if(seal)Destroy(seal);
        if(inkWash)Destroy(inkWash);
    }
}
