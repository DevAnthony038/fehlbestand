Shader "Bau17/Schutzlack30" {
Properties {
    _Paint30("Lack",Color)=(.26,.36,.345,1)
    _Form30("Kessel / Blech / Rohr",Float)=0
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
 float4 _Paint30;
 float _Form30;
 struct Vary {
    float4 pos:SV_POSITION;
    float3 wp:TEXCOORD0;
    float3 normal:TEXCOORD1;
    float3 local:TEXCOORD2;
    float3 size:TEXCOORD3;
    float3 face:TEXCOORD4;
    float2 tag:TEXCOORD5;
 };
 Vary vert(appdata_full a){
    Vary o;
    o.pos=UnityObjectToClipPos(a.vertex);
    o.wp=mul(unity_ObjectToWorld,a.vertex).xyz;
    o.normal=UnityObjectToWorldNormal(a.normal);
    o.size=float3(length(unity_ObjectToWorld._m00_m10_m20),length(unity_ObjectToWorld._m01_m11_m21),length(unity_ObjectToWorld._m02_m12_m22));
    o.local=a.vertex.xyz*o.size;
    o.face=abs(a.normal);
    o.tag=float2(round(255*a.color.r),frac(unity_ObjectToWorld._m03*.463));
    return o;
 }
 float grain30(float2 cell){
    float3 a=frac(cell.xyx*float3(.1391,.1721,.1631));
    a+=dot(a,a.yzx+25.49);
    return frac((a.x+a.z)*a.y);
 }
 float mottling30(float2 uv){
    float2 a=floor(uv),t=frac(uv);t=t*t*(3-2*t);
    return lerp(lerp(grain30(a),grain30(a+float2(1,0)),t.x),
                lerp(grain30(a+float2(0,1)),grain30(a+1),t.x),t.y);
 }
 float4 frag(Vary i):SV_Target {
    float3 p=i.wp,n=normalize(i.normal),q=i.local;
    bool tank=_Form30<.5,plate=abs(_Form30-1)<.5;
    // The original casting identifies the dial, needle, bands and brasswork by vertex colour.
    float part=round(i.tag.x);
    bool band=tank&&(part==73||part==150),brass=tank&&part==187;
    bool dial=tank&&(part==236||part==37||part==152);
    float2 uv=plate?(i.face.y>.6?q.xz:i.face.x>.6?q.zy:q.xy):
              float2(atan2(q.x,q.z+.00001)*(tank?.468:i.size.x*.5),q.y);
    if(tank&&q.z>.49)uv=q.xy;
    float2 st=uv+float2(11.6,2.15)*i.tag.y;
    float stain=mottling30(st*4.6);
    float patina=mottling30(st*23+stain*.42);
    float grain=mottling30(st*162);
    float tooth=mottling30(st*539);
    float streak=mottling30(st*float2(87,4.4)+.63*patina);
    float3 base=_Paint30.rgb*(.785+.19*stain+.142*patina+.07*grain-.052*streak);
    float rough=.68+.09*grain-.067*patina;
    float metal=.036;
    float height=.00012*grain+.000054*tooth;
    float3 gap=i.size*.5-abs(q)+i.face;
    float edge=plate?1-smoothstep(.001,.014,min(gap.y,min(gap.x,gap.z))):0;
    if(tank&&!band&&!brass&&!dial){
        float ring=min(abs(abs(q.y)-.58),abs(abs(q.y)-.92));
        float runoff=(1-smoothstep(.028,.184,ring))*(.38+.62*streak);
        // Rolled longitudinal joint and a recessed bead next to each compression band.
        float dist=abs(uv.x-.295+.0012*(grain-.5));
        float bead=1-smoothstep(.002,.008,dist);
        float shoulder=1-smoothstep(.032,.052,ring);
        float fold=1-smoothstep(.001,.004,abs(dist-.009));
        base*=1-.24*fold-.31*shoulder-.18*runoff+.086*bead;
        height+=.00145*bead*(.81+.19*sin(uv.y*622))-.00039*fold+.00093*shoulder;
        edge=saturate(bead*.9+shoulder+.29*runoff);
        float bottom=1-smoothstep(-1.04,-.51,q.y+.082*patina);
        base=lerp(base,float3(.15,.125,.091),bottom*(.34+.23*streak));
        rough+=.08*bottom;
    }
    if(band||brass){
        metal=brass?.85:.74;
        rough=(brass?.45:.56)+.105*patina;
        base=(brass?float3(.65,.469,.257):part==150?float3(.464,.462,.412):float3(.219,.247,.243))
             *(.71+.33*patina+.18*grain);
        edge=.49+.22*stain;
    }
    // Chipped edges expose dark steel. Isolated corrosion collects mostly around the seams.
    float wear=smoothstep(.76,.92,.38*grain+.32*patina+.24*edge+.22*tooth);
    float oxide=smoothstep(.69,.87,.44*patina+.22*streak+.23*tooth+.22*edge);
    height-=.00034*wear+.00018*oxide;
    base=lerp(base,brass?float3(.84,.67,.34):float3(.415,.404,.361),wear);
    base=lerp(base,brass?float3(.13,.226,.175):float3(.305,.152,.081),oxide*.82);
    rough=saturate(rough-.21*wear+.19*oxide);
    metal=lerp(metal,.86,wear)*(1-.92*oxide);
    if(dial){
        base=part==236?float3(.834,.772,.607)*(.96+.06*grain):part==37?float3(.116,.124,.098):float3(.527,.157,.096);
        height=0;metal=0;rough=.82;
    }
    float3 a=cross(ddy(p),n),b=cross(n,ddx(p));float det=dot(ddx(p),a);
    float3 slope=sign(det)*(ddx(height)*a+ddy(height)*b)/max(.00000003,abs(det));
    n=normalize(n-clamp(slope,-.22,.22));
    if(_Probe>.5)return float4(base,1);
    float3 src=roomLamp(p),v=_WorldSpaceCameraPos-p;
    float3 f0=lerp(float3(.04,.04,.04),base,metal);
    float3 light=roomLight(p,n,v,src,1-rough,.21+2.32*f0);
    float3 rgb=base*light;
    return float4(lerp(rgb,float3(.044,.062,.060)*NetzLampe27(src),1-exp(-length(v)*.016)),1);
 }
 ENDCG
 }
 UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
}
}
