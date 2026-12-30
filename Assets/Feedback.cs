using UnityEngine;
using static UnityEngine.Mathf;
public partial class Duel
{
    float freeze,shake,life;
    int damage;
    bool hurt,blocked;
    Vector3 impact;
    readonly Transform[] sparks=new Transform[16];
    readonly Vector3[] velocity=new Vector3[16];
    AudioSource sound;
    AudioClip thud,clang;
    AudioClip HitSound(bool metal)
    {
        var clip=AudioClip.Create("Impact",10584,1,44100,false);
        var data=new float[clip.samples];var rng=new System.Random(15);
        for(int i=0;i<data.Length;i++)
        {
            float t=i/44100f;
            data[i]=.5f*Sin(2*PI*(metal?1200*t:62*t+1-Exp(-94*t)))*Exp(-22*t)
                +.44f*((float)rng.NextDouble()*2-1)*Exp(-58*t);
        }
        clip.SetData(data,0);return clip;
    }
    void Effects()
    {
        sound=gameObject.AddComponent<AudioSource>();thud=HitSound(false);clang=HitSound(true);
        for(int i=0;i<sparks.Length;i++)
        {
            sparks[i]=Shape(transform,i%3==0?ember:"FFDB76",Vector3.zero,Vector3.zero);
            sparks[i].gameObject.SetActive(false);
        }
    }
    void Strike(Fighter target,int lost)
    {
        if(target==b)b.HitLight();
        damage=lost;hurt=target==a;blocked=target.guard;
        life=.62f;freeze=blocked?.028f:lost>=25?.085f:.052f;shake=freeze*1.6f;
        impact=target.root.position+Vector3.up*1.36f+(hurt?1:-1)*a.root.forward*.46f;
        if(!hurt){impact=b.point;if(b.fracture){freeze=.11f;shake=.15f;}}
        sound.pitch=lost>=25?.73f:1;sound.PlayOneShot(blocked?clang:thud,.68f);
        for(int i=0;i<sparks.Length;i++)
        {
            sparks[i].gameObject.SetActive(true);
            velocity[i]=Random.onUnitSphere*Random.Range(2f,6f)+Vector3.up*2;
            sparks[i].forward=velocity[i];
        }
    }
    void LateUpdate()
    {
        Follow(false);
        if(!paused&&!help)
        {
            partTime=Max(0,partTime-Time.unscaledDeltaTime);
            float fade=1-Exp(-4*Time.unscaledDeltaTime);
            if(life<.43f || hurt)bossGhost=Lerp(bossGhost,b.hp,fade);
            if(life<.43f || !hurt)playerGhost=Lerp(playerGhost,a.hp,fade);
        }
        if(paused || help)return;
        float dt=Time.unscaledDeltaTime;
        b.UpdateLight(dt,clearTime);
        life-=dt;shake=Max(0,shake-dt*.64f);
        if(!overview && !ended && shake>0)cam.transform.localRotation*=Quaternion.Euler(Sin(Time.unscaledTime*110)*shake*8,0,0);
        for(int i=0;i<sparks.Length;i++)
        {
            if(!sparks[i].gameObject.activeSelf)continue;
            float t=.62f-life;
            if(t>.29f){sparks[i].gameObject.SetActive(false);continue;}
            sparks[i].position=impact+velocity[i]*t-Vector3.up*(9*t*t);
            sparks[i].localScale=new Vector3(.038f,.038f,.27f)*(1-t/.29f);
        }
    }
}
