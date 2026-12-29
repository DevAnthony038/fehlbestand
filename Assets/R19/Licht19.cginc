#ifndef LICHT19_INCLUDED
#define LICHT19_INCLUDED
float _Feeder26;
float _Switch,_Dim,_PowerStage,_Probe,_TitelFlackern,_TitelAus27,_Korb25,_BunkerAus27;
#include "Taschenlicht27.cginc"
UNITY_DECLARE_TEX2DARRAY(_Depth19);
float4 _Lamps19[29];float _UseShadow19;
float4 _FlurFlackern26;
float hallGlow26(float z){return 1-_FlurFlackern26.y*step(abs(z-_FlurFlackern26.x),.25);}
int bulbIndex(float3 p){
    if(p.x>30)return 22;
    if(p.y>4.5&&p.z>=29.9)return p.z>40.94?28:p.x<19.3?25:p.x>22.4?26:p.z<35.5?24:27;
    if(p.x < -7.16)return p.z<15?10:11;
    if(p.x<7.15){
        if(abs(p.x)<2.13)return clamp((int)round((p.z-2)/6),0,3);
        return (p.x<0?4:7)+(p.z<8.5?0:p.z<15?1:2);
    }
    if(p.x<12.5&&p.z>=17.03&&p.z<=20.94)return 12;
    if(p.x<12.5)return p.z<11.1?13:14;
    if(p.z>20.86)return p.x<17?15:16;
    if(p.z>=17.05)return 17;
    if(p.x<17)return 18;
    return p.z>11.2?19:20;
}
float shadow19(float3 p,float3 n,int index){
    if(_UseShadow19<.5)return 1;
    float4 lamp=_Lamps19[index];
    float3 l=lamp.xyz-p;
    float z=l.y;
    if(z<.054)return 1;
    float slope=1-saturate(dot(n,normalize(l)));
    float bias=max(z*.006,.004)*(.91+2.25*slope);
    float3 w=p-lamp.xyz+n*bias;
    float2 uv=.5+w.xz/(2*lamp.w*max(.01,-w.y));
    float border=max(abs(uv.x-.5),abs(uv.y-.5));
    if(border>.497)return 1;
    float d=-w.y-bias;
    float occ=0;
    [unroll]for(int j=0;j<12;j++){
        float q=j*2.39996323;
        float2 offset=float2(cos(q),sin(q))*sqrt(j+.35)*.00104;
        float plane=UNITY_SAMPLE_TEX2DARRAY_LOD(_Depth19,float3(uv+offset,index),0).r*12;
        occ+=smoothstep(.007,.061,d-plane);
    }
    return 1-.86*occ*(1-smoothstep(.43,.493,border))/12;
}
float3 roomLamp(float3 p){
    if(_UseShadow19>.5)return _Lamps19[bulbIndex(p)].xyz;
    if(p.y>4.5&&p.z>=29.9){int i=bulbIndex(p);return i==25?float3(17,7.475,33):i==26?float3(24.7,7.475,37):i==28?float3(20.12,7.337,42.15):float3(20.85,7.475,i==24?32:38.9);}
    if(p.x>30)return float3(40,2.51,6.37);
    if(p.x < -7.16)return float3(-9.92,2.61,p.z<15?12:19);
    if(p.x<7.15){
        if(abs(p.x)<2.13)return float3(0,2.65,clamp(2+6*round((p.z-2)/6),2,20));
        return float3(p.x<0?-4.5:4.5,2.66,p.z<8.5?5:p.z<15?12:19);
    }
    if(p.x<12.5&&p.z>=17.03&&p.z<=20.94)return float3(9,1,19);
    if(p.x<12.5)return float3(9.46,-.38,p.z<11.1?8.3:14.1);
    if(p.z>20.86)return float3(p.x<17?14.86:19.65,-.36,23.74);
    if(p.z>=17.05)return float3(14.8,-.4,19);
    if(p.x<17)return float3(14.76,-.35,14.04);
    return float3(19.6,-.38,p.z>11.2?14.2:8.5);
}
float3 pool(float3 p,float3 n,float3 src,float3 tint,float strength){
    float3 d=src-p;
    float len2=max(.001,dot(d,d));
    return tint*NetzLampe27(src)*(.04+.96*saturate(dot(n,d*rsqrt(len2))))*strength/(.79+len2);
}
float _Red99;
float3 roomLight(float3 p,float3 n,float3 v,float3 src,float smoothness,float3 specular){
    if(p.y< -60)return float3(.64,.66,.68)+saturate(dot(n,normalize(float3(-.48,.72,-.48))))*1.13;
    float3 vl=normalize(v);
    float3 ll=normalize(src-p);
    float range=length(v);
    float3 amber=float3(1,.714,.438);
    float3 white=float3(.685,.86,.93);
    float cold=src.x>17&&src.z>11&&src.z<17 || abs(src.x)<.2&&fmod(src.z,12)>6 || src.x>2&&src.x<12.2&&src.z>15;
    float3 color=lerp(amber,white,cold);
    float3 ambient=(float3(.073,.093,.092)+.024*saturate(.5+.5*n.y))*NetzLampe27(src);
    float shade=shadow19(p,n,bulbIndex(p));
    float3 l=pool(p,n,src,color,3.04)*shade;
    if(p.x>2.07&&p.x<6.9&&p.z>=16.26&&p.z<21.78&&p.y>0){
        l+=_Feeder26*pool(p,n,float3(4.15,2.42,18.05),float3(1,.86,.61),1.77);
    }
    if(p.y<0&&p.x>17&&p.x<22.02&&p.z>5.9&&p.z<11.18){
        l*=float3(.72,.79,.875);
    }
    ambient*=.84+.16*shade;
    float intensity=1;
    if(p.x>44 && p.z<8){
        ambient=float3(.111,.084,.055);
        l=pool(p,n,float3(45.75,2.1,4.6),float3(1,.746,.457),1.122);
    }else if(p.x>30){
        float3 lamp=float3(40.687,1.229,5.007);
        float3 d=lamp-p;
        float len2=max(dot(d,d),.0001);
        float focus=1-smoothstep(.18,1.46,length(d.xz));
        float a=saturate(dot(n,d*rsqrt(len2)));
        float cone=.36+.64*smoothstep(-.22,.39,normalize(d).y);
        l=float3(1,.714,.413)*(.066+.934*a)*focus*cone*(.26+.74*shade)*.472/(.295+len2)*(1-_TitelFlackern);
        l+=pool(p,n,float3(41.55,2.33,5.65),float3(.426,.65,.79),.369);
        ambient=(float3(.053,.081,.088)+float3(.147,.104,.081)*focus)*(1-.66*_TitelAus27);
        l*=1-.76*_TitelAus27;
    }
    float flur=FlurEinfluss27(p);
    if(flur>.001){
        float3 direct=0,scatter=0;
        [unroll]for(int i=0;i<4;i++){
            float z=2+6*i;
            float3 fixture=float3(0,2.65,z);
            float3 tint=i==1||i==3?white:amber;
            float glow=hallGlow26(z)*(1-_Dim*step(abs(z-14),.1))*(1-_Switch*.57*step(abs(z-2),.1));
            direct+=pool(p,n,fixture,tint,3.36)*shadow19(p,n,i)*glow;
            float dz=p.z-z;
            scatter+=tint*NetzLampe27(fixture)*glow*.085/(1+.095*dz*dz+.14*p.x*p.x);
        }
        l=lerp(l,direct,flur);
        ambient=lerp(ambient,scatter,flur);
    }
    if(abs(p.x)<2.13)l+=pool(p,n,float3(-1.32,2.36,22.12),float3(.75,.89,.92),1.85)*smoothstep(20.65,22.12,p.z);
    if(p.x>12.25&&p.x<17.16&&p.z>10.9&&p.z<17.1){
        float3 lamp=float3(15.68,-1.79,12.02);
        float3 task=pool(p,n,lamp,float3(1,.672,.328),1.25)*shadow19(p,n,21);
        l+=task*(.4+.68*smoothstep(-1.95,-1.68,-p.y-3.54))*(1-smoothstep(-1.78,-1.31,p.y));
    }
    if(p.y>4.5&&p.z>=29.9){
        if(p.z>40.94){
            float day=smoothstep(40.85,44.9,p.z)*smoothstep(20.71,21.14,p.x);
            ambient+=float3(.382,.491,.568)*day;
            l+=pool(p,n,float3(21.86,9.43,45.55),float3(.683,.817,.973),8.6)*day;
            if(p.x<20.86){
                l*=.51;
                l+=pool(p,n,float3(19.49,6.83,40.86),float3(.84,.72,.56),1.31);
                l+=pool(p,n,float3(20.58,6.42,42.18),white,1.06);
            }
        }else if(p.x>22.4){
            l+=pool(p,n,float3(24.7,6.31,38.42),float3(.914,.894,.73),.714);
        }else if(p.x>19.3){
            float3 other=float3(20.85,7.475,src.z>35.5?32:38.9);
            l+=pool(p,n,other,white,2.24);
        }
    }
    if(p.x>17.09&&p.x<21.91&&p.y<0&&p.z>5.99&&p.z<8.95){
        float3 desk=float3(19,-.626,6.367);
        float3 d=desk-p;
        float falloff=(1-smoothstep(.42,1.98,length(d.xz)))*smoothstep(-.095,.176,d.y);
        l+=pool(p,n,desk,float3(1,.714,.408),1.49)*falloff;
    }
    if(p.x< -2.13&&p.x> -7.16&&p.z<14.8){
        float3 lamp=p.z<8.5?float3(-5.71,1.138,5.81):float3(-6.54,1.253,11.39);
        float3 d=lamp-p;
        float falloff=(1-smoothstep(.32,1.57,length(d.xz)))*(.15+.85*smoothstep(-.09,.164,d.y));
        l+=pool(p,n,lamp,float3(1,.659,.304),1.37)*falloff*(1-_Dim*.33-_TitelFlackern);
    }
    if(p.x>17&&p.z>21&&p.y<3)l+=pool(p,n,float3(19.13,-.65,24.76),float3(1,.71,.46),1.72);
    if(abs(p.x-20.85)<1.618 && p.z>26.31 && p.z<30.01){
        float3 lamp=float3(20.85,_Korb25+2.036,27.63);
        float inCar=(1-smoothstep(1.09,1.75,abs(p.z-27.63)))*(1-smoothstep(1.24,2.1,abs(p.y-_Korb25-1.11)));
        l+=pool(p,n,lamp,float3(1,.73,.445),2.68)*inCar;
        l+=pool(p,n,float3(20.85,7.475,32),float3(1,.789,.529),2.07);
        ambient*=.545+.32*inCar;
    }
    if(p.x>2.16 && p.x<7.1 && p.z>16.26 && p.z<21.76 && p.y>-.011){
        float falloff=saturate(1-length((p.xz-float2(4.5,19))*float2(.26,.28)));
        l+=pool(p,n,float3(4.5,2.638,19),float3(.84,.86,.764),1.09)*falloff;
        ambient+=float3(.017,.014,.009)*NetzLampe27(float3(4.5,2.638,19));
    }
    float focus=Torch27(p,n);
    float highlight=pow(saturate(dot(n,normalize(vl+ll))),9+smoothness*89);
    float glint=pow(saturate(dot(vl,n)),16+smoothness*94);
    if(p.x<30&&!((p.y>4.5)&&p.z>40.94)){ambient*=.76;l*=.92;}
    float3 lighting=ambient+l*intensity+specular*highlight*(1.9*smoothness*intensity*shade*lerp(NetzLampe27(src),0,flur))/(.78+dot(src-p,src-p));
    lighting+=focus*(float3(.98,.94,.82)+specular*.53*glint*smoothness);
    lighting+=float3(.58,.17,1.34)*UV27(p,n);
    if(_Red99>0 && p.z>36.0 && p.y>4){
        float3 source99=float3(21.54,7.20,39.52);
        float fade99=saturate(1-length(p-source99)*.22)*_Red99;
        lighting*=lerp(float3(1,1,1),float3(.85,.23,.19),fade99);
        lighting+=pool(p,n,source99,float3(1,.041,.012),4.4)*fade99;
    }
    return lighting;
}
#endif
