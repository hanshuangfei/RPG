using System;
using static DuelRules;
class MotionChecks
{
    static void Main()
    {
        if(Assist(4,-1,false)||Assist(4,0,false)||!Assist(4,.8f,false)||!Assist(4,-1,true)||Assist(16,1,true))
            throw new Exception("Attack steering");
        if(!PerfectWindow(.19f,0)||PerfectWindow(.18f,0)||PerfectWindow(.31f,1)||PerfectWindow(0,0))
            throw new Exception("Evade window");
        foreach(int fps in new[]{30,60,90,120,144})
        {
            float distance=0;
            for(float t=.32f;t>0;)
            {
                float next=Math.Max(0,t-1f/fps);
                distance+=DodgeDistance(t,next);t=next;
            }
            if(Math.Abs(distance-2.62f)>.0001f)throw new Exception("Dodge distance");
        }
        Console.WriteLine("Steering, perfect evade and 5 frame rates passed");
    }
}
