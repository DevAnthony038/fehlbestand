Shader "Hidden/Schacht/Tiefe"{
SubShader{Pass{
 Cull Back ZWrite On
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 struct IO {float4 pos:SV_POSITION;float depth:TEXCOORD0;};
 IO vert(appdata_base i){
  IO o;o.pos=UnityObjectToClipPos(i.vertex);
  o.depth=(_WorldSpaceCameraPos.y-mul(unity_ObjectToWorld,i.vertex).y)/12;
  return o;
 }
 float4 frag(IO i):SV_Target{return i.depth;}
 ENDCG
}}
}
