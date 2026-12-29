using UnityEngine;
using static UnityEngine.Mathf;
public partial class Duel
{
    static readonly System.Collections.Generic.Dictionary<(float,int),Mesh> forms=new();
    static Transform Facet(Transform parent,string tint,Vector3 at,float bottom,float top,float height,int sides=6)
    {
        float ratio=top/bottom;
        if(!forms.TryGetValue((ratio,sides),out var mesh)||!mesh)
        {
            var v=new System.Collections.Generic.List<Vector3>();
            Vector3 Ring(int i)=>new(Sin(i*2*PI/sides),0,Cos(i*2*PI/sides));
            for(int i=0;i<sides;i++)
            {
                var l=Ring(i);var r=Ring(i+1);
                var u=l*ratio+Vector3.up;var w=r*ratio+Vector3.up;
                v.AddRange(new[]{l,r,u,Vector3.zero,r,l});
                if(top>0)v.AddRange(new[]{u,r,w,Vector3.up,u,w});
            }
            int[] indices=new int[v.Count];for(int i=0;i<v.Count;i++)indices[i]=i;
            mesh=new Mesh{name="Cut stone"};mesh.SetVertices(v);mesh.triangles=indices;mesh.RecalculateNormals();
            forms[(ratio,sides)]=mesh;
        }
        var t=Shape(parent,tint,at,new(bottom,height,bottom));
        t.GetComponent<MeshFilter>().sharedMesh=mesh;
        return t;
    }
    void Landscape()
    {
        Pillars();
        if(builtCourt)return;
        for(int i=0;i<48;i++)
        {
            var t=Node("Ridge",transform,Vector3.zero);
            t.localEulerAngles=new(0,i*7.5f,0);
            Facet(t,i%2==0?"464361":"605775",new(0,-3,23+i%4),4,0,8+i*13%11,5);
            if(i%3==0)continue;
            float h=2+i*7%5;
            for(int j=0;j<3;j++)
                Facet(t,j==2?"32535B":"23394A",new(0,h*j*.21f,15+i%3),1.55f-j*.27f,0,h*.76f,7);
        }
        for(int i=0;i<12;i++)
        {
            var t=Node("Sun seal",transform,Vector3.zero);
            t.localEulerAngles=new(0,30*i,0);
            Shape(t,"B39777",new(0,.012f,3.25f),new(.34f,.012f,.34f)).localEulerAngles=new(0,45,0);
            Shape(t,"B39777",new(0,.012f,2.1f),new(.045f,.012f,1.6f));
        }
        StaticBatchingUtility.Combine(gameObject);
    }
    partial class Fighter
    {
        void Spines()
        {
            for(int s=-1;s<=1;s+=2)
            {
                Facet(body,"FFDB76",new(s*.9f,1.49f,.36f),.13f,0,.46f).localEulerAngles=new(-26,0,s*24);
                for(int j=0;j<3;j++)
                {
                    var t=Facet(body,ash,new(s*(.62f+j*.22f),.59f,-.24f),.31f,0,.99f-j*.12f,5);
                    t.localEulerAngles=new(-30,0,-s*(14+j*18));
                    Shape(body,ember,new(s*.4f,.09f-j*.16f,.5f),new(.39f,.057f,.13f)).localEulerAngles=new(0,s*32,s*28);
                }
            }
        }
    }
}
