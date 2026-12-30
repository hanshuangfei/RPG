using UnityEngine;
using static UnityEngine.Mathf;
public partial class Duel
{
    Texture2D inkWash,seal;
    void BuildInk()
    {
        // Generate the brush and the eight-petal seal once. GUI tints both masks.
        Texture2D Mask(int w,int h,System.Func<float,float,float> alpha){
            var tex=new Texture2D(w,h,TextureFormat.RGBA32,true){wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear};
            var pixels=new Color32[w*h];
            for(int j=0;j<h;j++)for(int i=0;i<w;i++)
                pixels[j*w+i]=new Color(1,1,1,Clamp01(alpha((i+.5f)/w*2-1,(j+.5f)/h*2-1)));
            tex.SetPixels32(pixels);tex.Apply(true,true);return tex;
        }
        inkWash=Mask(512,80,(x,y)=>{
            float grit=PerlinNoise(x*9+15,y*37+50);
            float edge=Abs(x)+.14f*y*y+.23f*grit;
            return (1-SmoothStep(0,1,InverseLerp(.67f,1.12f,edge)))*(1-Pow(Abs(y),2.2f))*(.83f+.17f*grit);
        });
        seal=Mask(192,192,(x,y)=>{
            float r=Sqrt(x*x+y*y),theta=Atan2(y,x);
            float petal=Pow(Abs(Cos(4*theta)),3);
            float leaf=Abs(r-.24f-.39f*petal);
            float ring=Min(Abs(r-.79f),Abs(r-.87f));
            float line=Min(ring,Min(leaf,Abs(r-.15f)));
            return Max(1-SmoothStep(0,1,InverseLerp(.011f,.029f,line)),r<.08f||r>.9f&&r<.98f&&Cos(8*theta)>.96f?1:0);
        });
    }
    void Stamp(Texture2D tex,float x,float y,float width,float height,Color c,float opacity=1)
    {
        c.a=opacity;GUI.color=c;
        GUI.DrawTexture(new Rect(x*unit,y*unit,width*unit,height*unit),tex);
        GUI.color=Color.white;
    }
    void Wash(float x,float y,float w,float h,float opacity=.9f)=>Stamp(inkWash,x,y,w,h,ink,opacity);
    void Health(float x,float y,float width,string title,Fighter actor,int max,Color accent)
    {
        bool boss=actor==b;
        float bar=y+35, start=x+(boss?20:58),span=width-(boss?40:67);
        float fill=span*actor.hp/max, ghost=span*(boss?bossGhost:playerGhost)/max;
        Wash(x-46,y-11,width+92,83);
        if(boss){
            float mid=x+width*.5f;
            Type(mid,y+15,title,21,ivory);
            for(int side=-1;side<=1;side+=2){
                float end=mid+side*100;
                RectFill(side<0?start:end,y+15,span*.5f-100,1,sand,.72f);
                Stamp(seal,end-9,y+6,18,18,sand);
            }
            Type(mid,bar+25,actor.hp+"   /   "+max,14,ivory);
            Jewel(start-4,bar+4,6,sand);Jewel(start+span+4,bar+4,6,sand);
        }else{
            Stamp(seal,x-3,y+4,57,57,a.riposte>0?aqua:sand);
            Type(start,y+18,title,16,ivory,TextAnchor.MiddleLeft);
            Type(start+span,y+18,actor.hp+" / "+max,15,ivory,TextAnchor.MiddleRight);
            RectFill(start,bar+15,span,4,ink);
            RectFill(start,bar+15,span*Clamp01(1-a.recovery/1.05f),4,sand);
        }
        RectFill(start-1,bar-2,span+2,12,sand,.84f);
        RectFill(start,bar-1,span,10,ink);
        RectFill(start,bar,ghost,8,sand,.84f);
        RectFill(start,bar,fill,8,Color.Lerp(ink,accent,.67f));
        RectFill(start,bar,fill,5,accent);
        RectFill(start,bar,fill,1,ivory,.67f);
        if(fill>1)RectFill(start+fill-1,bar-1,1,10,ivory);
    }
}
