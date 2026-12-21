Shader "Archive/Stencil" {
Properties { _MainTex("Type",2D)="white"{} [PerRendererData] _UVOnly38("UV Ink",Float)=0 }
SubShader {Tags {"Queue"="Transparent" "RenderType"="Transparent"}
Pass {Blend SrcAlpha OneMinusSrcAlpha ZWrite Off ZTest LEqual Cull Off
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
#include "R19/Bogen26.cginc"
#include "R19/Taschenlicht27.cginc"
sampler2D _MainTex;
float _UVOnly38,_Probe;
struct a {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;fixed4 col:COLOR;float3 world:TEXCOORD1;};
a vert(appdata_full v){a o;o.pos=UnityObjectToClipPos(v.vertex);
if(_Turning26>0)o.pos=mul(UNITY_MATRIX_VP,float4(bend26(mul(unity_ObjectToWorld,v.vertex).xyz),1));
o.uv=v.texcoord;o.col=v.color;o.world=mul(unity_ObjectToWorld,v.vertex).xyz;return o;}
fixed4 frag(a i):SV_Target{
float3 n=normalize(_WorldSpaceCameraPos-i.world);
float lit=_UVOnly38>.5?smoothstep(.04,.66,UV27(i.world,n)):max(NetzWand27(i.world),saturate(Torch27(i.world,n)));
if(_Probe>1.5)lit=_UVOnly38>.5?0:1;
return fixed4(i.col.rgb*.82,tex2D(_MainTex,i.uv).a*lit);}

ENDCG
} } }
