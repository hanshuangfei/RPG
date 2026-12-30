Shader "Meridian/Afterglow"
{
 Properties { _Horizon("Horizon",Color)=(.93,.51,.29,1) }
 SubShader
 {
  Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
  Cull Off ZWrite Off
  Pass
  {
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   float4 _Horizon;
   struct v2f { float4 pos:SV_POSITION; float3 ray:TEXCOORD0; };
   v2f vert(float4 v:POSITION){v2f o;o.pos=UnityObjectToClipPos(v);o.ray=v.xyz;return o;}
   float4 frag(v2f i):SV_Target
   {
    float3 d=normalize(i.ray);
    float h=saturate(d.y);
    float3 col=lerp(_Horizon.rgb,float3(.26,.37,.57),smoothstep(0,.5,h));
    col=lerp(col,float3(.035,.082,.20),smoothstep(.28,.95,h));
    float sun=saturate(dot(d,normalize(float3(-.54,.49,.69))));
    col+=float3(1,.61,.24)*(.7*pow(sun,24)+.65*pow(sun,200)+2*smoothstep(.9987,.9991,sun));
    return float4(col,1);
   }
   ENDCG
  }
 }
}
