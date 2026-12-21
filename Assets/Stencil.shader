Shader "Archive/Stencil" {
Properties { _MainTex("Type",2D)="white"{} }
SubShader {Tags {"Queue"="Transparent" "RenderType"="Transparent"}
Pass {Blend SrcAlpha OneMinusSrcAlpha ZWrite Off ZTest LEqual Cull Off
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
#include "R19/Bogen26.cginc"
sampler2D _MainTex;
struct a {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;fixed4 col:COLOR;};
a vert(appdata_full v){a o;o.pos=UnityObjectToClipPos(v.vertex);
if(_Turning26>0)o.pos=mul(UNITY_MATRIX_VP,float4(bend26(mul(unity_ObjectToWorld,v.vertex).xyz),1));
o.uv=v.texcoord;o.col=v.color;return o;}
fixed4 frag(a i):SV_Target{return fixed4(i.col.rgb*.82,tex2D(_MainTex,i.uv).a);}
ENDCG
} } }
