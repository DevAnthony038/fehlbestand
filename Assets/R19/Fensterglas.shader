Shader "Fehlbestand/Leseglas" {
 SubShader {
  Tags {"Queue"="Transparent+8" "RenderType"="Transparent"}
  Blend SrcAlpha OneMinusSrcAlpha
  ZWrite Off
  Pass{
   CGPROGRAM
   #pragma vertex vertexOptik
   #pragma fragment pixelOptik
   #include "UnityCG.cginc"
   struct P {float4 pos:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;};
   P vertexOptik(float4 vertex:POSITION,float3 n:NORMAL){
    P o;o.pos=UnityObjectToClipPos(vertex);o.p=mul(unity_ObjectToWorld,vertex).xyz;o.n=UnityObjectToWorldNormal(n);return o;
   }
   fixed4 pixelOptik(P p):SV_Target{
     float3 v=normalize(_WorldSpaceCameraPos-p.p),n=normalize(p.n);
     float3 r=reflect(-v,n);float edge=pow(1-saturate(dot(n,v)),3);
     float spec=pow(saturate(dot(r,normalize(float3(.41,.4,.78)))),24);
     float glint=pow(saturate(dot(r,normalize(float3(.18,.61,.8)))),54);
     return fixed4(float3(.038,.101,.113)+float3(.223,.137,.084)*spec+float3(.72,.59,.36)*glint,.522+.35*edge+.12*spec);
   }
   ENDCG
  }
 }
}
