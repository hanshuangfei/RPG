using System;
using static BeastMove;
class BeastChecks
{
    static int count;
    static void Expect(bool pass,string name){
        if(!pass)throw new Exception(name);
        count++;
    }
    static BeastBrain New(int tier){
        var brain=new BeastBrain(tier);
        brain.Advance(.66f,false,false);
        return brain;
    }
    static void Main(){
        var hart=New(0);
        Expect(hart.Choose(5,true,false,true,false)==Chase,"pillar");
        Expect(hart.Choose(5,true,true,true,false)==Charge,"clear path");
        Expect(hart.Choose(5,true,true,false,false)==Chase,"broken horns");
        Expect(hart.Choose(2,false,true,false,false)==Wait,"no backward attack");
        hart.Commit(Claw);hart.Recovered(false,false,true);
        Expect(hart.Choose(2,true,true,false,false)==Retreat,"create distance");
        hart.Advance(.81f,false,false);
        hart.Commit(Charge);hart.Recovered(false,true,true);
        hart.Advance(.92f,false,false);
        Expect(hart.Choose(2,true,true,false,false)==Circle,"missed rush punish");
        hart.Advance(.4f,false,false);
        Expect(hart.Choose(5,true,true,true,false)==Chase,"rush cooldown");
        var eye=New(1);
        Expect(eye.Choose(2.95f,true,true,false,false)==Crush,"ice range");
        Expect(eye.Choose(5,true,true,true,false)==Chase,"no ice charge");
        var roc=New(2);
        Expect(roc.Choose(2,true,true,false,false)==Claw,"opener");
        roc.Commit(Claw);roc.Recovered(true,false,false);roc.Advance(.08f,false,false);
        Expect(roc.Choose(2,true,true,false,false)==FollowUp,"combo");
        roc.Commit(FollowUp);roc.Recovered(true,false,false);roc.Advance(.5f,false,false);
        Expect(roc.Choose(2,true,true,false,false)==Crush,"no endless combos");
        foreach(bool missed in new[]{false,true}){
            roc=New(2);roc.Commit(Claw);roc.Recovered(false,missed,false);
            roc.Advance(.19f,false,false);
            Expect(roc.Choose(2,true,true,false,!missed)!=FollowUp,"miss or perfect dodge");
        }
        roc=New(2);roc.Commit(Claw);roc.Recovered(true,false,false);roc.Advance(.13f,false,true);
        Expect(roc.Choose(2,true,true,false,false)!=FollowUp,"interrupt");
        var guard=New(0);guard.Advance(.8f,true,false);
        Expect(guard.Choose(2,true,true,false,false)==Crush,"guard pressure");
        foreach(int fps in new[]{25,30,45,60,90,120,144}){
            float sum=0,t=0;
            const float duration=1.68f;
            while(t<1){
                float next=t+1f/(duration*fps);
                sum+=BeastBrain.ChargeStep(t,next,duration);
                t=next;
            }
            Expect(Math.Abs(sum-5.7288f)<.0001f,"charge at "+fps);
        }
        float prev=0;
        for(int i=0;i<=1000;i++){
            float t=BeastBrain.Sample(i/1000f,.59f,.52f,true);
            Expect(t>=prev && t<=1.00001f,"non-monotone pose");
            prev=t;
        }
        Expect(BeastBrain.Sample(.59f,.59f,.52f,true)==.52f,"contact sync");
        Console.WriteLine(count+" AI and animation checks passed");
    }
}
