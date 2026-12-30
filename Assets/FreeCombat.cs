using UnityEngine;
using static UnityEngine.Mathf;

public partial class Duel
{
    bool locked,skipClick;
    float freePitch=17,followWeight;
    void Capture(bool capture)
    {
        var target=capture?CursorLockMode.Locked:CursorLockMode.None;
        if(Cursor.lockState!=target)Cursor.lockState=target;
        Cursor.visible=!capture;
    }
    void OnDisable()=>Capture(false);
    void OnApplicationFocus(bool focus)
    {
        if(!focus && a!=null && !ended){paused=true;Capture(false);}
    }
    void Controls()
    {
        skipClick=false;
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            if(help)help=false;
            else if(!ended){paused=!paused;limit=ArenaGrid.Count;Plan();}
        }
        if(!paused && !help && !ended && Input.GetKeyDown(KeyCode.Tab))
        {
            locked=!locked;
            yawSpeed=0;
            if(!locked)freePitch=Clamp(pitch,-4,53);
        }
        bool capture=!overview&&!paused&&!help&&!ended&&Application.isFocused;
        bool fresh=capture&&Cursor.lockState!=CursorLockMode.Locked;
        Capture(capture);
        skipClick=fresh;
        if(!capture || locked || fresh)return;
        yaw=Repeat(yaw+Input.GetAxisRaw("Mouse X")*2.35f,360);
        freePitch=Clamp(freePitch-Input.GetAxisRaw("Mouse Y")*1.85f,-4,53);
    }

    Vector3 ReadMove(Vector3 toward)
    {
        int Key(KeyCode k)=>Input.GetKey(k)?1:0;
        var forward=overview?Vector3.forward:locked?toward:Quaternion.Euler(0,yaw,0)*Vector3.forward;
        var right=Vector3.Cross(Vector3.up,forward);
        return Vector3.ClampMagnitude(forward*(Key(KeyCode.W)-Key(KeyCode.S))+right*(Key(KeyCode.D)-Key(KeyCode.A)),1);
    }

    partial class Fighter
    {
        public bool targeting,sprint;
        public float riposte;
        Vector3 velocity,queuedEvade,evadeStart;
        bool backstep,countering;
        public void QueueEvade(Vector3 move)
        {
            rollQueue=.16f;
            backstep=move.sqrMagnitude<=.01f;
            queuedEvade=backstep?-root.forward:move.normalized;
        }
        void Face(Vector3 direction,float dt,float rate)
        {
            if(direction.sqrMagnitude<.001f)return;
            var goal=Quaternion.LookRotation(direction);
            root.rotation=Quaternion.RotateTowards(root.rotation,goal,dt*rate);
        }
        void Steer(Fighter enemy,Vector3 input,bool block,float dt)
        {
            if(!Ready)return;
            var gap=enemy.root.position-root.position;
            bool attacking=buffer>0&&!block;
            bool evading=rollQueue>0&&recovery<=0;
            Vector3 intent=input.sqrMagnitude>.01f?input:root.forward;
            if(targeting)intent=gap;
            else if(evading)intent=backstep?root.forward:queuedEvade;
            else if(attacking && DuelRules.Assist(gap.sqrMagnitude,Vector3.Dot(intent,gap.normalized),riposte>0))
                intent=gap;
            Face(intent,dt,attacking||evading?1150:820);
        }
        void Walk(Vector3 input,float dt)
        {
            float speed=guard?1.85f:walking?1.65f:sprint?6.45f:4.35f;
            if(beast)velocity=Vector3.MoveTowards(velocity,input*4.3f,dt*26);
            else velocity=Vector3.MoveTowards(velocity,input*speed,dt*(input.sqrMagnitude<.01f?54:44));
            var before=root.position;
            Move(velocity*dt);
            var delta=root.position-before;
            float distance=delta.magnitude;
            float sign=Vector3.Dot(delta,root.forward)<-.4f*distance?-1:1;
            stride+=distance*(beast?2.8f:2.65f)*sign;
            locomotion=delta/Max(.001f,dt*4.35f);
        }
        Vector3 locomotion;
        void EvadeCheck(Fighter player)
        {
            if(!DuelRules.PerfectWindow(player.dodge,player.riposte))return;
            var delta=player.evadeStart-root.position;
            if(!Corridor(root.position,player.evadeStart,.88f))return;
            if(DuelRules.Resolve(100,delta.magnitude,Vector3.Dot(root.forward,delta.normalized),false,false,1,slam)==100)return;
            player.riposte=1.65f;
            player.recovery=.26f;
        }
    }
}
