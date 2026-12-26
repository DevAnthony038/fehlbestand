Shader "Bau17/Lesebogen61" {
 Properties { _MainTex("Papier",2D)="white"{} }
 SubShader {
  Tags { "RenderType"="Opaque" "DisableBatching"="True" }
  Pass {
   CGPROGRAM
   #pragma target 3.5
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   #include "../../R19/Licht19.cginc"
   #include "../../R19/Bogen26.cginc"
   sampler2D _MainTex;
   struct Vary { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float3 wp:TEXCOORD1; };
   Vary vert(appdata_base input) {
    Vary o;
    o.wp=mul(unity_ObjectToWorld,input.vertex).xyz;
    if(_Turning26>0) o.wp=bend26(o.wp);
    o.pos=mul(UNITY_MATRIX_VP,float4(o.wp,1));
    o.uv=input.texcoord.xy;
    return o;
   }
   float4 frag(Vary i):SV_Target {
    float3 ink=tex2D(_MainTex,i.uv).rgb;
    if(_Probe>.5) return float4(ink,1);
    float3 v=_WorldSpaceCameraPos-i.wp;
    float3 n=normalize(cross(ddy(i.wp),ddx(i.wp)));
    n=dot(v,n)<0?-n:n;
    float3 light=roomLight(i.wp,n,v,roomLamp(i.wp),.08,float3(.08,.08,.08));
    // Keep ink detail in the centre of a close torch beam.
    light=min(light,.86)+.32*(1-exp(-max(0,light-.86)*2.1));
    return float4(ink*light,1);
   }
   ENDCG
  }
 }
}