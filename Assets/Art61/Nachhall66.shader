Shader "Bau17/Nachhall66" {
 Properties {
  _Wall("Beton",2D)="gray"{} _WallR("Rauheit",2D)="gray"{}
  _WallN("Beton Normal",2D)="bump"{} _Plaster("Kalk",2D)="gray"{}
  _Paint("Anstrich",2D)="gray"{} _Metal("Stahl",2D)="gray"{}
  _MetalR("Stahl Rauheit",2D)="gray"{} _Plank("Schalbrett",2D)="gray"{}
  _Zeichen("Schablone",2D)="black"{} _Color("Sockel",Color)=(.35,.41,.35,1)
  _Cloth("Köper",2D)="gray"{}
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
  sampler2D _Wall,_WallR,_WallN,_Plaster,_Paint,_Metal,_MetalR,_Plank,_Zeichen,_Cloth;
  float4 _Color;
  float _Slot;
  struct V { float4 pos:SV_POSITION; float3 p:TEXCOORD0; float3 n:TEXCOORD1;
   float2 uv:TEXCOORD2; float3 model:TEXCOORD3; float edge:TEXCOORD4; float4 paint:COLOR; };
  V vert(appdata_full a){
   V o;o.pos=UnityObjectToClipPos(a.vertex);o.p=mul(unity_ObjectToWorld,a.vertex).xyz;
   o.n=UnityObjectToWorldNormal(a.normal);o.uv=a.texcoord;o.model=a.vertex.xyz;
   o.edge=a.texcoord1.x;o.paint=a.color;return o;
  }
  float salt66(float2 p){float3 a=frac(p.xyx*float3(.132,.173,.129));a+=dot(a,a.zxy+17.17);return frac((a.x+a.y)*a.z);}
  float field66(float2 uv){
   float2 t=floor(uv),f=frac(uv);f=f*f*(3.-2.*f);
   return lerp(lerp(salt66(t),salt66(t+float2(1,0)),f.x),lerp(salt66(t+float2(0,1)),salt66(t+1),f.x),f.y);
  }
  float mineral66(float2 q){
   return .51*field66(q)+.26*field66(2.47*q+1.4)+.14*field66(5.94*q+.25)+.09*field66(q*21.4);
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
   if(_Slot==3){
     float w=tex2D(_Cloth,uv*4.1).r;
     float gum=saturate(1.84*(fine-.39)+.59*(paint.r-.53));
     float dust=saturate(.18+.69*n.y+.28*gum);
     float3 ivory=base*(.72+.23*fine+.26*paint.r);
     float3 cloth=lerp(base,base.ggr,.21)*(.64+.74*w+.21*wood);
     float3 hide=base*(.58+.62*metal.g+.38*fine);
     base=(tag>=22 ? ivory:(tag==6 ? cloth : hide));
     base*=.72+.32*smoothstep(.015,.275,height);
     base=lerp(base,base*float3(1.39,1.255,1.16)+float3(.034,.031,.021),dust*(tag>=22?.13:.35));
     // Bleached fabric at the raised seams, dark damp retained under the folds.
     float2 weave=float2(q.x+.52*q.z,q.y-.19*q.x);
     float stain=mineral66(weave*19.+paint.g*.23);
     float grit=field66(weave*188.);
     float chalk=smoothstep(.48,.74,stain*.81+grit*.22+.18*saturate(n.y));
     if(tag==6){
       base=lerp(base,float3(.302,.278,.215)*(.61+.51*w),chalk*.76);
       base*=1.-.52*smoothstep(.52,.72,stain+.14*(1.-dust));
       base+=float3(.091,.077,.058)*smoothstep(.76,.92,grit)*dust;
     }else if(tag>=22){
       base*=.67+.27*stain+.22*grit;
     }
     float3 due=normalize(float3(20.084,6.928,40.184)-p);
     float incident=.45+.55*saturate(dot(ns,due));
     float3 bounce=float3(.175,.189,.185)+.12*saturate(dot(ns,normalize(float3(.9,.25,-.32))));
     float3 key=on*float3(.96,.705,.435)*incident*(1.82/(.375+dist*dist));
     if(tag>=22 && height<.49)base=lerp(base,float3(.685,.596,.476),.65);
     float3 color=base*(bounce+key);
     if(tag>=22 && height<.49)color+=float3(.116,.086,.063);
     if(tag==22 && height>.48)color*=lerp(.61,1.,smoothstep(.166,.325,base.r));
     return float4(color,1);
   }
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
   // Damp follows wall joints, the lower door seam and existing ironwork.
   float tide=1-smoothstep(.09,.82,height+.49*(paint.g-.52)+.33*(wood-.45));
   float streak=tex2D(_Plaster,p.xy*float2(.96,.073)+float2(.346,.068)).r;
   float leakage=saturate((streak-.49)*4.2+.74*(paint.g-.53));
   float rim=saturate(i.edge*1.36+.73*(fine-.48));
   float bloom=saturate((fine-.55)*2.18+paint.b-.51+.26*leakage);
   float lime=1-smoothstep(.012,.071,abs(height-.31+.46*(wood-.5)-.104*streak));
   if(_Slot==1){
      float saltfront=tex2D(_Wall,p.xy*float2(1.17,.361)).g;
      float run=smoothstep(.37,.69,(streak-.43)*2.3+wood*.22);
      float scab=saturate(.62*run+.29*saltfront+.31*paint.r-.14);
      base*=1.-tide*.26-.22*leakage;
      base=lerp(base,float3(.442,.418,.354)*(.68+.41*fine),.57*smoothstep(.65,.91,scab)*(1.-smoothstep(.51,1.62,height)));
      base=lerp(base,float3(.508,.475,.395)*(.52+.67*wood),saturate(tide*bloom*.73+lime*(.23+.41*bloom)));
      base=lerp(base,float3(.139,.156,.127),.44*tide*(1.-bloom));
      float2 belt=(p.xy-float2(20.021,5.407))/float2(.27,.422);
      occ*=1.-.44*exp(-dot(belt,belt));
   }else{
      float seam=saturate(1.-abs(abs(q.x)-.51)*14.);
      float ox=saturate((tide*.83+.45*rim+.09*leakage+seam*.12)*(.05+bloom)-.28);
      ox*=.35+.61*smoothstep(.35,.79,paint.r*wood);
      base=lerp(base,float3(.261,.149,.086)*(.61+.75*metal.r),.8*ox);
      base*=.95-.12*tide;
      base+=float3(.064,.060,.045)*max(0,n.y)*(.28+.73*bloom);
   }
   float2 field=float2(p.x+.61*p.z,p.y);
   float strat=mineral66(field*float2(1.9,2.6));
   float drip=mineral66(field*float2(22.,1.05));
   float fissure=mineral66(field*float2(6.5,4.77)+drip*.25);
   if(_Slot==1){
     float top=1.-smoothstep(.09,.76,abs(height-2.59));
     float leach=smoothstep(.49,.75,.46*strat+.31*fissure+.23*drip+.138*top+.096*tide);
     float patch=1.-smoothstep(.069,.113,abs(.503-strat+.09*(drip-.5)));
     float wetline=smoothstep(.63,.78,.61*drip+.29*strat+.21*top);
     float fringe=smoothstep(.51,.65,.46*fissure+.25*drip+.28*strat+.13*tide);
     // The missing lime render exposes dark courses underneath, with a pale chipped lip.
     float mortarGap=mineral66(field*float2(2.44,2.89)+.054*drip);
     float edge=mortarGap*.64+drip*.19+fissure*.17+.16*tide+.082*top;
     float2 course=field*float2(3.82,12.5);
     course.x+=.5*fmod(floor(course.y),2.);
     float2 border=abs(frac(course)-.5);
     float grout=smoothstep(.407,.493,max(border.x,border.y));
     float3 fired=lerp(float3(.21,.125,.082)*(.64+.65*salt66(floor(course))),float3(.287,.248,.199),grout);
     float chip=smoothstep(.636,.662,edge);
     float flake=smoothstep(.612,.635,edge)-chip;
     base=lerp(base,fired*(.53+.67*fine),chip*.86);
     base+=float3(.113,.094,.069)*flake;
     float fall=1.-smoothstep(.15,1.89,abs(height-.42));
     float pit=saturate((leach-.34)*1.84)*fringe;
     base*=1.-.56*wetline-.21*leach;
     base=lerp(base,float3(.091,.107,.069)*(.72+.6*fine),leach*fall*.8);
     base=lerp(base,float3(.475,.418,.327)*(.56+.8*wood),saturate(pit*.81+.23*patch*leach));
     base+=.055*saturate(.62*rim+.74*leach)*smoothstep(.61,.78,drip);
   }else{
     float contact=smoothstep(.43,.66,rim)+.28*tide;
     float exposed=smoothstep(.512,.704,strat*.44+fissure*.27+drip*.29+.15*contact);
     float streak66=smoothstep(.626,.819,.67*drip+.33*strat+.12*tide);
     float3 iron=lerp(float3(.116,.077,.048),float3(.477,.224,.103),saturate(.62*metal.g+.68*wood));
     base=lerp(base,iron,.72*exposed);
     float rustRun=mineral66(p.xy*float2(15.,1.43)+float2(.21*drip,.014*wood));
     float scale=smoothstep(.576,.732,rustRun+.17*tide+.063*rim);
     base=lerp(base,iron*(.47+.64*fine),scale*.74);
     base*=1.-.40*streak66;
     base+=float3(.101,.094,.071)*pow(saturate(n.y),4.)*saturate(.45+fissure);
   }
   float3 color=base*light*occ;
   return float4(lerp(color,float3(.044,.062,.06)*NetzLampe27(src),1-exp(-length(eye)*.016)),1);
  }
  ENDCG
  }
  UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
 }
}
