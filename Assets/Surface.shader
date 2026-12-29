Shader "Archive/Surface" {
Properties { _MainTex("Maps",2D)="white"{} _Detail("Secondary",2D)="white"{} _Color("Tint",Color)=(1,1,1,1) _Rough("Roughness",Float)=.8 _Kind("Type",Float)=0 }
SubShader { Tags{"RenderType"="Opaque" "DisableBatching"="True"} Pass {
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
sampler2D _MainTex,_Detail;
float4 _Color,_Wear,_FlurFlackern26;float _PowerStage,_Switch,_Kind,_Rough,_Dim,_Probe,_BunkerAus27;
#include "R19/Taschenlicht27.cginc"
struct A { float4 pos:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;float2 uv:TEXCOORD2;float3 obj:TEXCOORD3;float3 size:TEXCOORD4;float edge:TEXCOORD5;float3 face:TEXCOORD6;float4 stock:COLOR; };
A vert(appdata_full v){ A o;o.stock=v.color;o.face=abs(v.normal);o.edge=v.texcoord1.x;o.pos=UnityObjectToClipPos(v.vertex);o.p=mul(unity_ObjectToWorld,v.vertex).xyz;o.n=UnityObjectToWorldNormal(v.normal);o.uv=v.texcoord;o.obj=v.vertex.xyz;
 o.size=float3(length(unity_ObjectToWorld._m00_m10_m20),length(unity_ObjectToWorld._m01_m11_m21),length(unity_ObjectToWorld._m02_m12_m22));return o; }
float3 bulb(float3 p,float3 n,float3 loc,float cool){
 float3 v=loc-p;float d=dot(v,v);
 return NetzLampe27(loc)*lerp(float3(1,.68,.38),float3(.59,.79,.81),cool)*(.06+.94*saturate(dot(n,normalize(v))))*2.35/(.78+d);
}
fixed4 frag(A i):SV_Target {
 float3 n=normalize(i.n),p=i.p,v=_WorldSpaceCameraPos-p;
 float dist=length(v);
 float mains=NetzWand27(p);
 float torch=Torch27(p,n);
 float3 uvCast=float3(.54,.16,1.26)*UV27(p,n);
 bool wing=p.x>12.2&&p.x<22.3&&p.z<17.16&&p.z>5.65&&p.y<0.14;
 if(_Kind==19||_Kind==20||_Kind==21){
  float3 source=p.x<12.2?float3(10,.94,19):p.x<17?float3(14.76,-.35,14.04):p.z>11?float3(19.6,-.38,14.2):float3(19.6,-.35,8.5);
  if(p.z>=17.2&&p.x>12)source=float3(14.8,-.4,19);
  float3 light=float3(.14,.155,.14)*mains+bulb(p,n,source,p.x>17&&p.z>11)*1.25;
  float3 stock=tex2D(_MainTex,i.uv).rgb;
  if(_Kind==20){
   float2 q=min(i.uv,1-i.uv);
   float wear=1-smoothstep(.001,.03,min(q.x,q.y));
   stock*=float3(.94,.91,.84)*(1-.115*wear);
   light+=.15*mains;
  }
  return float4(_Probe>1.5?stock*_Color.rgb:stock*(min(1.28,light+torch*.79)+uvCast),1);
 }
 float2 uv=abs(n.y)>.65?p.xz/3:float2((abs(n.x)>.65?p.z:p.x)/3,p.y/3);
 float3 obj=i.obj*i.size;
 float2 seed=frac(i.size.xz*float2(7.538,2.77)+i.size.y*.32);
 if(_Kind==2||_Kind>=10){
   float2 local=i.face.y>.65?obj.zx:(i.face.x>.65?obj.zy:obj.xy);
   uv=local/(_Kind==10?1.32:1.88)+seed;
   if(_Kind==2){uv+=_Wear.xy;if(_Wear.z>.5)uv=i.uv+_Wear.xy;}
   if(_Kind==11)uv=i.uv;
   if(_Kind==14)uv=i.obj.zy*float2(.987,.988)+.5;
 }
 if(_Kind==12){
  float4 stock=tex2D(_MainTex,i.uv);
  clip(stock.a-.52);
  return float4((_Probe>1.5?stock.rgb*_Color.rgb:stock.rgb*(.65*mains+.65*torch+uvCast)),1);
 }
 if(_Kind==13){
  float3 r=reflect(-normalize(v),n);
  float shine=pow(saturate(dot(r,normalize(float3(0,2.65,8)-p))),36);
  return float4(float3(.092,.135,.134)+.42*shine+.21*pow(1-saturate(dot(n,normalize(v))),3),1);
 }
 if(_Kind==9)return float4(tex2D(_MainTex,i.uv).rgb*(_Probe>1.5?_Color.rgb:(.85*mains+.56*torch+uvCast)),1);
 if(_Kind==5)uv=uv*.67;
 if(_Kind==6)uv=uv*float2(.74,1.0);
 if(_Kind==7)uv=uv*1.52;
 if(_Kind==8)uv=uv*.81;
 if(_Kind==1){
   uv.x=uv.x*.81+(p.x<0?.342:0);
 }
 
 if(_Kind==4)return float4(tex2D(_MainTex,i.uv).rgb*(_Probe>1.5?_Color.rgb:(.8*mains+.65*torch+uvCast)),1);
 float cutoff=5+6*_PowerStage;
 float power=1-.72*(1-smoothstep(1.65,2.4,abs(p.x)))*smoothstep(cutoff-1,cutoff+1,p.z)*(1-smoothstep(22,23,p.z));
 if(_Kind==3)return float4(_Color.rgb*(NetzLampe27(p)*power*(1-_Switch*.78*step(distance(p,float3(0,2.65,2)),.49)-_Dim*step(distance(p,float3(0,2.65,14)),.49))+.18*(1-NetzLampe27(p))*torch),1);
 float3 tex=tex2D(_MainTex,uv).rgb;
 // Crossfade opposing half tiles over the repeat borders. Course heights stay registered.
 if(_Kind==1||(_Kind>=5&&_Kind<=8)||_Kind==2||_Kind==10){
  float2 nearBorder=abs(frac(uv+.5)-.5);
  float2 weight=1-smoothstep(.006,.115,nearBorder);
  float offset=_Kind==1?6./13.:.5;
  float3 other=tex2D(_MainTex,uv+float2(.5,0)).rgb;
  float3 upper=tex2D(_MainTex,uv+float2(0,offset)).rgb;
  float3 corner=tex2D(_MainTex,uv+float2(.5,offset)).rgb;
  tex=lerp(lerp(tex,other,weight.x),lerp(upper,corner,weight.x),weight.y);
  if(_Kind==1||_Kind==7){
    float blend=smoothstep(.03,.81,.45+.43*sin(uv.x*4.29+uv.y*1.35)+.12*sin(uv.x*13.9-uv.y*6.66));
    float3 alt=tex2D(_MainTex,float2(1-uv.x,uv.y+offset)).rgb;
    tex=lerp(tex,alt,.63*blend*(1-weight.x)*smoothstep(.006,.087,abs(frac(uv.y+offset+.5)-.5)));
  }
 }
 if(_Kind==7)tex*=.87+.16*tex2D(_Detail,uv*2.39).rgb;
 if(_Kind==0&&n.y>.95){
  float track=tex2D(_Detail,uv*float2(.64,.74)+.37).g;
  float zone=tex2D(_Detail,uv*.29).g;
  float margin=1-smoothstep(1.1,1.88,abs(p.x));
  if(abs(p.x)>2)margin=smoothstep(.04,.7,abs(abs(p.x)-7));
  tex*=saturate(.58*track+.42*zone+.09)*(.69+.31*margin);
  tex+=.055*margin*margin;
 }
 if(_Probe>1.5)return float4(tex*_Color.rgb,1);
 if(_Probe>.5)return float4(tex,1);
 float3 base=tex*_Color.rgb;
 if(_Kind==15){
  float2 q=i.face.z>.6?obj.xy:i.face.y>.6?obj.xz:obj.zy;
  float grain=tex2D(_MainTex,q*.91).g;
  float3 patina=tex2D(_Detail,q*.73+.22).rgb;
  float wear=saturate(i.uv.x*(grain*2-.78)+max(0,patina.r-patina.g-.1)*2);
  if(i.uv.y==10)return float4(float3(1,.87,.6)*(mains+.55*torch),1);
  base=lerp(i.stock.rgb,float3(.65,.54,.39),wear*.65)*(.67+.48*grain)*i.stock.a;
  tex.g=grain;
 }
 if(_Kind==11&&p.z>22.66&&abs(p.x)<1.6){
   float pit=tex2D(_Detail,uv*2.7).g;
   base=lerp(base, dot(base,float3(.3,.59,.11)).xxx,.48)*(.64+.36*smoothstep(0,.14,i.edge));
   base*=.91+.09*pit;
 }
 
 if(_Kind==2||_Kind==14){
   float rim=min(min((.5-abs(i.obj.x))*i.size.x+i.face.x,(.5-abs(i.obj.y))*i.size.y+i.face.y),(.5-abs(i.obj.z))*i.size.z+i.face.z);
   base=lerp(base,float3(.53,.43,.32),.58*saturate((.008-rim)*160+tex.g-.74));
   base=lerp(base,float3(.32,.147,.068),.74*saturate((tex.r-tex.g-.06)*4));
 }
 if(_Kind==18){
   float category=round(i.stock.a*255);
   float2 coord=i.uv+float2(.23,.71);
   float3 steel=tex2D(_MainTex,coord*.78).rgb;
   float3 wood=tex2D(_Detail,coord*float2(.42,1.14)).rgb;
   tex=category==1?wood:steel;
   base=i.stock.rgb*(category==1?.56+wood.g:category==2?.89+.23*steel.g:.65+.76*steel.g);
   if(category==3)base+=float3(.16,.108,.064)*smoothstep(.17,.31,steel.r-steel.g);
 }
 float relief=tex.g;
 float3 dp=ddx(p),dq=ddy(p);
 float3 r1=cross(dq,n),r2=cross(n,dp);
 float det=dot(dp,r1);
 float3 bump=sign(det)*(ddx(relief)*r1+ddy(relief)*r2)/max(.000001,abs(det));
 float3 surf=normalize(n-clamp(bump*.004,-.18,.18));
 float3 l=float3(.071,.092,.087)*mains;
 if(wing){
  float3 location=p.x<17?float3(14.76,-.35,14.04):p.z>11?float3(19.6,-.38,14.2):float3(19.6,-.35,8.5);
  l+=.055*mains+bulb(p,surf,location,step(17,p.x)*step(11,p.z))*1.15;
 }else if(p.x>30){
 l=float3(.075,.101,.117)+bulb(p,surf,float3(40,2.51,6.37),0)*.89;
 }else if(p.x<7.16)l+=bulb(p,surf,float3(p.x<0?-4.5:4.5,2.62,p.z<8.5?5:p.z<15?12:19),step(15,p.z));
 else if(p.z>20.85&&p.x>12)l+=bulb(p,surf,float3(14.86,-.36,23.74),0)*1.47+bulb(p,surf,float3(19.65,-.36,23.74),1)*1.46;
 else l+=bulb(p,surf,float3(14.8,-.4,19),0)+bulb(p,surf,float3(9,1,19),1)*.49;
 float flur=FlurEinfluss27(p);
 if(flur>.001){
  float3 direct=0,scatter=0;
  [unroll]for(int j=0;j<4;j++){
   float z=2+j*6,dz=p.z-z;
   float3 fixture=float3(0,2.65,z);
   float glow=1-_FlurFlackern26.y*step(abs(z-_FlurFlackern26.x),.25);
   direct+=bulb(p,surf,fixture,fmod(j,2))*glow;
   scatter+=NetzLampe27(fixture)*glow*lerp(float3(1,.70,.42),float3(.66,.83,.88),fmod(j,2))*.072/(1+.095*dz*dz+.14*p.x*p.x);
  }
  l=lerp(l,direct+scatter,flur);
 }
 float endLight=(1-smoothstep(1.70,2.05,abs(p.x)))*smoothstep(20.65,22.12,p.z);
 l+=bulb(p,n,float3(-1.32,2.36,22.12),.62)*(1.05*endLight);
 l*=1-_Dim*saturate(1-distance(p,float3(0,2.6,14))*.225);
 l*=1-_Switch*.57*saturate(1-distance(p,float3(0,2.6,2))*.18);
 if(p.x>16.9&&p.z>22){
   l+=bulb(p,surf,float3(19.13,-.65,24.76),.08)*.83;
   l+=bulb(p,surf,float3(21.26,-1.85,23.23),0)*.56;
   if(p.z>26.4)l+=mains*float3(.13,.15,.16);
   if(p.y>4.5)l+=mains*float3(.17,.21,.23);
 }
 if(p.x<30)l*=.89;
 float lit=Torch27(p,surf);
 l+=float3(.94,.94,.83)*lit;
 float ground=p.x>30?0:p.x<7.15?0:p.x>12.5?-3:-(p.x-7.4)*.585;
 float ao=lerp(.5,1,smoothstep(0,.46,p.y-ground)+abs(n.y)*.86);
 if(abs(n.y)>.8 && abs(p.x)<1.9)ao*=.59+.41*smoothstep(0,.56,1.9-abs(p.x));
 if((_Kind==1)&&abs(n.y)<.2){
  float band=p.y-ground+.018*(tex.r-.7);
  float limit=.73;
  band+=(.75-tex.g)*.068;
  float3 paint=_Kind==1?float3(.61,.645,.59):float3(.46,.51,.56);
  base*=lerp(float3(1,1,1),paint,(1-smoothstep(limit,limit+.01,band))*smoothstep(.48,.73,tex.g));
  base*=1-.56*(1-smoothstep(.011,.014,abs(band-limit-.04)));
 }
 if(_Kind==1||(_Kind>=5&&_Kind<=8)){
   float grime=1-smoothstep(.02,.63,p.y-ground+.4*tex.g-.32);
   base*=1-float3(.42,.38,.32)*grime;
   float gap=min(abs(abs(p.x)-7),min(abs(p.z-7.7),abs(p.z-14.7)));
   if(abs(n.x)>.8)gap=min(abs(p.z-7.7),min(abs(p.z-14.7),abs(p.z-21.7)));
   if(abs(n.z)>.8)gap=abs(abs(p.x)-7);
   ao*=.66+.34*smoothstep(0,.52,gap);
 }
 float gloss=1-_Rough;
 float shine=pow(saturate(dot(surf,normalize(v))),12+gloss*68);
 l+=gloss*shine*(.09*mains+.44*lit);
 if(n.y>.9 && (abs(p.y)<.06||abs(p.y+3)<.03)){
  float2 desk=p.x< -2?float2(-6.48,5):p.x<2?float2(-1.39,2.7):p.x<10?float2(6.43,12):float2(16.32,19);
  float2 edge=abs(p.xz-desk)-float2(.37,.95);
  ao*=.52+.48*smoothstep(-.05,.42,max(edge.x,edge.y));
  float2 bed=abs(p.xz-float2(-4.1,7.14))-float2(1.55,.40);
  ao*=.37+.63*smoothstep(-.04,.46,max(bed.x,bed.y));
 }
 if(_Kind==0&&n.y>.95&&abs(p.y)<.06){
   float2 nearLeak=(p.xz-float2(-1.43,8.32))*float2(2.44,1.69);
   float water=1-smoothstep(.84,1.04,length(nearLeak)+.14*sin(p.z*14+p.x*11)+.24*(tex.g-.51));
   base*=1-water*.59;
   float3 reflected=reflect(-normalize(v),surf);
   l+=mains*water*(.29+1.6*pow(saturate(dot(reflected,normalize(float3(0,2.65,8)-p))),23));
 }
 // The inspection camera sits below the playable floors. Scene wood and metal
 // brought to the bench use the same warm key as their moving neighbours.
 if(p.y< -75){
   float3 key=normalize(float3(-.36,.68,-.9));
   float diffuse=.36+.94*saturate(dot(key,surf));
   float spec=pow(saturate(dot(surf,normalize(key+normalize(v)))),27);
   return float4(base*diffuse*float3(1,.947,.848)+gloss*spec*.19,1);
 }
 float3 col=base*l*ao*lerp(.54,1,power);
 if(_Kind==15){
   float3 halfV=normalize(normalize(v)+normalize(float3(19.13,-.65,24.76)-p));
   col+=mains*float3(.34,.27,.18)*pow(saturate(dot(halfV,surf)),38)*i.stock.a;
 }
 if(_Kind==18){
  float3 lamp=float3(0,2.65,2+6*round((p.z-2)/6));
  if(p.x>30)lamp=float3(40,2.51,6.37);
  else if(abs(p.x)>2.12)lamp=float3(sign(p.x)*4.5,2.64,p.z<8?5:p.z<15?12:19);
  if(p.x>12&&p.x<30)lamp=float3(p.x>17?19.65:14.85,-.34,p.z<21?19:23.74);
  float3 H=normalize(normalize(lamp-p)+normalize(v));
  float shine=pow(saturate(dot(surf,H)),28);
  col+=mains*(base*.064+shine*(i.stock.a*255>2.5?.25:.055)*lerp(.54,1,power));
 }
 col=lerp(col,float3(.062,.085,.081)*mains,1-exp(-dist*.026));
 if(p.x>30)col*=.72;
 float beam=smoothstep(.974,.998,dot(-normalize(v),_UVLamp))*(1-smoothstep(2.2,3.7,dist));
 col+=(uvCast+Desk61(p,surf))*max(base,.14);
 if(beam>0 && abs(p.y)<.022){
   float2 mark=p.xz-float2(.38,11.86);
   float trail=min(abs(mark.y-.09),abs(mark.y+.09));
   float ink=(1-smoothstep(.009,.015,trail))*(1-smoothstep(.12,.14,abs(mark.x)));
   col+=float3(.16,.33,.23)*ink*beam*saturate(tex.r+.25);
 }
 return float4(col,1);
}
ENDCG
} UsePass "Legacy Shaders/VertexLit/SHADOWCASTER" } }
