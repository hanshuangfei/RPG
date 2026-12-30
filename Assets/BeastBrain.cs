using System;

public enum BeastMove { Wait, Chase, Circle, Retreat, Charge, Claw, Crush, FollowUp }

// Timers use simulation time. Decide only after the previous attack has recovered.
public sealed class BeastBrain
{
    readonly int tier;
    int attacks;
    float wait=.63f, rushCooldown, guardTime, comboTime, retreatTime;
    bool retreating;
    public int Side {get;private set;}=1;
    public BeastMove Action {get;private set;}
    public BeastBrain(int tier){this.tier=tier;}
    public void Advance(float dt,bool guarding,bool interrupted)
    {
        wait=Math.Max(0,wait-dt);
        rushCooldown=Math.Max(0,rushCooldown-dt);
        comboTime=Math.Max(0,comboTime-dt);
        retreatTime=Math.Max(0,retreatTime-dt);
        guardTime=guarding?Math.Min(2,guardTime+dt):Math.Max(0,guardTime-3*dt);
        if(interrupted){comboTime=retreatTime=0;retreating=false;}
    }
    public BeastMove Choose(float distance,bool facing,bool clear,bool rushAllowed,bool counterWindow)
    {
        if(counterWindow)comboTime=0;
        if(!clear)return BeastMove.Chase;
        if(wait<=0 && facing){
            if(comboTime>0 && distance<2.64f)return BeastMove.FollowUp;
            if(rushAllowed && rushCooldown<=0 && tier!=1)return BeastMove.Charge;
            bool heavy=guardTime>.75f||TrialRules.Slam(tier,attacks+1);
            if(heavy && distance<(tier==1?3.03f:2.65f))return BeastMove.Crush;
            if(distance<2.36f)return BeastMove.Claw;
        }
        if(retreating && retreatTime>0 && distance<4.3f)return BeastMove.Retreat;
        if(distance>(wait>0?3.18f:2.21f))return BeastMove.Chase;
        return facing?BeastMove.Circle:BeastMove.Wait;
    }
    public void Commit(BeastMove next)
    {
        Action=next;
        comboTime=retreatTime=0;retreating=false;
        if(next==BeastMove.Charge)rushCooldown=tier==0?4.6f:6.3f;
        else if(next!=BeastMove.FollowUp)attacks++;
        Side=-Side;
    }
    public void Recovered(bool enraged,bool missed,bool canCharge)
    {
        if(tier==2 && Action==BeastMove.Claw && !missed){
            wait=enraged?.07f:.16f;
            comboTime=wait+.36f;
            return;
        }
        wait=Action==BeastMove.Crush?1.12f:Action==BeastMove.Charge?.86f:enraged?.36f:.65f;
        if(missed)wait+=.3f;
        retreating=tier==0&&Action==BeastMove.Claw&&canCharge&&rushCooldown<wait;
        if(retreating){retreatTime=.76f;wait=.8f;}
    }
    public static float Duration(BeastMove move,bool enraged,float claw)
    {
        switch(move){
            case BeastMove.Charge:return 1.68f;
            case BeastMove.Crush:return enraged?1.47f:1.82f;
            case BeastMove.FollowUp:return claw*(enraged?.78f:.87f);
            default:return claw*(enraged?.91f:1);
        }
    }
    public const float ChargeStart=.52f, ChargeEnd=.83f;
    public static float ChargeStep(float previous,float phase,float duration)
    {
        float overlap=Math.Min(phase,ChargeEnd)-Math.Max(previous,ChargeStart);
        return Math.Max(0,overlap)*duration*11;
    }
    // Retiming preserves the authored hit frame and the end of the clip.
    public static float Sample(float phase,float contact,float key,bool heavy)
    {
        if(phase>=contact)return key+(1-key)*(phase-contact)/(1-contact);
        float p=phase/contact;
        if(!heavy)return key*p;
        if(p<.49f)return key*p*(.64f/.49f);
        if(p<.76f)return key*(.64f+(p-.49f)*(.065f/.27f));
        return key*(.705f+(p-.76f)*(.295f/.24f));
    }
}
