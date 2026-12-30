using UnityEngine;
using static UnityEngine.Mathf;

public partial class Duel
{
    sealed class Trial
    {
        public readonly string model,title,tip;
        public readonly int health;
        public readonly Color accent,rock,plate,haze;
        public Trial(string model,string title,string tip,int health,string accent,string rock,string plate,string haze)
        {
            this.model=model;this.title=title;this.tip=tip;this.health=health;
            this.accent=C(accent);this.rock=C(rock);this.plate=C(plate);this.haze=C(haze);
        }
    }
    static readonly Trial[] trials={
        new("Thornhart","翠林角兽","横闪避开冲撞，破坏双角可阻止冲撞",240,"59ECA9","173731","418864","9FC7B0"),
        new("RimeEye","霜晶独眼","砸地后胸核暴露，按 5 瞄准胸核",340,"74DFFF","14234A","4778BE","A6C9EB"),
        new("SolarRoc","日轮金翅","半血后攻击加快，破坏腿部可击倒",HuntRules.Health,"FF8656","311A32","A03334","E8A17D")
    };
    int stage;
    float clearTime;
    const float Intermission=TrialRules.Delay;
    bool LastTrial=>stage==trials.Length-1;
    Trial Current=>trials[stage];
    string ResultText=>a.hp<=0?"战败":LastTrial?"三关通关":"狩猎成功";
    string ResultKeys=>a.hp<=0?"R   重试本关":LastTrial?"Enter   从第一关再战    ·    R   重试本关":
        $"下一关   {trials[stage+1].title}    ·    {CeilToInt(Max(0,Intermission-clearTime))} 秒    ·    Enter  继续";

    void FinishTrial()
    {
        clearTime+=Time.unscaledDeltaTime;
        bool confirm=Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.KeypadEnter);
        int next=TrialRules.Next(stage,trials.Length,a.hp>0,clearTime,confirm,Input.GetKeyDown(KeyCode.R));
        if(next<0)return;
        stage=next;
        Restart();
    }
    void TrialLighting()
    {
        RenderSettings.fogColor=Current.haze;
        if(eveningSky)eveningSky.SetColor("_Horizon",Current.haze);
        if(RenderSettings.sun)RenderSettings.sun.color=stage==0?C("FFEECD"):stage==1?C("D3ECFF"):C("FFCB91");
        RenderSettings.ambientSkyColor=Color.Lerp(C("C5D2E8"),Current.haze,.37f);
    }
    partial class Fighter
    {
        public int tier;
        public bool Enraged=>beast && tier==2 && hp<=trials[2].health/2;
        SkinnedMeshRenderer guardian;
        MaterialPropertyBlock pulse;
        float flash;
        static readonly int ChargeID=Shader.PropertyToID("_Charge"),FlashID=Shader.PropertyToID("_Flash"),BurnID=Shader.PropertyToID("_Burn");
        public void HitLight()=>flash=.13f;
        public void UpdateLight(float dt,float elapsed)
        {
            if(!guardian)return;
            float windup=Windup;
            pulse.SetFloat(ChargeID,windup*windup);
            pulse.SetFloat(FlashID,flash/.13f);
            pulse.SetFloat(BurnID,hp<=0?SmoothStep(0,1,InverseLerp(.18f,1.8f,elapsed)):0);
            guardian.SetPropertyBlock(pulse);
            flash=Max(0,flash-dt);
        }
        void GuardianSkin(SkinnedMeshRenderer mesh)
        {
            var shader=Resources.Load<Shader>("Meridian/Guardian");
            if(!shader||!shader.isSupported){ApplySurfaces(mesh);return;}
            var trial=trials[tier];
            var slots=mesh.sharedMaterials;
            for(int i=0;i<slots.Length;i++){
                var source=slots[i];
                if(!source)continue;
                if(!finishes.TryGetValue(source,out var mat)||!mat){
                    string id=source.name;
                    string path="Forged/"+(id is "Brass" or "Armor" or "Ivory"?"Steel":"Basalt");
                    mat=new Material(shader){name=id};
                    mat.color=id switch{
                        "Rock"=>trial.rock,"Slate"=>trial.plate,"Fire"=>Color.Lerp(trial.accent,Color.white,.65f),
                        "Lava"=>trial.accent,_=>source.color};
                    mat.SetColor("_Accent",trial.accent);
                    mat.SetFloat("_Glow",id is "Fire" or "Lava"?1:0);
                    mat.mainTexture=Resources.Load<Texture2D>(path+"Color");
                    mat.SetTexture("_BumpMap",Resources.Load<Texture2D>(path+"Normal"));
                    mat.SetTexture("_MetallicGlossMap",Resources.Load<Texture2D>(path+"Mask"));
                    finishes[source]=mat;
                }
                slots[i]=mat;
            }
            mesh.sharedMaterials=slots;
            guardian=mesh;pulse=new MaterialPropertyBlock();
        }
    }
}
