using System;

public enum Quarry { Horns, LeftClaw, RightClaw, Legs, Core }

public sealed class HuntRules
{
    public const int Health=420;
    public static readonly int[] MaxDurability={150,100,100,180,250};
    public readonly int[] remaining=(int[])MaxDurability.Clone();
    public float down, exposure, weakness;
    public int count;
    public bool Broken(Quarry part)=>remaining[(int)part]==0;
    public bool Open=>down>0 || exposure>0 || Broken(Quarry.Core);
    public float ClawDuration=>Broken(Quarry.RightClaw)?1.48f:1.04f;
    public bool CanRush(float distance)=>!Broken(Quarry.Horns) && down<=0 && distance>=3.8f && distance<=6.8f;

    public void Advance(float dt)
    {
        down=Math.Max(0,down-dt);
        exposure=Math.Max(0,exposure-dt);
        weakness=Math.Max(0,weakness-dt);
    }
    public int Incoming(int normal,bool slam)
    {
        if(normal<=0)return 0;
        return Broken(Quarry.LeftClaw)?Math.Max(1,normal*(slam?3:2)/4):normal;
    }
    public static bool Accessible(Quarry part,float front,float side)
    {
        switch(part)
        {
            case Quarry.LeftClaw:return side<.28f;
            case Quarry.RightClaw:return side>-.28f;
            case Quarry.Core:case Quarry.Horns:return front>.25f;
            default:return true;
        }
    }
    public int Cut(Quarry part,int normal,bool connected,out bool fracture)
    {
        fracture=false;
        if(normal<=0)return 0;
        bool core=part==Quarry.Core;
        bool exposed=Open;
        if(connected && (!core||exposed) && !Broken(part))
        {
            int i=(int)part;
            int force=normal==26?84:44;
            remaining[i]=Math.Max(0,remaining[i]-force);
            if(remaining[i]==0)
            {
                fracture=true;count++;
                if(part==Quarry.Legs)down=3;
                if(core)weakness=5;
            }
        }
        // Glancing hits still damage the body but cannot damage a distant part.
        int percent=!connected?50:core?(exposed?170:35):part==Quarry.Legs?70:part==Quarry.Horns?110:90;
        if(weakness>0)percent+=50;
        return Math.Max(1,normal*percent/100);
    }
}
