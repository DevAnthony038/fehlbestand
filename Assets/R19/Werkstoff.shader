Shader "Bau17/Werkstoff" {
Properties {
 _Wood("Eiche",2D)="gray"{} _Plank("Altholz",2D)="gray"{} _Paint("Anstrich",2D)="gray"{}
 _Metal("Stahl",2D)="gray"{} _MetalR("Stahl Rauheit",2D)="gray"{} _Cloth("Leinen",2D)="gray"{}
 _Wall("Beton",2D)="gray"{} _WallR("Beton Rauheit",2D)="gray"{} _WallN("Beton Normal",2D)="bump"{}
 _Plaster("Kalk",2D)="gray"{} _WoodR("Holz Rauheit",2D)="gray"{}
 _Seed26("Patina",Float)=0 _Age26("Beschlag",Float)=0 _Hand("Hand",Float)=0 _Color("Grundton",Color)=(1,1,1,1) _Mode("Werkstoff",Float)=0 _WearScale("Abnutzung",Float)=1
}
SubShader {
 Tags{"RenderType"="Opaque" "DisableBatching"="True"}
 Pass {
 CGPROGRAM
 #pragma target 3.5
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 #include "Licht19.cginc"
 #include "Bogen26.cginc"
 sampler2D _Wood,_Plank,_Metal,_MetalR,_Cloth,_Paint,_Wall,_WallN,_WallR,_Plaster,_WoodR;
 float _Mode,_WearScale,_Hand,_MirrorGlow19,_Age26,_Seed26;float4 _Color;
 struct IO {
 float4 pos:SV_POSITION; float3 wp:TEXCOORD0; float3 n:TEXCOORD1;
 float2 uv:TEXCOORD2;float2 relief:TEXCOORD3;float4 stock:COLOR;
 float3 local:TEXCOORD4;float3 size:TEXCOORD5;float3 face:TEXCOORD6;
 };
 IO vert(appdata_full i){
  IO o;o.pos=UnityObjectToClipPos(i.vertex);o.wp=mul(unity_ObjectToWorld,i.vertex).xyz;o.n=UnityObjectToWorldNormal(i.normal);
  if (_Turning26>0) {
   o.wp=bend26(o.wp);o.pos=mul(UNITY_MATRIX_VP,float4(o.wp,1));
   float u=saturate(i.vertex.x*4.48);
   float slope=_Turning26*(.38*cos(3.14159265*u)+u*(.042+i.vertex.z*.709));
   o.n=UnityObjectToWorldNormal(i.normal.xyz-i.normal.y*float3(slope,0,.0791*_Turning26*u*u));
  }
  o.uv=i.texcoord;o.relief=i.texcoord1;o.stock=i.color;
  o.size=float3(length(unity_ObjectToWorld._m00_m10_m20),length(unity_ObjectToWorld._m01_m11_m21),length(unity_ObjectToWorld._m02_m12_m22));
  o.local=i.vertex.xyz*o.size;o.face=abs(i.normal);
  return o;
 }
 float hash(float2 p){float3 p3=frac(p.xyx*.1031);p3+=dot(p3,p3.yzx+33.33);return frac((p3.x+p3.y)*p3.z);}
 float noise(float2 p){
  float2 i=floor(p),u=frac(p);u=u*u*(3-2*u);
  return lerp(lerp(hash(i),hash(i+float2(1,0)),u.x),lerp(hash(i+float2(0,1)),hash(i+1),u.x),u.y);
 }
 float3 mapped(float3 n,float3 p,float2 uv,float3 map){
  float3 dp1=ddx(p),dp2=ddy(p);
  float2 a=ddx(uv),b=ddy(uv);
  float3 r1=cross(dp2,n),r2=cross(n,dp1);
  float3 t=r1*a.x+r2*b.x,h=r1*a.y+r2*b.y;
  float inv=rsqrt(max(.000000000000001,max(dot(t,t),dot(h,h))));
  return normalize(n+(t*map.x+h*map.y)*inv);
 }
 float4 frag(IO i):SV_Target {
    float3 n=normalize(i.n),p=i.wp,v=_WorldSpaceCameraPos-p;
    float3 src=roomLamp(p);
    float y=p.y-(p.y>4.5&&p.z>=29.9?5.02:p.x>7.12&&p.x<30?(p.x<12.5&&p.z>17.02&&p.z<21?min(0,-(p.x-7.38)*.585):-3):0);
    float3 stock=i.stock.rgb;
    float cat=floor(i.stock.a*255+.5);
    float2 uv=i.uv;
    float occ=max(i.relief.y,.33);
    float edge=i.relief.x;
    float rough=.78;
    float3 spec=.16;
    float3 base;
    float dirt=0;
    float3 ns=n;
    if(_Mode>=1&&_Mode<=4){
        bool horizontal=abs(n.y)>.62;
        uv=horizontal?p.xz:(abs(n.x)>.65?p.zy:p.xy);
        // Keep UVs continuous across joined panels but decorrelate parallel walls.
        float plane=abs(n.x)>.65?p.x:p.z;
        if(_Mode==1&&!horizontal)uv+=float2(.7281,.3179)*plane+float2(1.35,-.65)*n.x;
        float2 metric=uv;
        float2 a=uv*.459+float2(.21,.03);
        float2 b=uv*.241+float2(.58,.42);
        float layer=noise(metric*.69);
        float2 zoom=uv*float2(1.7,.45);
        float water=noise(zoom*1.72)*.43+noise(zoom*5.7)*.29+noise(zoom*17.2)*.13+layer*.15;
        float3 grain=tex2D(_Wall,a).rgb;
        float3 fine=tex2D(_Plaster,metric*.78).rgb;
        float3 wear=tex2D(_Paint,metric*.38).rgb;
        float3 bulk=tex2D(_Wall,b).rgb;
        float coal=tex2D(_Plank,a*2.7).g;
        float mottling=(fine.g-.835)*1.24+(grain.r-.32)*.65+(bulk.r-.32)*.7;
        base=(grain*.79+bulk*.42)*_Color.rgb;
        ns=mapped(n,p,a,(tex2D(_WallN,a).rgb*2-1)*.32);
        rough=tex2D(_WallR,a).r;
        occ=1;
        if(_Mode==1&&!horizontal){
            float breakage=smoothstep(.025,.19,(wear.r-wear.g)*.42+(.38-grain.r)*.8+(.8-fine.g)*1.17);
            float3 washed=float3(.628,.59,.489)+mottling*.87;
            float3 painted=_Color.rgb*(.82+mottling);
            float band=y+.014*(grain.g-.4)+.003*noise(metric*46);
            float rimLine=1-smoothstep(.009,.013,abs(band-1.144));
            float3 shade=lerp(painted,washed,smoothstep(1.091,1.095,band));
            shade=lerp(shade,float3(.217,.238,.18),rimLine);
            base=lerp(shade,grain*1.13,saturate(breakage*.88));
            float seep=(.33+.67*noise(float2(.321*plane,2.8)))*smoothstep(.495,.81,water)*(.13+.85*smoothstep(1.35,3.02,band))*(1-smoothstep(2,2.9,abs(band-2.7)));
            base*=1-float3(.51,.45,.42)*seep;
            rough=lerp(rough,.43,seep*.78);
        }
        if(_Mode==2){
            float seams=min(abs(frac((metric.x+.03)*.61)-.5),abs(frac((metric.y+.27)*.62)-.5));
            float groove=1-smoothstep(.0012,.0038,seams);
            float rimLine=smoothstep(.004,.006,seams)*(1-smoothstep(.006,.011,seams));
            base*=.87+layer*.13+coal*.19-.31*groove+.085*rimLine;
            rough=lerp(rough,.29,smoothstep(.63,.78,water)*.53);
        }
        if(_Mode==3){
            float folds=abs(frac(metric.y*3.43)-.5);
            base*=.91+.1*layer-.19*(1-smoothstep(.002,.016,folds));
        }
        if(_Mode==4){base=(fine*.58+grain*.42)*_Color.rgb;}
        if(!horizontal) {
            float wet=1-smoothstep(.054,.64,y+(water-.62)*.29);
            float dust=1-smoothstep(.03,.44,3-y+(water-.52)*.19);
            base*=1-wet*float3(.39,.42,.45)-dust*.21;
            occ*=.59+.41*smoothstep(0,.29,min(y,3-y));
        }
        spec=.54;
    }else{
        if(_Mode>=5){
            cat=_Mode-4;
            uv=i.face.y>.68?i.local.xz:(i.face.x>.68?i.local.zy:i.local.xy);
            uv+=frac(i.size.xz*float2(19.68,6.23)+i.size.y*.32);
            stock=_Color.rgb;
            float3 gap=abs(i.size*.5-abs(i.local))+i.face;
            float border=min(min(gap.x,gap.y),gap.z);
            edge=1-smoothstep(.0008,.006,border);
            occ=1;
        }
        if(cat==13){
            // Fluted safety glass. The inner filament lights the centre through a milky rim.
            float3 view=normalize(v);
            float fres=saturate(dot(view,n));
            float lathe=atan2(i.local.z,i.local.x);
            bool globe=i.local.y<-.219||_Age26>2.5;
            float ribs=globe?lathe*28:i.local.x*800;
            float groove=.5+.5*cos(ribs);
            float prismatic=.5+.5*sin(ribs+.7+fres*2.9);
            float3 tint=lerp(float3(1,.768,.456),float3(.774,.873,.932),_Age26==2||_Age26==4);
            float bulb=pow(saturate(1-length(i.local.xz*float2(4.4,8.48))),1.76);
            float glow=(.64+.24*fres+.52*bulb+.12*groove+.075*prismatic);
            float smear=noise(uv*94)*.09+noise(i.local.xz*25)*.09;
            float strength=1-.29*_Switch*saturate(1-distance(p,float3(0,2.6,2))*.18)-.15*_Dim;
            if(abs(p.x)<.35&&p.y>2.65)strength*=1-_FlurFlackern26.y*(1-smoothstep(.18,.41,abs(p.z-_FlurFlackern26.x)));
            float mains=NetzLampe27(p);
            return float4(lerp(float3(.29,.31,.29)*Torch27(p,n)*(.39+.28*groove),tint*glow*strength*(.94+smear)*(.75+.25*occ),mains),1);
        }
        if(cat==14){
            float wave=.5+.5*sin(p.y*278+_Time.y*34);
            return float4(lerp(float3(.19,.28,.285),float3(.69,.75,.713),wave*abs(n.y+.7)),1);
        }
        if(cat==10)return float4(stock*(.966-.84*_TitelFlackern*((p.x>38 && p.z<8)||(p.x< -3&&p.z<15))),1);
        float2 q=uv*1.29;
        float3 steel=tex2D(_Metal,uv*1.58).rgb;
        float3 paint=tex2D(_Paint,uv*.76).rgb;
        float fine=tex2D(_Plaster,q*2.92).r;
        float wood=tex2D(_Wood,uv*1.25).g;
        float plank=tex2D(_Plank,q*.65).g;
        float thread=tex2D(_Cloth,q).g;
        float salt=noise(uv*16.49);
        float scuff=saturate(edge*(1.58*salt+1.6*(fine-.75))+.3*(.41-plank));
        float corrosion=saturate((paint.r-paint.g)*3.42-.08)*(.12+.87*edge)*_WearScale;
        float m=saturate(scuff*_WearScale);
        base=stock;
        float height=0;
        if(cat==1){
            float grain=wood*.92+plank*.68;
            base=stock*(.32+grain*1.12);
            base=lerp(base,float3(.69,.518,.346)*(.59+wood),m*.58);
            rough=tex2D(_WoodR,uv*1.25).r+.155-.16*m;
            height=plank*.25+wood*.48;
            spec=.61;
        }else if(cat>=2&&cat<=4){
            float flow=saturate(.66+steel.g*.57+(.48-plank)*.3);
            float3 faded=stock*(.41+steel.g*.64+paint.g*.35+(fine-.83)*.63);
            base=cat==4?stock*(.62+plank*.61+.37*salt):cat==3?stock*flow:faded;
            float3 exposed=cat==4?float3(.84,.68,.37):float3(.48,.465,.396);
            base=lerp(base,exposed*(steel.g+.34),m*(cat==2?.82:.61));
            base=lerp(base,cat==4?float3(.15,.26,.18):float3(.32,.147,.068),corrosion*.74);
            rough=saturate(tex2D(_MetalR,uv*1.58).r+(cat==2?.24:.074)+.26*corrosion-.16*m);
            height=(steel.g-.5)*.49+(fine-.83)*.29+corrosion*.24;
            spec=cat==4?float3(2.44,2.26,1.62):cat==3?1.67:1.04;
        }else if(cat==5){
            base=stock*(.92+.19*plank+.4*(fine-.84));
            base*=1-.16*m;
            height=(fine-.85)*.12;
        }else if(cat==6){
            base=stock*(.55+1.08*thread+.19*plank);
            height=thread*.42;
        }else if(cat==7){base=stock*(.81+.47*plank);}
        else if(cat==8){base=stock*(.97+.1*plank);rough=.25;spec=2.1;}
        else if(cat==9){base=stock*(.6+.82*thread+.39*plank);base=lerp(base,float3(.579,.365,.19),m*.63);rough=.58;spec=.78;height=thread*.33;}
        else if(cat==11){
            // In the recess beneath the peak, even the torch catches only the lower jaw.
            float under=smoothstep(.058,.132,i.local.y)*smoothstep(.028,-.076,i.local.z);
            base=stock*(.86+.25*fine)*lerp(1,.247,under);
            rough=.89;spec=.061;
        }else if(cat==12){
            // Dull aluminium die casting. Dark oxide in the recesses and rubbed edges.
            float oxide=smoothstep(.29,.64,salt*.33+plank*.36+(1-steel.g)*.42+(1-fine)*.55)*(1-.68*m);
            float pits=smoothstep(.35,.68,(1-fine)*1.59+(1-steel.g)*.2+(.47-plank)*.39);
            base=stock*(.63+.29*steel.g+.19*fine-.19*oxide+.055*m-.175*pits);
            rough=.38+.28*oxide-.07*m+.104*pits;
            spec=float3(1.34,1.33,1.32)*(.95-.38*oxide+.47*m);
            height=(steel.g-.51)*.39+(fine-.78)*.25-oxide*.13-pits*.061;
        }
        if(cat==12 || (_Age26>0 && cat>=2 && cat<=4)){
            // Metal fatigue follows the object as it moves. Long score lines and short pits run
            // in different directions. Scratches catch a narrow highlight on one lip.
            float2 plane=cat==12?i.local.xy:(i.face.x>.72?i.local.zy:i.face.y>.72?i.local.xz:i.local.xy);
            plane+=float2(.107,.193)*_Seed26;
            float2 q1=float2(dot(plane,float2(.91,.42)),dot(plane,float2(-.42,.91)));
            float2 q2=float2(dot(plane,float2(.36,-.934)),dot(plane,float2(.934,.36)));
            float fleck=noise(plane*264.1);
            float cut=noise(q1*float2(16.7,569))*.67+noise(q1*float2(15,86))*.33;
            float cut2=noise(q2*float2(26,713));
            float scratch=smoothstep(.781,.929,cut)+.31*smoothstep(.875,.993,cut2);
            scratch*=smoothstep(.38,.72,noise(plane*5.7)+fleck*.14);
            float w=.36*noise(plane*9.5)+.22*noise(plane*31)+.17*noise(plane*118)+.18*fleck+.07*noise(plane*622);
            float weeping=noise(plane*float2(36,3.8))*noise(plane*float2(97,5.3));
            float seam=1-abs(dot(normalize(n),normalize(v)));
            float oxidation=smoothstep(.615,.768,w+.068*weeping+.037*(1-occ)+.036*edge);
            float pits=smoothstep(.774,.926,fleck)*smoothstep(.41,.69,w);
            float3 patina=lerp(float3(.136,.102,.069),float3(.374,.185,.092),saturate(fleck*.69+weeping));
            if(cat==12){
                float castAge=.705+.39*w+.081*seam;
                base=lerp(base*castAge,float3(.152,.195,.16),.36*smoothstep(.35,.68,weeping+.176*salt));
                base*=.91+.14*fleck;
                rough+=.047;
            }
            base=lerp(base,patina,saturate(oxidation*(cat==12?.595:.77)+pits*.57));
            base=lerp(base,float3(.794,.738,.609),saturate(scratch*.54+edge*.075+fleck*m*.212));
            height+=w*.51+scratch*.16-pits*.08-oxidation*.092;
            spec*=1+.59*scratch-.57*oxidation;
            rough=saturate(rough+oxidation*.23-scratch*.32);
        }
        float3 a=cross(ddy(p),n),b=cross(n,ddx(p));float den=dot(ddx(p),a);
        float3 slope=sign(den)*(ddx(height)*a+ddy(height)*b)/max(.0000003,abs(den));
        ns=normalize(n-clamp(slope*.0019,-.185,.185));
        dirt=(1-smoothstep(.035,.41,y+(plank-.39)*.28))*.27;
        base*=1-dirt;
    }
    if(_Probe>.5)return float4(base,1);
    float3 light=roomLight(p,ns,v,src,1-rough,spec)+Desk61(p,ns);
    float depth=length(v);
    if(_Hand>.5){
        float3 r=normalize(v);
        float bounce=saturate(dot(ns,normalize(float3(-.25,.84,-.32))))*.13+.11;
        light+=float3(1,.82,.65)*bounce+.11*saturate(dot(ns,r));
        light*=.94;
    }
    light+=_MirrorGlow19*float3(.71,.68,.61);
    float3 col=base*light*occ;
    col=lerp(col,float3(.044,.062,.060)*NetzLampe27(src),1-exp(-depth*.016));
    return float4(col,1);
 }
 ENDCG
 }
 UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
}
}
