Shader "Bau17/April65" {
Properties {
 _Wall("Beton",2D)="gray"{}
 _WallN("Betonrelief",2D)="bump"{}
 _Plaster("Putz",2D)="gray"{}
 _Metal("Stahl",2D)="gray"{}
 _Paint("Lack",2D)="gray"{}
 _Cloth("Jute",2D)="gray"{}
 _Plank("Holz",2D)="gray"{}
 _Zeichen("Schutzraum",2D)="black"{}
 _Boden("Bodenkontakt",2D)="white"{}
 _Licht("Verdunkelung",Range(0,1))=1
 _Cull("Sichtseite",Float)=2
}
SubShader {
 Tags { "RenderType"="Opaque" "DisableBatching"="True" }
 Cull [_Cull]
 Pass {
 CGPROGRAM
 #pragma target 3.5
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _Wall,_WallN,_Plaster,_Metal,_Paint,_Cloth,_Plank,_Zeichen,_Boden;
 float _Licht;
 struct V { float4 pos:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;float2 uv:TEXCOORD2;float edge:TEXCOORD3;float4 paint:COLOR; };
 V vert(appdata_full a) {
  V o;o.pos=UnityObjectToClipPos(a.vertex);o.p=mul(unity_ObjectToWorld,a.vertex).xyz;
  o.n=UnityObjectToWorldNormal(a.normal);o.uv=a.texcoord;o.edge=a.texcoord1.x;o.paint=a.color;return o;
 }
 float rnd(float2 p){
  float3 a=frac(p.xyx*float3(.1073,.11369,.13787));a+=dot(a,a.yzx+19.19);return frac((a.x+a.y)*a.z);
 }
 float noise(float2 p){
  float2 f=frac(p),i=floor(p);f=f*f*(3.-2.*f);
  return lerp(lerp(rnd(i),rnd(i+float2(1,0)),f.x),lerp(rnd(i+float2(0,1)),rnd(i+1),f.x),f.y);
 }
 float fb(float2 p){
  float v=.58*noise(p);
  p=mul(float2x2(1.58,-1.23,1.23,1.58),p);v+=.29*noise(p);
  return v+.13*noise(2.07*p+5.1);
 }
 float3 overcast(float3 d){
  float2 u=d.xz/max(.055,d.y+.16);
  float c=fb(u*.96)+.36*fb(4.13*u+1.47)+.102*fb(u*12.7);
  float halo=pow(saturate(dot(d,normalize(float3(-.39,.49,-.88)))),6.);
  float3 sky=lerp(float3(.196,.219,.246),float3(.082,.12,.178),smoothstep(-.05,.8,d.y));
  sky*=1.45-.69*c;
  sky+=halo*max(0,.95-c*.91)*float3(.375,.363,.329);
  return lerp(sky,float3(.194,.206,.208),.54*(1.-smoothstep(.015,.22,d.y)));
 }
 float4 frag(V i, float facing:VFACE):SV_Target{
  float3 p=i.p-float3(0,5.48,0), n=normalize(i.n), e=_WorldSpaceCameraPos-i.p;
  float dist=length(e);e/=max(.001,dist);
  int t=(int)round(i.paint.a*255.);
  if(t==18)return float4(overcast(-e),1);
  if(t==16 && facing<0)n=-n;
  float2 u=i.uv;
  float3 c=i.paint.rgb;
  float3 wall=tex2D(_Wall,u*.69).rgb;
  float grain=tex2D(_Plaster,u*2.03).r;
  float f=tex2D(_Paint,u*.73).r;
  float steel=tex2D(_Metal,u*1.36).r;
  float3 wood=tex2D(_Plank,u*float2(.45,.63)).rgb;
  float cloth=tex2D(_Cloth,u*3.28).r;
  float2 b=UnpackNormal(tex2D(_WallN,u*.76)).xy;
  float2 xz=p.xz;
  float3 bake=tex2D(_Boden,(xz+float2(8.,6.))/float2(16.,24.)).rgb;
  float2 xy=float2(p.x+p.z*.121,p.y);
  float cloud=fb(u*.83+float2(p.y*.182,p.z*.275));
  float damp=saturate(.68*cloud+.64*wall.r);
  float macro=fb(xy*float2(10.7,1.07)+.72*wall.r);
  float rough=.94;float wet=0.;float grit=smoothstep(.661,.87,f*.6+.43*grain);
  float3 lightP=float3(0,1.82,-.780);
  float3 L=lightP-p;
  float r2=max(.0001,dot(L,L));L=normalize(L);
  float3 sky=normalize(float3(-.51,.73,-.57));
  float3 k=float3(.302,.387,.484);
  float3 ambC=float3(.173,.209,.252);
  if(t==11 || t==14 || t==19) {
    float form=abs(frac((p.y+wall.r*.003)*4.92)-.5);
    float seam=1.-.18*smoothstep(.482,.499,form)*step(.72,abs(n.z));
    float stain=1.-.32*smoothstep(.51,.85,macro+.085*grain-.066*p.y);
    float soaked=smoothstep(.51,.96,cloud+.38*(1-saturate(p.y*2.2))+.12*f);
    c*=seam*stain*(.46+wall*.65+grain*.30+.16*cloud);
    c*=1.-.36*soaked;
    if(t==19)c=lerp(c,float3(.264,.247,.215),smoothstep(.48,.71,cloud*grain+macro*.17));
    if(t==14)c*=.87+f*.31;
    if(p.z>34.6 && abs(n.y)<.38){
      float2 flank=float2(abs(n.z)>.65?p.x:p.z,p.y);
      float streak=fb(flank*float2(6.7,.43)+.19*wall.r);
      c*=.81+.34*streak+.09*f;
      if(t==14){
       float2 row=flank*float2(3.82,12.5);
       row.x+=.5*fmod(floor(row.y),2.);
       float2 joint=abs(frac(row)-.5);
       float lime=smoothstep(.424,.495,max(joint.x,joint.y));
       c*=.84+.32*rnd(floor(row));
       c=lerp(c,float3(.358,.307,.248)*(.48+.48*grain),lime*.55);
      }
    }
    wet=.33*soaked;
  }else if(t==12 || t==13 || t==20){
    float2 g=xz*float2(.48,.71);
    float run=fb(g+float2(.81,1.8))+.17*fb(g*5.92);
    float salt=.21+.76*wall.r+.27*cloud+.43*grain;
    float speckle=noise(u*68.)*.44+noise(u*33.+f)*.56;
    salt*=.83+.33*speckle;
    float puddle=smoothstep(.629,.695,run+.055*grain+.064*wall.r);
    if(t==12){
     float center=.078*max(0.,p.z-1.);
     float track=smoothstep(.03,.19,abs(abs(p.x-center)-.44+.051*cloud));
     c*=salt*(.97-.11*track);
     wet=saturate(.23+.69*puddle+.16*(1.-track));
    }else{
     c*=salt*(.62+.51*cloud);
     wet=.15+.71*puddle;
    }
    c*=1.-.46*wet;
    rough=1.-.88*wet;
  }else if(t==1 || t==15){
    float2 q=float2(p.x+p.z*1.8,p.y);
    c*=.43+wood*.86+grain*.27+.33*noise(q*float2(39,1.7));
    c*=.69+.12*saturate(p.y)+.24*macro;
  }else if(t==6){
    c*=.42+.78*cloth+.25*grain+.24*cloud;
    c*=.71+.24*macro+.09*saturate(p.y);
  }else if(t==2 || t==3 || t==4){
    float exposed=i.edge*.52+f*.42+steel*.22+.21*macro;
    if(t==2)c=lerp(c,float3(.248,.175,.121),.69*smoothstep(.63,.88,exposed));
    c*=.62+.37*f+.40*steel+.11*cloud;
    c=lerp(c,float3(.48,.454,.383)*(.66+.53*steel),saturate((exposed-.67)*1.74));
    rough=t==2?.64:.46;wet=.28+.46*damp;
    // Wear is concentrated at the hinge pins, the wet lip and the two handle feet.
    float2 lid=p.xz-float2(0,-.475);
    float ring=length(lid);
    if(ring<.48 && p.y>.04 && p.y<.27){
     float2 h=float2(abs(lid.x),lid.y);
     float foot=length(h-float2(.076,.166));
     float pin=length(h-float2(.12,-.295));
     float seam=min(abs(ring-.304),abs(ring-.372));
     float water=fb(lid*float2(35.,6.5)+3.6);
     float freckles=noise(lid*196.)*.27+fb(lid*43.)*.73;
     float contact=1.-smoothstep(.012,.083,min(foot,pin));
     float rim=1.-smoothstep(.004,.029,seam);
     float oxide=smoothstep(.57,.78,freckles+.21*rim+.19*contact+.12*i.edge);
     c*=.81+.34*water;
     c=lerp(c,float3(.245,.116,.048)*(.48+.84*f),oxide*.73);
     c*=1.-.27*contact-.18*rim;
     rough=lerp(rough,.88,oxide);
     wet*=.76+.32*water;
    }
  }else if(t==17){
    float2 uv=float2(.5-p.x/1.395,.5+(p.y-1.353)/.611);
    float ink=tex2D(_Zeichen,uv).r;
    float chip=smoothstep(.54,.73,grain*f+.15*macro);
    c=lerp(c,float3(.105,.143,.145),ink);
    c=lerp(c,.232*float3(1.,.91,.72),chip*.64);
    c*=.72+.22*grain+.28*f;
    wet=.19;rough=.45;
  }else if(t==16)c*=.78+.45*cloud;
  else if(t==8){
    rough=.21;wet=.76;
    float2 pane=float2(abs(n.z)>.65?p.x:p.z,p.y);
    float grime=fb(pane*float2(3.7,.95));
    c*=.52+.42*rnd(floor(pane*float2(.7,.31)))+.68*grime;
  }
  else if(t==10)return float4(lerp(float3(.248,.22,.19),float3(1.,.78,.477),_Licht),1);
  else c*=.7+.26*grain+.24*wall;
  if(t==14 && abs(p.x+5.13)<2.06 && p.z>21.8 && p.z<35.4){
    // Stagger the fired brick courses around the tapered kiln shafts.
    float2 drum=xz-float2(-5.13,23.91+4.68*round((p.z-23.91)/4.68));
    float layer=p.y*11.4;
    float2 row=float2(atan2(drum.y,drum.x)*7.0028+.5*fmod(floor(layer),2.),layer);
    float2 joint=abs(frac(row)-.5);
    float mortar=smoothstep(.417,.495,max(joint.x,joint.y));
    c*=.81+.38*rnd(floor(row));
    c=lerp(c,float3(.31,.263,.213)*(.55+.6*grain),mortar*.64);
    c*=.70+.38*macro+.21*cloud;
  }
  float across=p.x-1.2-clamp(p.z-20.,0.,11.);
  if(t==11 && p.z>18.45 && p.z<35. && abs(across)>2.52 && abs(across)<11.){
    float bed=p.y-.16*clamp(p.z-20.,0.,15.);
    if((across>0. && bed>-.10 && bed<4.85)||(across<0. && bed> -6.2 && bed<0.)){
     // Continuous limestone strata across the mesh seams.
     float2 strata=float2(.68*p.z+.41*p.x,p.y-.047*p.z+.033*p.x);
     float3 weights=n*n;
     float3 stone=weights.x*tex2D(_Wall,p.zy*.53).rgb+weights.y*tex2D(_Wall,xz*.53).rgb+weights.z*tex2D(_Wall,p.xy*.53).rgb;
     float vein=fb(strata*float2(1.25,4.6))+.15*grain;
     float seamDepth=abs(frac(strata.y*2.85+.54*vein)-.5);
     float chips=noise(strata*83.)*.34+fb(strata*14.)*.66;
     float3 chalk=float3(.40,.372,.313)*(.42+.64*vein+.43*chips);
     chalk*=1.-.33*smoothstep(.42,.5,seamDepth);
     c=lerp(c,chalk,.46)*(.66+.62*stone);
     float angle=smoothstep(19.2,20.8,p.z)*(1.-smoothstep(30.2,31.8,p.z));
     float3 slope=normalize(float3(-sign(across),.58,sign(across)*angle));
     n=normalize(lerp(n,slope,.16*(1.-saturate(n.y)))+float3(chips-.49,.12+.17*vein,stone.r-.48)*.52);
     wet=.12;rough=.91;
    }
  }
  float relief=(t>=11 && t<15 ? .62:.196)*(1.-wet*.84);
  float3 v=abs(n.y)>.5?float3(b.x,0,b.y):(abs(n.x)>.5?float3(0,b.y,b.x):float3(b.x,b.y,0));
  n=normalize(n+v*relief);
  float door=smoothstep(-1.52,-1.385,p.z)*(1-smoothstep(1.41,1.70,abs(p.x))*(1-smoothstep(.95,2.2,p.y)));
  float cone=smoothstep(-.13,.49,L.y)*.91+.09;
  float coneCut=1.-smoothstep(.77,.97,abs(L.x))*.75;
  float occl=(.59+.41*saturate(n.y+.45))*(.65+.35*saturate(1.8*p.y+.32));
  float onFloor=step(p.y,.053)*saturate(n.y);
  float hatch=length(p.xz-float2(0,-.475));
  float fAO=1.-onFloor*(.65*(1.-smoothstep(.456,.62,hatch))+.26*saturate((abs(p.x)-1.3)*2.97)*(1-smoothstep(1.01,1.64,p.z))+.32*(1-smoothstep(-1.212,-.92,p.z)));
  float lambert=saturate(dot(n,L));
  float3 lamp=float3(1.,.758,.496)*_Licht*door*cone*coneCut*2.35/(.28+r2);
  float3 diffuse=(ambC+k*max(0,dot(n,sky)))*occl+lamp*(.102+.91*lambert);
  float3 lit=c*diffuse;
  if(t==12 || t==20 || t==13 || (p.y<.3 && t==14)){
    lit*=.71+.29*bake.g;
    lit*=.42+.58*bake.r;
  }
  float fres=pow(1.-saturate(dot(e,n)),4.);
  float3 refl=reflect(-e,n);
  float spec=pow(saturate(dot(n,normalize(L+e))),lerp(126,12,rough));
  lit+=lamp*(.024+wet*.37)*spec;
  lit+=k*wet*pow(saturate(dot(refl,sky)),14.)*.38;
  lit+=float3(.146,.183,.211)*(.078+.74*fres)*wet*saturate(.4+refl.y);
  if(t==8)lit+=float3(.068,.081,.099)*saturate(.7+refl.y);
  if(t==12 || t==20 || t==13){
    float ray=abs(p.x+.024*sin(p.z*3.9)+.084*(grain-.43));
    float trail=exp(-ray*(1.2+7./max(1.,p.z)))*exp(-.179*max(0.,p.z));
    lit+=float3(.263,.166,.078)*trail*wet*wet*saturate(.39+grain)*saturate(n.y)*_Licht;
    lit+=float3(.086,.119,.164)*wet*wet*(.2+.8*fres)*saturate(n.y);
  }
  if(t==17)lit*=.78;
  if(t==2 || t==3)lit+=.049*wet*float3(1.,.88,.72)*pow(saturate(dot(n,sky)),4.);
  lit*=max(.12,fAO);
  float3 ray=normalize(p-(_WorldSpaceCameraPos-float3(0,5.48,0)));
  float3 toLamp=lightP-(_WorldSpaceCameraPos-float3(0,5.48,0));
  float h=clamp(dot(ray,toLamp),0.,dist);
  float rad=length(toLamp-h*ray);
  lit+=float3(.127,.087,.042)*exp(-rad*3.6)*_Licht;
  float haze=1.-exp(-max(0,dist-1.8)*(.019+.021*saturate((dist-7.)*.12)));
  haze*=1.-.48*smoothstep(2.,10.,p.y);
  return float4(lerp(lit,float3(.168,.191,.211),haze),1);
 }
 ENDCG
 }
}
}
