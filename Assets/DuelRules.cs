public static class DuelRules
{
    public static bool Assist(float squaredDistance,float facing,bool counter)
        => squaredDistance<10.24f && (counter || facing>.55f);
    public static bool PerfectWindow(float remaining,float bonus)
        => remaining>=.19f && remaining<=.32f && bonus<=0;
    public static float DodgeDistance(float remaining,float next)
        => 2.62f*(remaining*remaining-next*next)/(.32f*.32f);
    public const float Radius=3.45f;
    public static int Resolve(int hp,float distance,float facing,bool dodging,bool guarding,int chain,bool slam=false)
    {
        if(dodging || (slam ? distance>=Radius : distance>=2.42f || facing<=.32f)) return hp;
        int damage=slam ? (guarding?10:32) : guarding?2:chain==3?26:16;
        return hp>damage?hp-damage:0;
    }
}
