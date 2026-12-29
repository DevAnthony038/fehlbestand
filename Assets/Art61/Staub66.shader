Shader "Bau17/Staub66" {
 Properties { _Kontakt("Kontaktschatten",2D)="white"{} }
 SubShader {
  Tags{"Queue"="Geometry+110" "RenderType"="Transparent" "DisableBatching"="True"}
  Pass {
   Blend DstColor Zero
   ZWrite Off
   Offset -1,-1
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   sampler2D _Kontakt;
   struct V {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
   V vert(appdata_base v){V o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord;return o;}
   fixed4 frag(V i):SV_Target {return fixed4(tex2D(_Kontakt,i.uv).rrr,1);}
   ENDCG
  }
 }
}
