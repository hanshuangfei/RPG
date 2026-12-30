using UnityEngine;
using static UnityEngine.Mathf;

public partial class Duel : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void StartGame() => new GameObject("Sunfall").AddComponent<Duel>();

    static Color C(string hex) { ColorUtility.TryParseHtmlString("#"+hex,out var c); return c; }
    static readonly System.Collections.Generic.Dictionary<string,Material> palette = new();
    static Transform Node(string name,Transform parent,Vector3 pos)
    {
        var t=new GameObject(name).transform;
        t.SetParent(parent,false); t.localPosition=pos; return t;
    }
    static Transform Shape(Transform parent,string color,Vector3 pos,Vector3 size,PrimitiveType type=PrimitiveType.Cube)
    {
        var t=GameObject.CreatePrimitive(type).transform;
        if(Application.isPlaying)Destroy(t.GetComponent<Collider>());
        else DestroyImmediate(t.GetComponent<Collider>());
        t.SetParent(parent,false); t.localPosition=pos; t.localScale=size;
        if(!palette.TryGetValue(color,out var m) || !m)
            palette[color]=m=new Material(Shader.Find("Standard")){color=C(color)};
        t.GetComponent<Renderer>().sharedMaterial=m;
        return t;
    }
    const string iron="253044", gold="F5B75B", steel="DDEAF0";
    partial class Fighter
    {
        public Transform root,body,arm,left,right;
        public int hp=100, chain;
        public float swing, duration, dodge, recovery, stun, buffer, stride, reset;
        public bool guard, hit;
        public Vector3 evade, push;
        public bool Ready => (hunt==null || hunt.down<=0) && swing<=0 && stun<=0 && dodge<=0;
        public void Move(Vector3 delta)
        {
            var p=root.position;
            var q=Vector3.ClampMagnitude(p+delta,9);
            float r=beast?1.52f:1.25f;
            if(Corridor(p,q,r))root.position=q;
            else if(Corridor(p,new(q.x,0,p.z),r))root.position=new(q.x,0,p.z);
            else if(Corridor(p,new(p.x,0,q.z),r))root.position=new(p.x,0,q.z);
        }
        public void Tick(Fighter enemy,Vector3 input,bool attack,bool block,bool roll,float dt)
        {
            stun-=dt; recovery-=dt; reset-=dt; buffer-=dt;
            Move(push*dt); push*=Exp(-12*dt);
            if(attack && (!beast || Ready)) buffer=beast ? .19f : .26f;
            riposte=Max(0,riposte-dt);
            locomotion=Vector3.zero;
            if(roll)QueueEvade(input);
            if(!beast && hit && swing>0 && (block || (rollQueue>0 && recovery<=0)))
            {
                swing=0;
            }
            if(beast&&!Ready)buffer=0;
            if(!beast)Steer(enemy,input,block,dt);
            guard=false;
            if(Ready)
            {
                if(rollQueue>0 && recovery<=0)
                {
                    dodge=.32f; recovery=1.05f;rollQueue=0;
                    evade=queuedEvade;evadeStart=root.position;velocity=Vector3.zero;
                    buffer=0;
                }
                else if(buffer>0 && !block)
                {
                    countering=riposte>0;
                    chain=countering?3:reset>0?chain%3+1:1;
                    riposte=0;velocity=Vector3.zero;
                    if(beast){
                        brain.Commit(pending);
                        rushing=pending==BeastMove.Charge;
                        slam=pending==BeastMove.Crush;
                        landed=false;
                    }else aim=enemy.selected;
                    duration=swing=beast?BeastBrain.Duration(pending,Enraged,hunt.ClawDuration):chain==3?.61f:.4f;
                    reset=duration+.42f; buffer=0; hit=false;
                }
                else
                {
                    guard=block;if(block)buffer=0;
                    Walk(input,dt);
                }
            }
            rollQueue-=dt;
            if(dodge>0)
            {
                if(!targeting && !backstep)Face(evade,dt,1150);
                float nextTime=Max(0,dodge-dt);
                Move(evade*DuelRules.DodgeDistance(dodge,nextTime));
                dodge=nextTime;
            }
            float phase=swing>0?1-Clamp01(swing/duration):0;
            if(swing>0)
            {
                if(!beast && phase<.24f)
                {
                    var toward=enemy.root.position-root.position;
                    if(targeting || DuelRules.Assist(toward.sqrMagnitude,Vector3.Dot(root.forward,toward.normalized),countering))
                        Face(toward,dt,920);
                    else Face(input,dt,920);
                }
                if(beast&&!rushing&&!slam&&phase<.21f)
                    Face(enemy.root.position-root.position,dt,108);
                if(!rushing && !slam && phase>(beast?.3f:.12f) && phase<(beast?.53f:.42f))
                    Move(root.forward*Min(dt*(beast?3:5),Max(0,Vector3.Distance(root.position,enemy.root.position)-1.58f)));
                float priorPhase=phase;
                swing-=dt;
                phase=1-Clamp01(swing/duration);
                bool charging=rushing && phase>=Contact && priorPhase<BeastBrain.ChargeEnd;
                if(charging && !hit)
                {
                    var before=root.position;
                    Move(root.forward*BeastBrain.ChargeStep(priorPhase,phase,duration));
                    stride+=Vector3.Distance(root.position,before)*2.8f;
                    if(enemy.dodge>0 && (Vector3.Distance(root.position,enemy.evadeStart)<1.92f ||
                        Vector3.Distance(root.position,enemy.root.position)<1.92f))EvadeCheck(enemy);
                }
                bool contact=rushing ? charging && Vector3.Distance(root.position,enemy.root.position)<1.92f
                    : phase>=Contact;
                if(!hit && contact)
                {
                    hit=true;
                    if(slam)hunt.exposure=2.35f;
                    if(beast&&!rushing)EvadeCheck(enemy);
                    var gap=enemy.root.position-root.position;
                    int next=DuelRules.Resolve(enemy.hp,gap.magnitude,Vector3.Dot(root.forward,gap.normalized),enemy.dodge>0,enemy.guard && Vector3.Dot(enemy.root.forward,-gap.normalized)>.1f,chain,slam);
                    if(next!=enemy.hp && Corridor(root.position,enemy.root.position,.88f))
                    {
                        if(enemy.guard && Vector3.Dot(enemy.root.forward,-gap.normalized)<=.1f)enemy.guard=false;
                        if(!beast)next=enemy.PartHit(aim,root.position,enemy.hp-next);
                        else if(rushing)next=Max(0,enemy.hp-(enemy.guard?7:23));
                        else next=Max(0,enemy.hp-hunt.Incoming(enemy.hp-next,slam));
                        if(beast)landed=true;
                        enemy.hp=next;
                        enemy.push=enemy.beast && (enemy.swing>0 || enemy.hunt.down>0) ? Vector3.zero : gap.normalized*(enemy.guard?3:enemy.beast && chain!=3?3.5f:9);
                        if(enemy.hp==0) enemy.Collapse();
                        else if(!enemy.guard && !(enemy.beast && enemy.swing>0))
                        {
                            enemy.stun=Max(enemy.stun,enemy.beast?.17f:.22f); enemy.swing=0; enemy.buffer=0;
                        }
                    }
                }
                if(beast&&swing<=0){
                    brain.Recovered(Enraged,!landed,!hunt.Broken(Quarry.Horns));
                    rushing=slam=false;
                }
            }
            SamplePose(dt,locomotion.magnitude,phase);
            if(beast){AnimateBeast(phase,Ready?input.magnitude:0);ShowHunt();return;}
            Pose(locomotion,dt);
            AimSwing(enemy,phase);
        }
    }
    Fighter a,b;
    Camera cam;
    float clock;
    bool ended=>a.hp<=0 || b.hp<=0;
    void Awake()
    {
        cam=Camera.main;
        if(!cam) cam=new GameObject("Camera",typeof(Camera)).GetComponent<Camera>();
        cam.clearFlags=CameraClearFlags.SolidColor; cam.backgroundColor=C("FFC48C");
        cam.nearClipPlane=.1f;
        cam.allowMSAA=true;
        RenderSettings.fog=true; RenderSettings.fogColor=C("ECA589");
        RenderSettings.fogMode=FogMode.Linear; RenderSettings.fogStartDistance=14; RenderSettings.fogEndDistance=48;
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight=C("B4B1C5");
        var sun=FindObjectOfType<Light>();
        if(!sun) sun=new GameObject("Sun").AddComponent<Light>();
        sun.type=LightType.Directional; sun.shadows=LightShadows.Soft;
        sun.transform.rotation=Quaternion.Euler(38,-38,0); sun.color=C("FFE1AE");
        Evening(sun);
        Ruins();
        Landscape();
        Effects();
        Restart();
    }
    void Restart()
    {
        if(a!=null){Destroy(a.root.gameObject);Destroy(b.root.gameObject);}
        a=new Fighter(transform,false,-3); b=new Fighter(transform,true,4){tier=stage,brain=new BeastBrain(stage)};
        clearTime=0;TrialLighting();
        b.root.rotation=Quaternion.Euler(0,180,0);
        a.Dress(); b.Dress(); b.BeginHunt();
        DetailBlade(); partTime=3.5f; playerGhost=a.hp; bossGhost=b.hp;
        locked=false;freePitch=17;help=false;clock=0; Follow(true);
        limit=ArenaGrid.Count; paused=false; freeze=shake=life=0;
        foreach(var spark in sparks)spark.gameObject.SetActive(false);
        Plan();
    }
    void Update()
    {
        ViewKeys();
        if(!ended && !help && Input.GetKeyDown(KeyCode.P)){paused=!paused;limit=ArenaGrid.Count;Plan();}
        Controls();
        if(help)return;
        if(ended){FinishTrial();return;}
        if(Input.GetKeyDown(KeyCode.R)){Restart();return;}
        if(Input.GetKeyDown(KeyCode.N)){mode=(mode+1)%3;Plan();}
        if(Input.GetKeyDown(KeyCode.M)){map=!map;Plan();}
        if(paused && mode!=2 && (Input.GetKeyDown(KeyCode.RightArrow)||Input.GetKeyDown(KeyCode.LeftArrow)))
        {
            map=true;
            if(Input.GetKeyDown(KeyCode.RightArrow))limit=limit==ArenaGrid.Count?1:Min(ArenaGrid.Count,limit+1);
            else limit=Max(1,grid.expanded-1);
            Plan();
        }
        if(paused && Input.GetKeyDown(KeyCode.End)){limit=ArenaGrid.Count;Plan();}
        if(paused)return;
        a.targeting=locked;
        a.walking=Input.GetKey(KeyCode.LeftControl)||Input.GetKey(KeyCode.RightControl);
        a.sprint=Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift);
        var move=ReadMove((b.root.position-a.root.position).normalized);
        if(freeze>0){
            freeze-=Time.unscaledDeltaTime;
            if(!skipClick && Input.GetMouseButtonDown(0))a.buffer=.26f;
            if(Input.GetKeyDown(KeyCode.Space))a.QueueEvade(move);
            return;
        }
        float dt=Min(.04f,Time.deltaTime);
        clock+=dt;
        var lastPart=b.selected;
        b.HuntInput(dt);
        if(lastPart!=b.selected)partTime=2.25f;
        var gap=b.root.position-a.root.position;
        float dist=gap.magnitude;
        var f=dist>.001f?gap.normalized:a.root.forward;
        var side=Vector3.Cross(Vector3.up,f);
        var ai=Decide(dt,f,dist,side,out bool strike);
        int beforeA=a.hp,beforeB=b.hp;
        
        a.Tick(b,move,!skipClick && Input.GetMouseButtonDown(0),Input.GetMouseButton(1),Input.GetKeyDown(KeyCode.Space),dt);
        if(b.hp>0)b.Tick(a,ai,strike,false,false,dt);
        if(b.hp<beforeB)Strike(b,beforeB-b.hp);
        if(a.hp<beforeA)Strike(a,beforeA-a.hp);
        if(ended){Capture(false);a.blade.emitting=false;return;}
        gap=b.root.position-a.root.position;
        if(gap.magnitude<1.5f)
        {
            var offset=(gap.sqrMagnitude>.001f?gap.normalized:f)*(1.5f-gap.magnitude)*.5f;
            a.Move(-offset); b.Move(offset);
        }

    }
}
