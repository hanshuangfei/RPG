using System;
class GaitChecks
{
    static void Main()
    {
        int steps=0;
        foreach(float run in new[]{0f,.25f,.5f,.75f,1f}){
            float length=StepCycle.Length(run),stance=StepCycle.Stance(run);
            float speed=1.65f+run*4.8f;
            foreach(int fps in new[]{25,30,45,60,90,120,144}){
                float error=0;
                for(int i=0;i<fps*10;i++){
                    float distance=speed*i/fps;
                    float phase=(distance/length)%1;
                    float reach,lift,roll;
                    StepCycle.Sample(phase,run,out reach,out lift,out roll);
                    if(phase<stance){
                        error=Math.Max(error,Math.Abs(phase*length+reach-length*stance*.5f));
                        if(lift!=0||roll!=0)throw new Exception("foot lifted during stance");
                    }
                    if(float.IsNaN(lift)||lift<0||lift>.37f||Math.Abs(reach)>.42f)throw new Exception("invalid step");
                    steps++;
                }
                if(error>1e-5f)throw new Exception("stance drift");
            }
        }
        Console.WriteLine("Step samples passed: "+steps);
    }
}
