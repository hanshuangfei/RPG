using UnityEngine;
using static UnityEngine.Mathf;
public partial class Duel
{
    readonly ArenaGrid grid=new();
    int mode,waypoint,limit=ArenaGrid.Count;
    bool map,paused;
    float repath;
    Texture2D chart;
    static Vector3 Point(int i)=>new(ArenaGrid.X(i),0,ArenaGrid.Z(i));
    static bool Corridor(Vector3 p,Vector3 q,float radius)
    {
        Vector3 d=q-p;
        var pillars=ArenaGrid.Pillars;
        for(int k=0;k<pillars.Length;k+=2)
        {
            Vector3 delta=new Vector3(pillars[k],0,pillars[k+1])*.5f-p;
            if((delta-d*Clamp01(Vector3.Dot(delta,d)/Max(.00001f,d.sqrMagnitude))).sqrMagnitude<radius*radius)return false;
        }
        return true;
    }
    void Plan()
    {
        var p=b.root.position;var q=a.root.position;
        if(mode==2)grid.Reset();
        else grid.Search(grid.Nearest(p.x,p.z),grid.Nearest(q.x,q.z),mode==0,limit);
        waypoint=0;repath=.25f;
        if(!map)return;
        if(!chart)chart=new Texture2D(ArenaGrid.N,ArenaGrid.N,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};
        Color floor=C("233549"),wall=C("71667A"),seen=C("327D86"),route=C("FFCA62");
        for(int i=0;i<ArenaGrid.Count;i++)
            chart.SetPixel(i%ArenaGrid.N,i/ArenaGrid.N,grid.closed[i]?seen:grid.free[i]?floor:wall);
        foreach(int i in grid.path)chart.SetPixel(i%ArenaGrid.N,i/ArenaGrid.N,route);
        chart.Apply(false);
    }
    Vector3 Navigate(float dt,Vector3 f,float dist,Vector3 side)
    {
        if((repath-=dt)<=0)Plan();
        var p=b.root.position;
        if(mode!=2 && !Corridor(p,a.root.position,1.519f))
        {
            while(waypoint<grid.path.Count && (Point(grid.path[waypoint])-p).sqrMagnitude<.025f)waypoint++;
            if(waypoint+1<grid.path.Count && Corridor(p,Point(grid.path[waypoint+1]),1.53f))waypoint++;
            if(waypoint<grid.path.Count)
            {
                var dir=(Point(grid.path[waypoint])-p).normalized;
                if(b.Ready)b.root.forward=dir;
                return dir*.69f;
            }
        }
        return dist>2.1f?-f*.69f:side*Sin(clock*2)*.48f;
    }
    void Pillars()
    {
        var obelisk=Resources.Load<GameObject>("Meridian/Obelisk");
        var points=ArenaGrid.Pillars;
        for(int k=0;k<points.Length;k+=2)
        {
            var t=Node("Obsidian shrine",transform,new(points[k]*.5f,0,points[k+1]*.5f));
            if(builtCourt && obelisk)
            {
                var baseRing=Shape(t,gold,new(0,.031f,0),new(1.79f,.019f,1.79f),PrimitiveType.Cylinder);
                var tower=SetPiece(obelisk,t);
                columns[k/2]=new[]{tower.GetComponentInChildren<MeshRenderer>(),baseRing.GetComponent<MeshRenderer>()};
                continue;
            }
            Shape(t,basalt,new(0,.65f,0),new(1.64f,.65f,1.64f),PrimitiveType.Cylinder);
            for(int i=0;i<3;i++)
                Shape(t,i==1?ember:gold,new(0,.15f+i*.54f,0),new(1.71f,.038f,1.71f),PrimitiveType.Cylinder);
            Facet(t,ash,new(0,1.28f,0),.83f,.42f,.48f,8);
            Facet(t,"FFDB76",new(0,1.76f,0),.26f,0,.54f,6);
            columns[k/2]=t.GetComponentsInChildren<Renderer>();
        }
    }
}
