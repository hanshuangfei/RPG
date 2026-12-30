using UnityEngine;
using static UnityEngine.Mathf;

public partial class Duel
{
    GUIStyle label;
    Font hudFont;
    float unit;
    static readonly Color ink=C("121418"), ivory=C("F5F1E6"), aqua=C("60ECE0"), coral=C("FF805E"), sand=C("EBCB92"), muted=C("B9CBDC");
    void RectFill(float x,float y,float w,float h,Color color,float opacity=1)
    {
        if(w<=0 || h<=0)return;
        color.a=opacity;GUI.color=color;
        GUI.DrawTexture(new Rect(Round(x*unit),Round(y*unit),Round(w*unit),Max(1,Round(h*unit))),Texture2D.whiteTexture);
        GUI.color=Color.white;
    }
    void Type(float x,float y,string value,float size,Color color,TextAnchor align=TextAnchor.MiddleCenter)
    {
        label.fontSize=Max(9,RoundToInt(size*unit));
        label.alignment=align;
        float left=align==TextAnchor.MiddleLeft?0:align==TextAnchor.MiddleRight?800:400;
        Rect r=new Rect(Round((x-left)*unit),Round((y-size)*unit)+1,800*unit,2*size*unit);
        label.normal.textColor=Color.black;GUI.Label(r,value,label);
        r.y--;label.normal.textColor=color;GUI.Label(r,value,label);
    }
    float playerGhost,bossGhost,partTime;
    void Jewel(float x,float y,float r,Color c)
    {
        var matrix=GUI.matrix;
        GUIUtility.RotateAroundPivot(45,new Vector2(x*unit,y*unit));
        RectFill(x-r,y-r,2*r,2*r,ink,.95f);
        RectFill(x-r+1,y-r+1,2*r-2,2*r-2,sand);
        RectFill(x-r+2,y-r+2,2*r-4,2*r-4,ink);
        RectFill(x-r*.43f,y-r*.43f,r*.86f,r*.86f,c);
        GUI.matrix=matrix;
    }
    void OnGUI()
    {
        if(Event.current.type!=EventType.Repaint || Screen.width<1 || Screen.height<1)return;
        if(label==null)
        {
            BuildInk();
            hudFont=Font.CreateDynamicFontFromOSFont(new[]{"Microsoft YaHei","SimHei","Noto Sans CJK SC","Arial"},18);
            label=new GUIStyle(GUI.skin.label){font=hudFont,wordWrap=false,padding=new RectOffset(),clipping=TextClipping.Overflow};
        }
        unit=Min(Screen.height/810f,Screen.width/1080f);
        float w=Screen.width/unit,h=Screen.height/unit,mid=w*.5f;
        bool compact=Screen.width<1050 || Screen.height<620;
        float pad=22;
        compact|=w<1180;
        Health(mid-242,13,484,$"第 {stage+1} 关   ·   {Current.title}",b,Current.health,Current.accent);
        Health(pad,h-89,286,a.guard?"守卫  ·  格挡中":"守卫",a,100,aqua);
        string name=mode==0?"A*":mode==1?"Dijkstra":"直线追击";
        if(map && chart)
        {
            float d=compact?160:188;
            RectFill(pad,pad,d+24,d+104,ink,.88f);
            Type(pad+12,42,name,17,sand,TextAnchor.MiddleLeft);
            Type(pad+d+12,42,"北 ↑",14,muted,TextAnchor.MiddleRight);
            GUI.DrawTexture(new Rect((pad+12)*unit,61*unit,d*unit,d*unit),chart);
            void Mark(Vector3 p,Color c)
            {
                float x=pad+12+d*(.5f+p.x*2/ArenaGrid.N),y=61+d*(.5f-p.z*2/ArenaGrid.N);
                RectFill(x-6,y-6,12,12,ink);RectFill(x-4,y-4,8,8,c);
            }
            Mark(a.root.position,aqua);Mark(b.root.position,coral);
            Type(pad+12+d/2,d+80,mode==2?"直线追击":$"展开 {grid.expanded}    代价 {(grid.path.Count>0?grid.length.ToString():"—")}",15,ivory);
            Type(pad+12+d/2,d+106,"青色  已搜索     金色  路径",13,muted);
        }
        if(clock<6 || map || help)Wash(w-228,pad-5,226,46);
        if(clock<6 || map || help)
        Type(w-116,40,overview?"V  返回战斗     H  帮助":"V  俯视     H  帮助",15,sand);
        if(!ended && !paused && !help)
        {
            HuntHud(w,h);
            if(clock<6 || map)Type(mid,h-77,locked?"Tab  解除锁定    ·    环绕移动":"Tab  锁定巨兽    ·    Ctrl 慢走   Shift 疾跑",15,sand);
            if(a.riposte>0)Type(mid,h-139,$"完美闪避   左键反击   {a.riposte:F1}s",20,aqua);
            if(b.swing>0&&!b.hit && (!b.rushing || b.Windup<1))
            {
                Wash(mid-186,86,372,65);
                Type(mid,114,b.Cue,19,sand);
                RectFill(mid-110,134,220,2,ink);
                RectFill(mid-110,134,220*b.Windup,2,coral);
                Jewel(mid-110+220*b.Windup,135,4,sand);
            }
            if(clock<6 || map)Type(mid,h-47,compact?"左键 攻击    右键 格挡    空格 闪避":"WASD  移动      左键  攻击      右键  格挡      空格  闪避",16,ivory);
            else if(locked||map)Type(mid,h-46,locked?"◆  已锁定    Tab  解锁":"Tab  锁定     ·     H  帮助",14,sand);
            if(map)Type(w-pad,h-47,"N  算法    M  地图    P  暂停",15,muted,TextAnchor.MiddleRight);
        }
        if(!ended&&!paused&&!help&&!overview&&b.swing<=0&&clock<4)
            Type(mid,105,Current.tip,16,ivory);
        if(life>0)
        {
            var pt=cam.WorldToScreenPoint(impact)/unit;
            if(pt.z>0)Type(Clamp(pt.x+42,85,w-85),Clamp(h-pt.y-55-96*(.62f-life),156,h-115),(hurt?(blocked?"格挡  ":"-"):b.lastCut+"  -")+damage,29,hurt?coral:sand);
            if(hurt&&!blocked)RectFill(0,0,w,h,coral,Max(0,life-.4f)*.65f);
        }
        if(ended||paused||help)
        {
            float cy=overview&&!ended&&!help?h-80:h*.5f;
            float half=help?217:54;
            RectFill(0,0,w,h,ink,.32f);
            Wash(mid-400,cy-half-64,800,half*2+128,1);
            RectFill(mid-266,cy-half,532,half*2,ink,.78f);
            Stamp(seal,mid-24,cy-half-57,48,48,sand);
            RectFill(mid-266,cy-half,532,1,sand);
            RectFill(mid-266,cy+half,532,1,sand);
            Type(mid,cy-half+33,help?"操作指南":ended?ResultText:"已暂停",25,sand);
            if(help)
            {
                Type(mid,cy-145,"鼠标  转镜头    Tab  锁定 / 自由    Ctrl 慢走   Shift 疾跑",17,ivory);
                Type(mid,cy+124,"WASD 移动   左键 攻击   右键 格挡   空格 闪避",16,ivory);
                Type(mid,cy+164,"Esc  暂停并释放鼠标    完美闪避后左键重斩",16,muted);
                Type(mid,cy-108,"1–5  选部位    Q / E  切换    破腿后按 5 攻核",17,sand);
                Type(mid,cy-63,"滚轮  调整镜头距离      中键  重置      V  俯视",17,ivory);
                Type(mid,cy-22,"N  切换算法      M  地图      P  暂停      R  重开",17,ivory);
                Type(mid,cy+19,"暂停后使用左右方向键单步搜索，End 完成搜索",16,muted);
                Type(mid,cy+60,Application.isEditor?"编辑器分辨率请在 Game 视图选择":"F8  分辨率      F11  全屏 / 窗口",16,ivory);
                Type(mid,cy+90,$"{Screen.width} × {Screen.height}       H  关闭",16,sand);
            }
            else Type(mid,cy+22,ended?ResultKeys:"← / →  单步     End  完成     N  算法     P  继续",16,ivory);
        }
        if(Time.unscaledTime<resolutionNotice)Type(mid,h-116,Application.isEditor?"请在 Game 视图选择分辨率":$"{Screen.width} × {Screen.height}",18,sand);
    }
}
