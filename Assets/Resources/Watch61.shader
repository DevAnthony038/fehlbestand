Shader "Archive/Watch61" {
Properties {
    _MainTex("Enamel",2D)="white"{}
    _InWorld("Room lighting", Float)=0
}
SubShader {
    Tags { "RenderType"="Opaque" "DisableBatching"="True" }
    Pass {
        CGPROGRAM
        #pragma target 3.5
        #pragma vertex vert
        #pragma fragment frag
        #include "UnityCG.cginc"
        #include "../R19/Taschenlicht27.cginc"
        sampler2D _MainTex;
        float _InWorld;
        struct Point {
            float4 pos : SV_POSITION;
            float3 p : TEXCOORD0;
            float3 n : TEXCOORD1;
            float3 local : TEXCOORD2;
            float4 stock : COLOR;
        };
        Point vert(appdata_full v) {
            Point o;
            o.pos=UnityObjectToClipPos(v.vertex);
            o.p=mul(unity_ObjectToWorld,v.vertex).xyz;
            o.n=UnityObjectToWorldNormal(v.normal);
            o.local=v.vertex.xyz;
            o.stock=v.color;
            return o;
        }
        float grit(float2 p) {
            float3 v=frac(float3(p.x,p.y,p.x)*float3(.1031,.11369,.13787));
            v+=dot(v,v.yzx+19.19);
            return frac((v.x+v.y)*v.z);
        }
        float noise(float2 p) {
            float2 q=floor(p), f=frac(p);
            f=f*f*(3-2*f);
            return lerp(lerp(grit(q),grit(q+float2(1,0)),f.x),
                        lerp(grit(q+float2(0,1)),grit(q+float2(1,1)),f.x),f.y);
        }
        float groove(float phase) {
            return sin(phase)*(1-smoothstep(1,4,abs(ddx(phase))+abs(ddy(phase))));
        }
        fixed4 frag(Point i):SV_Target {
            float3 n=normalize(i.n), view=normalize(_WorldSpaceCameraPos-i.p);
            float2 uv=i.local.xy+float2(.4511,-.632)*i.local.z;
            float3 albedo=i.stock.rgb;
            float finish=i.stock.a;
            float face=1-step(.002,finish);
            float2 planar=i.local.xy;
            float radius=length(planar);
            float2 turn=planar-float2(.479,0);
            float r=length(turn);
            float cut=groove(490*r+1.4*sin(32*atan2(turn.y,turn.x+.00001)+r*51));
            float lathe=groove(978*radius);
            float stain=noise(uv*13)*.57+noise(uv*37)*.31+noise(uv*87)*.12;
            float flake=noise(uv*226);
            float streak=noise(uv*float2(24,625));
            float3 enamel=tex2D(_MainTex,planar/.834+.5).rgb;
            if (face>.5) {
                albedo=enamel*(.965+.05*stain);
                albedo*=1-.36*smoothstep(.363,.416,radius);
                finish=.12;
            } else {
                if (finish>.99) {
                    albedo*=1+.105*cut;
                    finish=.72+.085*cut;
                }
                float worn=smoothstep(.59,.83,stain);
                albedo*=.774+.32*stain+.083*(flake-.5)+.063*(streak-.5)+.025*lathe;
                albedo=lerp(albedo,albedo*float3(.36,.54,.48),worn*.54);
                finish*=.82+.31*stain-.31*worn;
            }
            float shine=pow(saturate(finish),2);
            float3 colour;
            if (_InWorld>.5) {
                float3 source=float3(sign(i.p.x)*4.5,2.64,i.p.z<8?5:i.p.z<15?12:19);
                float3 toLight=source-i.p;
                float3 light=normalize(toLight);
                float on=NetzWand27(i.p), torch=Torch27(i.p,n);
                float diffuse=(.1+.9*saturate(dot(n,light)))*2.65/(.9+dot(toLight,toLight));
                float spec=pow(saturate(dot(n,normalize(view+light))),32);
                colour=albedo*((float3(.11,.12,.117)+diffuse*float3(1,.79,.57))*on+.75*torch);
                colour+=albedo*Desk61(i.p,n);
                colour+=shine*(spec*.42*on+.15*torch*pow(saturate(dot(n,view)),27));
                colour+=float3(.54,.16,1.26)*UV27(i.p,n)*max(.12,albedo);
            } else {
                // Reflected broad sources travel across turned edges as the player turns the object.
                float3 N=mul((float3x3)UNITY_MATRIX_V,n);
                float3 V=mul((float3x3)UNITY_MATRIX_V,view);
                float3 R=reflect(-V,N);
                float3 key=normalize(float3(-.49,.62,.7));
                float3 fill=normalize(float3(.64,-.33,.58));
                float3 lit=float3(.35,.349,.34)+float3(.82,.76,.675)*saturate(dot(N,key));
                lit+=float3(.21,.247,.302)*saturate(dot(N,fill));
                float rim=pow(1-saturate(dot(N,V)),3);
                float softbox=pow(saturate(dot(R,key)),9);
                float window=pow(saturate(dot(R,fill)),17);
                float strip=pow(saturate(1-abs(R.x+.51*R.y+.19)),19)*saturate(.6+R.z);
                float3 gleam=float3(.74,.65,.49)*(softbox+.37*strip)+float3(.34,.45,.57)*window;
                colour=albedo*lit*lerp(1,1.06,face);
                colour+=shine*(gleam+rim*.285)*(.61+.55*albedo);
                colour+=face*.09*pow(saturate(dot(R,normalize(float3(-.5,.51,.69)))),5);
            }
            return float4(colour,1);
        }
        ENDCG
    }
    UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
}
}
