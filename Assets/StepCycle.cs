using System;
public static class StepCycle
{
    // One cycle per pair of steps. Stance distance stays within the reach of the leg.
    public static float Length(float run)=>1.24f+1.48f*run;
    public static float Stance(float run)=>(.65f+.012f*run)/Length(run);
    public static void Sample(float phase,float run,out float reach,out float lift,out float roll)
    {
        float stance=Stance(run),length=Length(run);
        float travel=length*stance;
        if(phase<stance){
            float t=phase/stance;
            reach=travel*(.5f-t);
            lift=0;
            roll=0;
            return;
        }
        float p=(phase-stance)/(1-stance);
        float arc=(float)Math.Sin(Math.PI*p);
        // Smooth toe-off and touchdown, with peak clearance before mid-swing.
        float ease=p*p*(3-2*p);
        reach=travel*(ease-.5f)-.11f*(float)Math.Sin(2*Math.PI*p);
        lift=(.125f+.185f*run)*arc*arc*(1.2f-.65f*p);
        roll=(26+26*run)*arc*(1-1.5f*p);
    }
}

