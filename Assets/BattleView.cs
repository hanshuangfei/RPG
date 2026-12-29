using UnityEngine;
using static UnityEngine.Mathf;

public partial class Duel
{
    float yaw, yawSpeed, zoom, distanceBack, height, pitch;
    bool overview, help;
    readonly Renderer[][] columns=new Renderer[ArenaGrid.Pillars.Length/2][];
    readonly bool[] cutaway=new bool[ArenaGrid.Pillars.Length/2];
    readonly int[] widths={1280,1600,1920,2560};
    float resolutionNotice;

    void ViewKeys()
    {
        if(Input.GetKeyDown(KeyCode.V)) overview=!overview;
        if(Input.GetKeyDown(KeyCode.H)) help=!help;
        if(!overview)zoom=Clamp(zoom-Input.mouseScrollDelta.y*.42f,-.85f,1.9f);
        if(Input.GetMouseButtonDown(2))zoom=0;
        if(Input.GetKeyDown(KeyCode.F8))
        {
            if(!Application.isEditor)
            {
                int next=1280;
                foreach(int width in widths)
                    if(width>Screen.width && width<=Display.main.systemWidth && width*9/16<=Display.main.systemHeight)
                    {next=width;break;}
                Screen.SetResolution(next,next*9/16,Screen.fullScreenMode);
            }
            resolutionNotice=Time.unscaledTime+2.5f;
        }
        if(Input.GetKeyDown(KeyCode.F11)&&!Application.isEditor)
        {
            if(Screen.fullScreen)Screen.SetResolution(Min(1600,Display.main.systemWidth*4/5),Min(900,Display.main.systemHeight*4/5),FullScreenMode.Windowed);
            else Screen.SetResolution(Display.main.systemWidth,Display.main.systemHeight,FullScreenMode.FullScreenWindow);
            resolutionNotice=Time.unscaledTime+2.5f;
        }
    }
    void Follow(bool snap)
    {
        Vector3 player=a.root.position,enemy=b.root.position;
        player.y=enemy.y=0;
        Vector3 gap=enemy-player;
        float dt=Min(.05f,Time.unscaledDeltaTime);
        float target=Atan2(gap.x,gap.z)*Rad2Deg;
        float blend=snap?1:1-Exp(-10*dt);
        if(snap){yaw=target;yawSpeed=0;}
        else if(locked)yaw=SmoothDampAngle(yaw,target,ref yawSpeed,.095f,420,dt);
        followWeight=snap?(locked?1:0):Lerp(followWeight,locked?1:0,blend);
        var rot=Quaternion.Euler(0,yaw,0);
        float range=InverseLerp(2,10,gap.magnitude);
        distanceBack=Lerp(distanceBack,4.65f+range*.85f+zoom,blend);
        var pos=player+rot*new Vector3(.86f,0,-distanceBack);
        float edge=SmoothStep(0,1,InverseLerp(10,14,pos.magnitude));
        height=Lerp(height,3.35f+.4f*range+edge*2.8f+zoom*.36f,blend);
        pos.y=height;
        var focus=Vector3.Lerp(player,enemy,Min(.5f,3.2f/Max(.1f,gap.magnitude)));
        var forward=focus-pos;
        float bottom=Atan2(height,distanceBack)*Rad2Deg;
        float top=Atan2(height-3.2f,Max(1,distanceBack+gap.magnitude))*Rad2Deg;
        pitch=Lerp(pitch,(bottom+top)*.5f,blend);
        // Keep free orbit independent of the enemy, even at the arena edge.
        var orbit=Quaternion.Euler(freePitch,yaw,0);
        var pivot=player+Vector3.up*1.42f+rot*Vector3.right*.48f;
        var orbitPos=pivot-orbit*Vector3.forward*(4.55f+zoom);
        float rim=SmoothStep(0,1,InverseLerp(9.8f,13.3f,orbitPos.magnitude));
        orbitPos.y+=rim*2.6f;
        var freeLook=Quaternion.LookRotation(pivot-orbitPos);
        var lockLook=Quaternion.Euler(pitch,Atan2(forward.x,forward.z)*Rad2Deg,0);
        pos=Vector3.Lerp(orbitPos,pos,followWeight);
        cam.orthographic=overview;
        if(overview)
        {
            cam.orthographicSize=Max(12.5f,10.8f/cam.aspect);
            cam.transform.SetPositionAndRotation(new Vector3(0,24,0),Quaternion.Euler(90,0,0));
        }
        else
        {
            cam.fieldOfView=Clamp(Lerp(60,Max(56+range*3,bottom-top+19),followWeight)+Max(0,1.35f-cam.aspect)*16,56,82);
            cam.transform.SetPositionAndRotation(pos,Quaternion.Slerp(freeLook,lockLook,followWeight));
        }
        for(int i=0;i<columns.Length;i++)
        {
            var c=columns[i][1].transform.parent.position;
            float radius=cutaway[i]?1.32f:1.04f;
            bool hide=!overview && (Blocks(pos,player,c,radius)||Blocks(pos,enemy,c,radius));
            if(hide==cutaway[i])continue;
            cutaway[i]=hide;
            // Leave a visible base so the obstacle still reads as solid.
            for(int j=2;j<columns[i].Length;j++)columns[i][j].forceRenderingOff=hide;
            columns[i][0].forceRenderingOff=hide;
        }
    }
    static bool Blocks(Vector3 eye,Vector3 foot,Vector3 pillar,float radius)
    {
        var ray=foot-eye;ray.y=0;
        float t=Clamp01(Vector3.Dot(pillar-eye,ray)/Max(.001f,ray.sqrMagnitude));
        var p=eye+ray*t;p.y=0;
        return (p-pillar).sqrMagnitude<radius*radius && Lerp(eye.y,.55f,t)<2.45f;
    }
}
