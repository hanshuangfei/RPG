Shader "Meridian/Guardian"
{
 Properties
 {
  _Color("Tint", Color)=(1,1,1,1)
  _MainTex("Grain",2D)="white"{}
  [Normal] _BumpMap("Relief",2D)="bump"{}
  _MetallicGlossMap("Material",2D)="white"{}
  _Accent("Element",Color)=(1,1,1,1)
  _Glow("Energy",Float)=0
  _Charge("Windup",Range(0,1))=0
  _Flash("Impact",Range(0,1))=0
  _Burn("Disintegration",Range(0,1))=0
 }
 SubShader {
  Tags { "RenderType"="Opaque" }
  CGPROGRAM
  #pragma target 3.0
  #pragma surface surf Standard fullforwardshadows addshadow
  #include "UnityStandardUtils.cginc"
  sampler2D _MainTex,_BumpMap,_MetallicGlossMap;
  fixed4 _Color,_Accent;
  half _Glow,_Charge,_Flash,_Burn;
  struct Input { float2 uv_MainTex; float3 viewDir; float3 worldPos; };
  void surf(Input IN,inout SurfaceOutputStandard o){
    float2 uv=IN.uv_MainTex;
    half3 grain=tex2D(_MainTex,uv).rgb;
    half4 mask=tex2D(_MetallicGlossMap,uv);
    o.Normal=UnpackScaleNormal(tex2D(_BumpMap,uv),.58);
    o.Albedo=_Color.rgb*grain;
    o.Metallic=mask.r;
    o.Smoothness=mask.a;
    o.Occlusion=mask.g;
    half rim=pow(1-saturate(dot(normalize(IN.viewDir),o.Normal)),3);
    float3 p=IN.worldPos;
    float noise=.5+.23*sin(dot(p,float3(12,19,9)))+.17*sin(dot(p,float3(-27,11,18)))+.1*sin(dot(p,float3(41,-24,39)));
    float edge=.62*saturate(p.y*.245)+.38*noise+.02-_Burn*1.06;
    clip(edge);
    half burn=step(.001,_Burn)*(1-smoothstep(.0,.065,edge));
    half wave=pow(saturate(.5+.5*cos(p.y*8-_Charge*17)),5);
    o.Emission=_Color.rgb*_Glow*(1.15+.18*sin(_Time.y*3))+
     _Accent.rgb*(rim*.34+burn*3)+half3(1,.38,.085)*_Charge*(rim*2+.54*wave)
     +half3(1,.89,.68)*_Flash*.85;
    o.Alpha=1;
  }
  ENDCG
 }
 FallBack "Standard"
}
