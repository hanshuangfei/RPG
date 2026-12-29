Shader "Meridian/Weathered stone"
{
 Properties { _Color ("Tint", Color) = (1,1,1,1) }
 SubShader
 {
  Tags { "RenderType"="Opaque" }
  CGPROGRAM
  #pragma surface surf Standard fullforwardshadows
  #pragma target 3.0
  struct Input { float3 worldPos; };
  fixed4 _Color;
  float hash21(float2 p) {
   float3 a=frac(p.xyx*float3(.1031,.103,.0973));
   a+=dot(a,a.yzx+33.33);
   return frac((a.x+a.y)*a.z);
  }
  float stone(float2 p) {
   float2 cell=floor(p),t=frac(p);t=t*t*(3-2*t);
   return lerp(lerp(hash21(cell),hash21(cell+float2(1,0)),t.x),
               lerp(hash21(cell+float2(0,1)),hash21(cell+1),t.x),t.y);
  }
  void surf(Input i,inout SurfaceOutputStandard o) {
   float2 p=i.worldPos.xz;
   float wet=stone(p*.78);
   float vein=stone(p*float2(3,8)+wet*2);
   float grain=stone(p*62);
   float shade=.76+.26*wet+.19*vein+.12*(grain-.5);
   float rim=smoothstep(7.7,10.5,length(p));
   o.Albedo=_Color.rgb*shade*(1-.34*rim);
   o.Metallic=.045;
   o.Smoothness=.21+.34*smoothstep(.48,.91,wet)+.08*grain;
  }
  ENDCG
 }
 FallBack "Diffuse"
}
