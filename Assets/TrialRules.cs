public static class TrialRules
{
    public const float Delay=2.6f;

    // -1 keeps the result screen open. Restarting the current stage is explicit.
    public static int Next(int current,int count,bool won,float elapsed,bool confirm,bool retry)
    {
        if(retry)return current;
        if(!won)return -1;
        if(current+1>=count)return confirm?0:-1;
        return confirm||elapsed>=Delay?current+1:-1;
    }

    public static bool Slam(int stage,int attack)
    {
        if(stage==0)return attack%3==0;
        if(stage==1)return attack%3!=0;
        return attack%2==0;
    }
}
