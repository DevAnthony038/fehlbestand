Shader "Bau17/Frühnebel" {
    SubShader {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass {
        CGPROGRAM
        #pragma target 3.5
        #pragma vertex vert
        #pragma fragment frag
        #include "UnityCG.cginc"
        struct sky {float4 p:SV_POSITION; float3 ray:TEXCOORD0;};
        sky vert(float4 vertex:POSITION){sky s;s.p=UnityObjectToClipPos(vertex);s.ray=vertex.xyz;return s;}
        float h(float2 p){float3 a=frac(p.xyx*.1031);a+=dot(a,a.zyx+31.7);return frac((a.x+a.y)*a.z);}
        float n(float2 p){
            float2 f=frac(p),i=floor(p);f=f*f*(3-2*f);
            return lerp(lerp(h(i),h(i+float2(1,0)),f.x),lerp(h(i+float2(0,1)),h(i+1),f.x),f.y);
        }
        float4 frag(sky s):SV_Target{
            float3 r=normalize(s.ray),sun=normalize(float3(.29,.103,1));
            float v=clamp(r.y,0,1),p=saturate(dot(sun,r));
            float3 horizon=float3(.695,.71,.693)+pow(p,4)*float3(.197,.082,.008);
            float3 zenith=float3(.235,.331,.422);
            float3 c=lerp(horizon,zenith,pow(v,.582));
            float2 a=r.xz/(v+.089)*float2(1.7,3.8)+float2(.0043*_Time.y,13.4);
            float vapor=.50*n(a)+.246*n(a*2.1)+.161*n(a*4.44)+.093*n(a*9.39);
            c=lerp(c,float3(.418,.471,.513)+.08*vapor,.512*smoothstep(.357,.77,vapor)*smoothstep(.065,.36,v));
            c+=float3(1,.629,.247)*(.092*pow(p,8)+.188*pow(p,67)+.214*pow(p,506));
            c+=float3(.28,.306,.242)*smoothstep(.999874,.999948,p);
            return float4(c,1);
        }
        ENDCG
        }
    }
}
