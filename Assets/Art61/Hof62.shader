Shader "Bau17/Hof62" {
 Properties {
  _Wall("Beton",2D)="gray"{} _WallR("Rauheit",2D)="gray"{}
  _WallN("Beton Normal",2D)="bump"{} _Plaster("Kalk",2D)="gray"{}
  _Paint("Anstrich",2D)="gray"{} _Metal("Stahl",2D)="gray"{}
  _MetalR("Stahl Rauheit",2D)="gray"{} _Plank("Schalbrett",2D)="gray"{}
  _Zeichen("Schablone",2D)="black"{} _Color("Sockel",Color)=(.35,.41,.35,1)
  _Slot("Teil",Float)=0
 }
 SubShader {
  Tags{"RenderType"="Opaque" "DisableBatching"="True"}
  Pass {
  CGPROGRAM
  #pragma target 3.5
  #pragma vertex vert
  #pragma fragment frag
  #include "UnityCG.cginc"
  #include "../R19/Licht19.cginc"
  sampler2D _Wall,_WallR,_WallN,_Plaster,_Paint,_Metal,_MetalR,_Plank,_Zeichen;
  float4 _Color;
  float _Slot;
  struct V { float4 pos:SV_POSITION; float3 p:TEXCOORD0; float3 n:TEXCOORD1;
   float2 uv:TEXCOORD2; float3 model:TEXCOORD3; float edge:TEXCOORD4; float4 paint:COLOR; };
  V vert(appdata_full a){
   V o;o.pos=UnityObjectToClipPos(a.vertex);o.p=mul(unity_ObjectToWorld,a.vertex).xyz;
   o.n=UnityObjectToWorldNormal(a.normal);o.uv=a.texcoord;o.model=a.vertex.xyz;
   o.edge=a.texcoord1.x;o.paint=a.color;return o;
  }
  float4 frag(V i):SV_Target {
   float3 p=i.p,n=normalize(i.n),eye=_WorldSpaceCameraPos-p;
   float3 src=roomLamp(p);
   float2 uv=i.uv;
   float3 paint=tex2D(_Paint,uv*.76).rgb;
   float fine=tex2D(_Plaster,uv*3.1).r;
   float3 metal=tex2D(_Metal,uv*1.64).rgb;
   float wood=tex2D(_Plank,uv*float2(.7,1.43)).g;
   float3 base=i.paint.rgb,ns=n;
   float occ=1,rough=.72,spec=.33;
   float tag=floor(i.paint.a*255+.5);
   float3 q=i.model;
   float height=p.y-5.028;
   float3 lamp=float3(20.084,6.928,40.184);
   float3 d=lamp-p;
   float dist=length(d);
   float on=NetzLampe27(lamp);
   if(tag==13){
    float4 lens=float4(1,.766,.427,1);
    float cyl=.5+.5*cos(q.x*800);
    float radial=saturate(1-length((p.xy-lamp.xy)*float2(11.9,6.3)));
    float v=saturate(dot(n,normalize(eye)));
    float3 emission=lens.rgb*(.613+.206*v+.143*cyl+.59*radial+.14*fine);
    return float4(lerp(.45*base*Torch27(p,n),emission,on),1);
   }
   if(_Slot==1){
    float2 a=uv*.459+float2(.21,.03);
    float3 grain=tex2D(_Wall,a).rgb;
    float3 bulk=tex2D(_Wall,uv*.241+float2(.58,.42)).rgb;
    float3 plaster=tex2D(_Plaster,uv*.78).rgb;
    float water=tex2D(_Plaster,uv*float2(.77,.136)+.63).g;
    float mottling=(plaster.g-.835)*1.12+(grain.r-.32)*.65+(bulk.r-.32)*.71;
    float breakage=smoothstep(.028,.22,(paint.r-paint.g)*.42+(.38-grain.r)*.79+(.8-plaster.g)*1.18);
    float band=height+.008+.014*(grain.g-.4)+.003*fine;
    float aa=max(.0015,fwidth(band));
    float3 upper=float3(.628,.59,.489)+mottling*.86;
    float3 shade=lerp(_Color.rgb*(.82+mottling),upper,smoothstep(1.093-aa,1.093+aa,band));
    shade=lerp(shade,float3(.217,.238,.18),1-smoothstep(.009-aa,.012+aa,abs(band-1.144)));
    base=lerp(shade,grain*1.13,breakage*.86);
    if(tag==11||tag==12){
     float seam=abs(frac((q.y+.024)*6.46+.5)-.5)/6.46;
     float boards=smoothstep(.001,.006,seam);
     float hole=length(float2(abs(frac((q.x+.23)*1.92)-.5)/1.92,q.y-1.547));
     base=(.144+grain*.59+bulk*.4)*float3(1,.966,.879)*(.73+.234*wood+.137*boards);
     base*=1-.65*(1-smoothstep(.009,.021,hole));
     if(tag==12)base*=.59;
    }
    // The brush mask follows the actual front face. No superimposed decal plane.
    float2 mark=(q.xy-float2(-1.981,.032))/.438;
    float mask=tex2D(_Zeichen,mark*float2(.5,1)).r;
    if(abs(q.z+.351)<.0005&&q.x<-1.062&&all(mark>0)&&all(mark<float2(2,1))){
     float opacity=saturate(.79-.76*breakage+(fine-.79)*2+(grain.r-.28)*.91);
     base=lerp(base,float3(.318,.277,.197)*(.55+grain),mask*opacity);
    }
    base*=1-.21*saturate((.82-water)*3.3)*smoothstep(1.51,2.91,height);
    float3 texn=tex2D(_WallN,a).rgb*2-1;
    float3 r=abs(n.y)<.9?float3(0,1,0):float3(0,0,1);
    ns=normalize(n+.24*(normalize(cross(r,n))*texn.x+r*texn.y));
    rough=saturate(tex2D(_WallR,a).r+.09);
    occ*=.67+.33*smoothstep(0,.185,min(p.x-19.42,22.28-p.x));
    occ*=.56+.44*smoothstep(0,.18,abs(q.y-1.132)+abs(q.z+.351));
    occ*=.67+.33*smoothstep(0,.176,2.79-height);
    float2 cap=abs(q.xy-float2(-.014,1.271))-float2(.53,.107);
    if(tag==11)occ*=.43+.57*smoothstep(.0,.031,max(cap.x,cap.y));
   }else{
    float s=tex2D(_MetalR,uv*1.35).r;
    float salt=saturate(.34+1.57*(fine-.76)+.57*wood);
    float chip=saturate((paint.r-paint.g)*2.54-.085);
    float scuff=saturate(i.edge*salt*2.98);
    float rust=saturate((.18+i.edge*1.76)*chip+(.57-fine)*.62);
    float3 scraped=.29+.61*metal;
    if(tag==2){
     base*=.363+metal.g*.33+paint.g*.65+fine*.308;
     base=lerp(base,scraped,scuff*.54);
     base=lerp(base,float3(.49,.253,.127)*(.58+wood),rust*.93);
     rough=.78-.24*scuff+.12*rust;
    }else if(tag==3||tag==4){
     base*=.42+metal*.89+wood*.27;
     base=lerp(base,float3(.405,.237,.151)*(.67+wood),rust*.73);
     base+=.167*scuff;
     rough=.281+.42*s-.136*scuff;
     spec=tag==4?.81:.67;
    }else if(tag==7){rough=.92;spec=.08;}
    float h=metal.g*.48+fine*.35+paint.r*.21;
    float3 a=cross(ddy(p),n),b=cross(n,ddx(p));
    float det=dot(ddx(p),a);
    float3 slope=sign(det)*(ddx(h)*a+ddy(h)*b)/max(.0000003,abs(det));
    ns=normalize(n-clamp(slope*.00125,-.123,.123));
    if(_Slot==2){
     float2 xy=q.xy;
     // Streaks follow the door, on both painted faces. Worn metal stays at the wheel and dogs.
     float2 runoffUV=xy*float2(5.3,.46)+float2(.21,.57);
     float stream=tex2D(_Paint,runoffUV).g;
     float fleck=tex2D(_Plaster,xy*7.2).r;
     float rim=abs(length(xy-float2(.032,-.038))-.158);
     float shoe=abs(abs(xy.x)-.554)+.42*abs(abs(xy.y)-.219);
     float rub=1-smoothstep(.008,.066,min(rim,shoe));
     float bottom=1-smoothstep(-1.10,-.62,xy.y);
     float stain=smoothstep(.48,.81,stream+.14*fleck)*(.19+.45*bottom);
     float loss=saturate((.54-fleck)*2.1+salt*.46)*saturate(rub+i.edge+.5*bottom);
     base*=1-.43*stain;
     base=lerp(base,float3(.36,.195,.093)*(.58+wood),loss*.68);
     base=lerp(base,scraped,rub*scuff*.49);
     rough=saturate(rough+.16*stain-.18*rub);
     float2 border=float2(.647,1.117)-abs(xy);
     occ*=.66+.34*smoothstep(0,.112,min(border.x,border.y));
     float ring=length(xy-float2(.032,-.038));
     float shade=1-smoothstep(.011,.038,abs(ring-.157));
     if(q.z>-.126&&q.z<0)occ*=1-.22*shade;
     if(abs(q.z)<.098){
      float edge=abs(abs(xy.y)-.219);
      occ*=.79+.21*smoothstep(.02,.053,edge);
      float bar=abs(q.x+.338);
      if(abs(q.y)<.971&&q.z<0)occ*=.76+.24*smoothstep(.007,.047,bar);
     }
    }
   }
   occ*=.62+.38*smoothstep(.008,.245,height);
   if(_Probe>.5)return float4(base,1);
   float3 light=roomLight(p,ns,eye,src,1-rough,spec);
   float3 ld=normalize(d);
   float key=saturate(dot(ns,ld));
   float shine=pow(saturate(dot(ns,normalize(ld+normalize(eye)))),13+87*(1-rough));
   float cone=1-smoothstep(.08,.55,-ld.y);
   float power=on*(.19+.81*cone)/( .244+dist*dist );
   float visible=1-smoothstep(40.76,40.89,p.z);
   light+=float3(1,.646,.337)*visible*power*(.136+.567*key+.52*spec*shine);
   float3 color=base*light*occ;
   return float4(lerp(color,float3(.044,.062,.06)*NetzLampe27(src),1-exp(-length(eye)*.016)),1);
  }
  ENDCG
  }
  UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
 }
}
