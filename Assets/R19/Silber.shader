Shader "Fehlbestand/Silber" {
 Properties { _MainTex ("Spiegel",2D)="black"{} }
 SubShader {
  Tags {"RenderType"="Opaque" "Queue"="Geometry"}
  Pass {
   CGPROGRAM
   #pragma target 3.0
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   sampler2D _MainTex;float4x4 _Reflektiert19;
   struct V {float4 pos:SV_POSITION;float4 ref:TEXCOORD0;float3 obj:TEXCOORD1;};
   V vert(float4 vertex:POSITION){
    V o;o.pos=UnityObjectToClipPos(vertex);
    o.ref=mul(_Reflektiert19,mul(unity_ObjectToWorld,vertex));o.obj=vertex.xyz;return o;
   }
   float grit(float2 p){return frac(sin(dot(floor(p),float2(12.9898,78.233)))*43758.5453);}
   fixed4 frag(V i):SV_Target{
    float2 uv=i.ref.xy/i.ref.w*.5+.5;
    float3 col=tex2D(_MainTex,uv).rgb;
    float speck=grit(i.obj.xy*2241);
    float edge=smoothstep(.058,.073,length(i.obj.xy)+.002*speck);
    col=col*float3(1.64,1.71,1.69)+float3(.025,.038,.045);
    col=lerp(col,float3(.17,.14,.11),saturate(edge*(speck*.76+.22)));
    return float4(col+.016*speck,1);
   }
   ENDCG
  }
 }
}
