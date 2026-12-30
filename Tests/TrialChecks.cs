using System;
class TrialChecks
{
    static void Check(bool ok){if(!ok)throw new Exception("Invalid trial transition");}
    public static void Main(){
        for(int i=0;i<3;i++){
            Check(TrialRules.Next(i,3,false,10,true,false)==-1);
            Check(TrialRules.Next(i,3,false,10,false,true)==i);
            Check(TrialRules.Next(i,3,true,10,true,true)==i);
            Check(TrialRules.Next(i,3,true,2.59f,false,false)==-1);
            Check(TrialRules.Next(i,3,true,2.6f,false,false)==(i==2?-1:i+1));
            Check(TrialRules.Next(i,3,true,0,true,false)==(i+1)%3);
            int count=0;
            for(int j=1;j<=6;j++)if(TrialRules.Slam(i,j))count++;
            Check(count==(i==0?2:i==1?4:3));
        }
        Console.WriteLine("21 trial checks passed");
    }
}
