using UnityEngine;
using static UnityEngine.Mathf;

public partial class Duel
{
    // Each section specifies height, half width, half depth and forward offset.
    static readonly System.Collections.Generic.Dictionary<string,Mesh> profiles=new();
    static Transform Sculpt(Transform parent,string name,string color,Vector3 pos,params Vector4[] sections)
    {
        if(!profiles.TryGetValue(name,out var mesh)||!mesh)
        {
            const int n=12;
            var vertices=new Vector3[sections.Length*n+2];
            var triangles=new int[sections.Length*n*6];
            int k=0,end=(sections.Length-1)*n;
            vertices[end+n]=new(0,sections[0].x,sections[0].w);
            vertices[end+n+1]=new(0,sections[sections.Length-1].x,sections[sections.Length-1].w);
            for(int j=0;j<sections.Length;j++)
            {
                var p=sections[j];
                for(int i=0;i<n;i++)
                {
                    float angle=i*2*PI/n;
                    int a=j*n+i,b=j*n+(i+1)%n;
                    vertices[a]=new(Sin(angle)*p.y,p.x,Cos(angle)*p.z+p.w);
                    if(j==0)
                    {
                        triangles[k++]=end+n;triangles[k++]=b;triangles[k++]=a;
                        triangles[k++]=end+n+1;triangles[k++]=a+end;triangles[k++]=b+end;
                    }
                    else
                    {
                        triangles[k++]=a-n;triangles[k++]=b-n;triangles[k++]=a;
                        triangles[k++]=a;triangles[k++]=b-n;triangles[k++]=b;
                    }
                }
            }
            mesh=new Mesh{name=name,vertices=vertices,triangles=triangles};
            mesh.RecalculateNormals();mesh.RecalculateBounds();profiles[name]=mesh;
        }
        var t=Shape(parent,color,pos,Vector3.one);
        t.name=name;t.GetComponent<MeshFilter>().sharedMesh=mesh;
        return t;
    }
    partial class Fighter
    {
        Transform head,shield,forearm,weapon,mantle;
        readonly Transform[] knees=new Transform[2],feet=new Transform[2];
        public TrailRenderer blade;
        float gait,brace;
        const string blue="425E7C",cloth="087581",trim="E6B568";
        void Warden(Transform parent,float z)
        {
            root=Node("Warden",parent,new(0,0,z));
            body=Node("Spine",root,Vector3.up*.96f);
            Sculpt(body,"Cuirass",blue,Vector3.zero,new(-.12f,.23f,.17f,0),new(.09f,.18f,.14f,0),new(.36f,.29f,.205f,.025f),new(.49f,.285f,.17f,0),new(.54f,.14f,.13f,0));
            Sculpt(body,"Belt",iron,Vector3.zero,new(-.04f,.24f,.185f,0),new(.05f,.214f,.169f,0));
            Sculpt(body,"Gorget",trim,Vector3.zero,new(.48f,.26f,.19f,0),new(.55f,.23f,.17f,0),new(.59f,.16f,.14f,0));
            head=Node("Helm",body,new(0,.56f,.02f));
            Sculpt(head,"Sallet",blue,Vector3.zero,new(0,.125f,.145f,.04f),new(.12f,.183f,.2f,.02f),new(.24f,.177f,.19f,0),new(.32f,.125f,.15f,0),new(.36f,.04f,.09f,0));
            Sculpt(head,"Visor",iron,Vector3.zero,new(.13f,.19f,.225f,.015f),new(.195f,.194f,.23f,.015f));
            Sculpt(head,"Crown",trim,Vector3.zero,new(.195f,.2f,.24f,.01f),new(.224f,.19f,.216f,.01f));
            Sculpt(head,"Plume",cloth,Vector3.zero,new(.32f,.042f,.075f,0),new(.44f,.065f,.12f,-.06f),new(.51f,.048f,.13f,-.19f),new(.53f,.01f,.02f,-.43f));
            mantle=Node("Mantle",body,new(0,.49f,-.13f));
            for(int i=0;i<2;i++)
            {
                int s=i*2-1;
                Transform hip=Node("Hip",root,new(.139f*s,.91f,0));
                if(i==0)left=hip;else right=hip;
                Sculpt(hip,"Thigh",iron,Vector3.zero,new(-.43f,.089f,.095f,0),new(-.14f,.127f,.14f,0),new(.04f,.111f,.12f,0));
                knees[i]=Node("Knee",hip,Vector3.down*.405f);
                Sculpt(knees[i],"Greave",blue,Vector3.zero,new(-.42f,.078f,.09f,0),new(-.17f,.107f,.128f,-.01f),new(0,.115f,.13f,.025f),new(.085f,.082f,.09f,.04f));
                Facet(knees[i],trim,new(0,-.085f,0),.119f,.123f,.034f,10);
                feet[i]=Sculpt(knees[i],"Boot",iron,Vector3.down*.405f,new(-.095f,.102f,.185f,.065f),new(-.035f,.11f,.19f,.068f),new(.065f,.086f,.104f,0));
                var pad=new Vector3(s*.316f,.42f,0);
                Sculpt(body,"Pauldron",blue,pad,new(-.094f,.176f,.201f,0),new(.035f,.191f,.22f,0),new(.123f,.128f,.16f,0),new(.152f,.04f,.05f,0));
                Sculpt(body,"Rim",trim,pad,new(-.092f,.183f,.21f,0),new(-.06f,.189f,.216f,0));
                var fold=Sculpt(mantle,"Cape fold",cloth,new(.134f*s,0,0),new(-1.05f,.16f,.035f,-.18f),new(-.86f,.205f,.052f,-.14f),new(-.42f,.153f,.059f,-.09f),new(0,.12f,.056f,0));
                fold.localEulerAngles=new(0,s*9,s*5);
                Shape(fold,trim,new(0,-.26f,-.116f),new(.035f,.32f,.021f)).localEulerAngles=new(12,0,-s*33);
            }
            shield=Node("Shield arm",body,new(-.32f,.4f,0));
            Sculpt(shield,"Sleeve",iron,Vector3.zero,new(-.48f,.087f,.095f,.19f),new(-.29f,.106f,.111f,.01f),new(0,.11f,.12f,0));
            var buckler=Node("Buckler",shield,new(-.065f,-.36f,.27f));
            buckler.localEulerAngles=new(90,-32,0);
            Facet(buckler,trim,Vector3.zero,.319f,.312f,.055f,16);
            Facet(buckler,blue,Vector3.up*.055f,.285f,.18f,.065f,16);
            Facet(buckler,trim,Vector3.up*.12f,.118f,.034f,.074f,12);
            arm=Node("Shoulder",body,new(.32f,.4f,0));
            Sculpt(arm,"Upper arm",iron,Vector3.zero,new(-.04f,.102f,.1f,0),new(.31f,.088f,.084f,0)).localEulerAngles=new(90,0,0);
            forearm=Node("Elbow",arm,Vector3.forward*.305f);
            Sculpt(forearm,"Bracer",blue,Vector3.zero,new(0,.098f,.096f,0),new(.22f,.077f,.076f,0),new(.31f,.084f,.08f,0)).localEulerAngles=new(90,0,0);
            weapon=Node("Grip",forearm,Vector3.forward*.31f);
            Shape(weapon,iron,Vector3.zero,new(.185f,.19f,.216f),PrimitiveType.Sphere);
            Shape(weapon,trim,new(0,0,.15f),new(.41f,.064f,.073f));
            Facet(weapon,steel,new(0,0,.17f),.089f,.048f,1.04f,4).localEulerAngles=new(90,0,0);
            Facet(weapon,steel,new(0,0,1.21f),.048f,0,.21f,4).localEulerAngles=new(90,0,0);
            Shape(weapon,gold,new(0,.066f,.49f),new(.023f,.022f,.6f));
            blade=Node("Edge",weapon,Vector3.forward*1.34f).gameObject.AddComponent<TrailRenderer>();
            blade.sharedMaterial=palette["FFDB76"];blade.time=.09f;blade.startWidth=.18f;blade.endWidth=0;blade.emitting=false;
        }
    }
}


