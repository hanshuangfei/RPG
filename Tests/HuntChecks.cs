using System;
using static Quarry;
class HuntChecks
{
    static int checks;
    static void Expect(bool ok,string title)
    {
        if(!ok)throw new Exception(title);
        checks++;
    }
    static void Main()
    {
        var h=new HuntRules();
        bool broke;
        int Strike(Quarry p,int n=16,bool valid=true)=>h.Cut(p,n,valid,out broke);
        Expect(h.CanRush(5)&&!h.CanRush(2),"rush range");
        Expect(!HuntRules.Accessible(Core,-1,0)&&HuntRules.Accessible(Legs,-1,0),"rear approach");
        Expect(!HuntRules.Accessible(LeftClaw,0,1)&&HuntRules.Accessible(RightClaw,0,1),"side");
        Expect(Strike(Core)==5 && h.remaining[4]==250,"armour");
        Expect(Strike(Legs,16,false)==8 && h.remaining[3]==180,"glance");
        Expect(Strike(Legs,0)==0 && h.remaining[3]==180,"miss");
        Strike(Legs);Strike(Legs);Strike(Legs,26);
        Expect(h.remaining[3]==8&&!h.Open,"combo threshold");
        Strike(Legs);
        Expect(h.down==3 && h.Open&&!h.CanRush(5),"leg break");
        h.Advance(1);Strike(Legs);
        Expect(h.down==2 && h.count==1,"no refresh");
        Expect(Strike(Core)==27 && h.remaining[4]==206,"exposed");
        h.Advance(2);
        Expect(!h.Open && Strike(Core)==5 && h.remaining[4]==206,"closed");
        h.exposure=2.35f;
        Strike(Core,26);Strike(Core,26);Strike(Core);
        Expect(h.weakness==5 && h.Broken(Core) && Strike(Core)==35,"core break");
        h.Advance(6);
        Expect(h.Open && h.weakness==0 && Strike(Core)==27,"persistent open");
        foreach(var p in new[]{Horns,LeftClaw,RightClaw})
        {
            Strike(p);Strike(p);Strike(p,26);
            Expect(h.Broken(p),p.ToString());
        }
        Expect(!h.CanRush(5)&&h.count==5,"horns");
        Expect(h.Incoming(16,false)==8 && h.Incoming(32,true)==24,"left claw");
        Expect(h.ClawDuration>1.04f,"right claw");
        var fresh=new HuntRules();
        Expect(!fresh.Open && fresh.count==0 && fresh.remaining[3]==180,"restart");
        Console.WriteLine(checks+" hunt checks passed");
    }
}
