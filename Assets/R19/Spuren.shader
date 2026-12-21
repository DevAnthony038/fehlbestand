Shader "Bau17/Spuren" {
 Properties {
  _Marks("Fasern",2D)="gray"{} _Layer("Dreck",2D)="gray"{} _Type("Spur",Float)=0 _Alpha("Dichte",Float)=1
 }
 SubShader{
  Tags{"Queue"="Transparent-36" "RenderType"="Transparent" "IgnoreProjector"="True"}
  Pass{
   Blend DstColor Zero
   ZWrite Off ZTest LEqual Offset -1,-1 Cull Off
   CGPROGRAM
   #pragma target 3.5
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   sampler2D _Marks,_Layer;
   float _Type,_Alpha;
   struct IO {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float3 wp:TEXCOORD1;};
   IO vert(appdata_base i){ IO o;o.pos=UnityObjectToClipPos(i.vertex);o.uv=i.texcoord;o.wp=mul(unity_ObjectToWorld,i.vertex).xyz;return o;}
   float4 frag(IO i):SV_Target{
    float2 q=i.uv*2-1;
    float2 uv=i.wp.xz+float2(-.37,.96)*i.wp.y;
    float3 c=tex2D(_Layer,uv*.72).rgb;
    float3 paint=tex2D(_Marks,uv*.58).rgb;
    float wear=tex2D(_Layer,uv*2.35).r;
    float edge=max(abs(q.x),abs(q.y));
    float a=1-smoothstep(.71,.99,edge);
    float3 t=1;
    if(_Type==0){
      float g=.48*max(abs(q.x),abs(q.y))+.52*length(q);
      t=float3(.82,.88,.92)*(1-smoothstep(.21,.98,g))*(.89+.22*c.g);
    }else if(_Type==1){
      float2 f=i.uv;
      float drip=tex2D(_Layer,float2(uv.x*3.3+uv.y*.1,uv.y*.09)).r;
      float rain=tex2D(_Marks,float2(uv.x*4.3+uv.y*.12,uv.y*.12)).g;
      float stain=smoothstep(.415,.736,.47*drip+.28*rain+.3*paint.r+.14*wear+.47*f.y-.3*abs(q.x)-.18);
      t=float3(.48,.69,.76)*(.43+.57*paint.g)*stain;
    }else if(_Type==2){
      float bleed=paint.r-paint.g+.3*c.r+.39*wear;
      float ring=smoothstep(.28,.62,bleed);
      float rr=length(q)+.55*(c.g-.36)+.18*(wear-.46);
      t=float3(.34,.62,.74)*ring*(1-smoothstep(.48,.98,rr))*(.76+.18*sin(22*rr)+.46*c.g);
    }else if(_Type==3){
      float run=tex2D(_Marks,i.uv*float2(.45,11.44)).r;
      t=float3(.62,.67,.68)*saturate(.51*run+.53*c.r+.46*paint.r-.13)*(.82+.21*sin(202*i.uv.y));
    }else{
      float rim=length(q)+.09*(wear-.44);
      float pool=smoothstep(.08,.51,c.g)*smoothstep(.2,.48,paint.g);
      t=float3(.43,.39,.33)*(1-smoothstep(.74,.97,rim+paint.r*.22))*(.83*pool+.5);
    }
    return float4(saturate(1-t*(a*_Alpha)),1);
   }
   ENDCG
  }
 }
}
