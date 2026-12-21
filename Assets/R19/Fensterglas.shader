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
     return fixed4(float3(.018,.035,.038)+float3(.192,.138,.09)*spec+float3(.61,.50,.33)*glint,saturate(.725+.25*edge+.09*spec));
   }
   ENDCG
  }
 }
}
