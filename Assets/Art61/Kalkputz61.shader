Shader "Bau17/Kalkputz61" {
Properties {
 _Wall("Beton",2D)="gray"{} _WallR("Beton Rauheit",2D)="gray"{}
 _WallN("Normalen",2D)="bump"{} _Plaster("Putz",2D)="gray"{}
 _Paint("Deckfarbe",2D)="gray"{} _Color("Sockel",Color)=(.35,.41,.35,1)
}
SubShader {
 Tags { "RenderType"="Opaque" }
 Pass {
 CGPROGRAM
 #pragma target 3.5
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 #include "../R19/Licht19.cginc"
 sampler2D _Wall,_WallR,_WallN,_Plaster,_Paint;
 float4 _Color;
 struct V {float4 pos:SV_POSITION; float3 p:TEXCOORD0; float3 n:TEXCOORD1;float2 uv:TEXCOORD2;};
 V vert(appdata_base a){
   V o;o.pos=UnityObjectToClipPos(a.vertex);o.p=mul(unity_ObjectToWorld,a.vertex).xyz;
   o.n=UnityObjectToWorldNormal(a.normal);o.uv=a.texcoord;return o;
 }
 float4 frag(V i):SV_Target {
   float3 p=i.p,eye=_WorldSpaceCameraPos-p,n=normalize(i.n);
   float2 uv=i.uv;
   float y=p.y-(p.z>30?5.02:0);
   float2 a=uv*.459+float2(.21,.03);
   float3 grain=tex2D(_Wall,a).rgb;
   float3 fine=tex2D(_Plaster,uv*.78).rgb;
   float3 wear=tex2D(_Paint,uv*.38).rgb;
   float3 bulk=tex2D(_Wall,uv*.241+float2(.58,.42)).rgb;
   float water=tex2D(_Plaster,uv*float2(.77,.136)+.63).g;
   float mottling=(fine.g-.835)*1.04+(grain.r-.32)*.62+(bulk.r-.32)*.58;
   float breakage=smoothstep(.038,.26,(wear.r-wear.g)*.38+(.38-grain.r)*.74+(.8-fine.g)*1.06);
   float band=y+.014*(grain.g-.4)+.002*fine.g;
   float aa=max(.0016,fwidth(band));
   float trim=1-smoothstep(.009-aa,.012+aa,abs(band-1.144));
   float3 upper=float3(.633,.595,.496)+mottling*.84;
   float3 lower=_Color.rgb*(.82+mottling);
   float3 shade=lerp(lower,upper,smoothstep(1.093-aa,1.093+aa,band));
   shade=lerp(shade,float3(.217,.238,.18),trim);
   float3 base=lerp(shade,grain*1.12,breakage*.84);
   float grime=saturate((.82-water)*2.85)*smoothstep(1.7,3,y);
   base*=1-.19*grime-.23*(1-smoothstep(.015,.24,y));
   if(p.z<.01){
     float edge=1-smoothstep(.51,.96,-p.z);
     float anchor=length(float2(abs(p.x)-.3475,abs(frac((p.y-.222)/1.16+.5)-.5)*1.16));
     base*=1-.33*(1-smoothstep(.058,.18,anchor))*(1-edge);
   }
   float3 texn=tex2D(_WallN,a).rgb*2-1;
   float3 tangent=normalize(cross(float3(0,1,0),n));
   float3 ns=normalize(n+.226*(tangent*texn.x+float3(0,texn.y,0)));
   float rough=saturate(tex2D(_WallR,a).r+.11);
   if(_Probe>.5)return float4(base,1);
   float3 src=roomLamp(p);
   float3 color=base*roomLight(p,ns,eye,src,1-rough,.43);
   return float4(lerp(color,float3(.044,.062,.06)*NetzLampe27(src),1-exp(-length(eye)*.016)),1);
 }
 ENDCG
 }
 UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
}
}