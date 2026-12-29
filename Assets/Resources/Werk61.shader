Shader "Fehlbestand/Werk61" {
Properties {
 _Farbe("Finish",Color)=(.22,.25,.23,1)
 _Typ("Surface",Float)=0
}
SubShader { Tags { "RenderType"="Opaque" "DisableBatching"="True" }
Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.5
 #include "UnityCG.cginc"
 #include "../R19/Licht19.cginc"
 float4 _Farbe;
 float _Typ;
 struct Data {float4 pos:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;float3 p:TEXCOORD2;float3 localN:TEXCOORD3;};
 Data vert(appdata_base v) {
    Data o;o.pos=UnityObjectToClipPos(v.vertex);o.w=mul(unity_ObjectToWorld,v.vertex).xyz;
    o.n=UnityObjectToWorldNormal(v.normal);o.p=v.vertex.xyz;o.localN=v.normal;return o;
 }
 float hash(float2 p){float3 p3=frac(p.xyx*float3(.1031,.1030,.0973));p3+=dot(p3,p3.yzx+33.33);return frac((p3.x+p3.y)*p3.z);}
 float grain(float2 p){
   float2 i=floor(p),u=frac(p);u*=u*(3-2*u);
   return lerp(lerp(hash(i),hash(i+float2(1,0)),u.x),lerp(hash(i+float2(0,1)),hash(i+1),u.x),u.y);
 }
 fixed4 frag(Data i) : SV_Target {
    float3 n=normalize(i.n),eye=normalize(_WorldSpaceCameraPos-i.w);
    float3 b=abs(i.localN);
    float2 uv=b.z>.69?i.p.xy:b.y>.69?i.p.xz:i.p.zy;
    float m=grain(uv*16)*.36+grain(uv*64)*.25+grain(uv*284)*.22+grain(uv*875)*.17;
    float2 sc=mul(float2x2(.908,.418,-.418,.908),uv);
    float etch=smoothstep(.78,.917,grain(sc*float2(19,670)))*smoothstep(.41,.69,m);
    if(_Typ==7){
       float2 q=i.w.xy-float2(0,-80);
       float fabric=grain(q*float2(321,32))*.08+grain(q*float2(91,411))*.065+.86;
       float3 dye=lerp(float3(.039,.043,.039),float3(.155,.146,.119),exp(-dot(q,q)*.37));
       return float4(dye*fabric*(.92+.135*m),1);
    }
    bool studio=i.w.y<-60;
    float3 L=normalize(float3(-.51,.68,-.58));
    float3 rim=normalize(float3(.56,.24,.82));
    float3 ref=reflect(-eye,n);
    float grazing=1-saturate(dot(eye,n));
    float metal=(_Typ==1||_Typ==2||_Typ==4)?1:.12;
    float patina=smoothstep(.61,.79,m);
    float3 base=_Farbe.rgb*(.756+.46*m);
    if(_Typ==11){
        float2 ring=uv*float2(7,215);
        ring.y+=grain(uv*12)*3.6;
        base*=.59+.54*grain(ring)+.32*grain(ring*float2(3,5));
    }
    if(_Typ<4)base=lerp(base,float3(.14,.096,.058),patina*.54);
    base+=etch*float3(.21,.18,.12);
    float glint=pow(saturate(dot(normalize(eye+L),n)),_Typ==2?72:31);
    float strip=smoothstep(.74,.97,ref.y)*.45+smoothstep(.82,.99,ref.x)*.18;
    float3 shine=(glint*.78+strip+pow(grazing,3)*.33)*lerp(float3(.84,.9,1),base*1.5,metal*.45)*(.23+.77*metal);
    float3 light=studio?float3(.43,.412,.398)+float3(1,.854,.696)*saturate(dot(n,L))*.92+float3(.57,.72,.83)*saturate(dot(n,rim))*.71:
       roomLight(i.w,n,_WorldSpaceCameraPos-i.w,roomLamp(i.w),.34+.17*metal,.12*metal*_Farbe.rgb)+Desk61(i.w,n);
    if(!studio)light*=.91/(1+.61*max(0,max(light.r,max(light.g,light.b))-.29));
    if(_Typ==5)return float4(lerp(float3(.69,.66,.55)*light,float3(1.43,1.17,.79),_Desk61.w),1);
    if(_Typ==6)return float4(base*light,1);
    return float4(base*light+shine*(studio?1:.16*saturate(light.r)),1);
 }
 ENDCG
}
UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
}
}