Shader "Hidden/Bau17/Strahltiefe"{
SubShader{
 Tags {"RenderType"="Opaque"}
 Pass{
  ZWrite On ZTest LEqual Cull Off
  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "UnityCG.cginc"
  struct IO {float4 pos:SV_POSITION;float depth:TEXCOORD0;};
  IO vert(appdata_base i){
   IO o;
   o.pos=UnityObjectToClipPos(i.vertex);
   o.depth=-UnityObjectToViewPos(i.vertex).z/16;
   return o;
  }
  float frag(IO i):SV_Target{return i.depth;}
  ENDCG
 }
}
}