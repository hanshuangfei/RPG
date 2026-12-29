using System;
using System.Collections.Generic;

// Coordinates in half-metre units. No Unity dependency.
public sealed class ArenaGrid
{
    public const int N=37, Half=18, Count=N*N;
    public static readonly int[] Pillars={0,1, -9,-6, 9,-6, -8,9, 8,9};
    public readonly bool[] free=new bool[Count], closed=new bool[Count];
    public readonly List<int> path=new List<int>(Count);
    readonly int[] cost=new int[Count], parent=new int[Count];
    readonly List<int> open=new List<int>(Count);
    public int expanded, length;
    public static float X(int i)=>(i%N-Half)*.5f;
    public static float Z(int i)=>(i/N-Half)*.5f;
    public static bool Clear(float x,float z,float radius)
    {
        if(x*x+z*z>81.001f)return false;
        for(int k=0;k<Pillars.Length;k+=2)
        {
            float dx=x-Pillars[k]*.5f,dz=z-Pillars[k+1]*.5f;
            if(dx*dx+dz*dz<radius*radius)return false;
        }
        return true;
    }
    public ArenaGrid()
    {
        for(int i=0;i<Count;i++) free[i]=Clear(X(i),Z(i),1.68f);
    }
    public int Nearest(float x,float z)
    {
        int best=-1; float dist=float.MaxValue;
        for(int i=0;i<Count;i++)if(free[i])
        {
            float dx=X(i)-x,dz=Z(i)-z,d=dx*dx+dz*dz;
            if(d<dist){best=i;dist=d;}
        }
        return best;
    }
    static int Estimate(int i,int goal)
    {
        int x=Math.Abs(i%N-goal%N),z=Math.Abs(i/N-goal/N);
        return 10*Math.Max(x,z)+4*Math.Min(x,z);
    }
    public void Reset()
    {
        path.Clear(); open.Clear(); expanded=length=0;
        Array.Clear(closed,0,Count);
    }
    public void Search(int start,int goal,bool heuristic,int limit=Count)
    {
        Reset();
        if(start<0 || goal<0 || !free[start] || !free[goal])return;
        for(int i=0;i<Count;i++)cost[i]=int.MaxValue;
        open.Add(start); cost[start]=0; parent[start]=-1;
        while(open.Count>0 && expanded<limit)
        {
            int pick=0,min=int.MaxValue;
            for(int j=0;j<open.Count;j++)
            {
                int v=open[j],score=cost[v]+(heuristic?Estimate(v,goal):0);
                if(score<min){pick=j;min=score;}
            }
            int u=open[pick];open.RemoveAt(pick);closed[u]=true;expanded++;
            if(u==goal)
            {
                length=cost[u];
                for(int v=u;v>=0;v=parent[v])path.Add(v);
                path.Reverse();return;
            }
            for(int dz=-1;dz<=1;dz++)for(int dx=-1;dx<=1;dx++)
            {
                int x=u%N+dx,z=u/N+dz;
                if(x<0||x>=N||z<0||z>=N)continue;
                int v=z*N+x;
                if(!free[v]||closed[v])continue;
                bool diagonal=dx*dz!=0;
                if(diagonal && (!free[u+dx]||!free[u+dz*N]))continue;
                int g=cost[u]+(diagonal?14:10);
                if(g>=cost[v])continue;
                if(cost[v]==int.MaxValue)open.Add(v);
                cost[v]=g;parent[v]=u;
            }
        }
    }
}

