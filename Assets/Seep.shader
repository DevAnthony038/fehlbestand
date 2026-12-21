Shader "Archive/Seep" {
Properties{_MainTex("Detail",2D)="white"{}}
SubShader{ Tags{"Queue"="Transparent" "RenderType"="Transparent"} Pass{ ZWrite Off Blend DstColor Zero
CGPROGRAM
#pragma vertex vert_img
#pragma fragment frag
#include "UnityCG.cginc"
sampler2D _MainTex;
fixed4 frag(v2f_img i):SV_Target{return tex2D(_MainTex,i.uv);}
ENDCG
}}}
