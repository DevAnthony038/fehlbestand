Shader "Archive/Tropfen28" {
Properties {
 _RippleAge("Wellenalter",Float)=-1
 _ImpactXZ("Auftreffpunkt",Vector)=(0,0,0,0)
}
SubShader {
 Tags {"Queue"="Transparent+5" "RenderType"="Transparent"}
 Pass {
  ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "UnityCG.cginc"
  #include "../R19/Taschenlicht27.cginc"
  float _RippleAge;
  float3 _ImpactXZ;
  struct a {float4 pos:SV_POSITION; float3 world:TEXCOORD0; float3 normal:TEXCOORD1; float2 uv:TEXCOORD2;};
  a vert(appdata_base v){
   a o;o.pos=UnityObjectToClipPos(v.vertex);o.world=mul(unity_ObjectToWorld,v.vertex).xyz;
   o.normal=UnityObjectToWorldNormal(v.normal);o.uv=v.texcoord;return o;
  }
  fixed4 frag(a i):SV_Target{
   float3 n=normalize(i.normal);
   float3 view=normalize(_WorldSpaceCameraPos-i.world);
   float mains=NetzLampe27(float3(0,2.65,8));
   float torch=Torch27(i.world,n);
   if(_RippleAge<0){
    float gleam=pow(1-saturate(dot(n,view)),2.3);
    return float4(float3(.65,.75,.77)*(.20+.80*gleam)*(mains+.61*torch),(.13+.54*gleam)*saturate(mains+torch));
   }
   float r=distance(i.world.xz,_ImpactXZ.xz);
   float t=_RippleAge;
   float wave=1-smoothstep(.0012,.0054,abs(r-(.004+t*.274)));
   float echo=1-smoothstep(.0011,.0043,abs(r-(.003+max(0,t-.069)*.235)));
   float border=1-smoothstep(.120,.136,length((i.uv-.5)*.286));
   float opacity=(wave+echo*.52*step(.069,t))*(1-smoothstep(.11,.54,t))*border;
   float gleam=.24+.76*pow(1-saturate(dot(n,view)),.72);
   return float4(float3(.71,.81,.82)*(.45+.55*gleam),opacity*(mains*.62+torch*.45)*gleam*.48);
  }
  ENDCG
 }
}
}
