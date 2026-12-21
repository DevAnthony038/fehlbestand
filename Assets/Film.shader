Shader "Archive/Film" { Properties { _MainTex("Image",2D)="white"{} }
SubShader { Pass { ZWrite Off ZTest Always Cull Off
CGPROGRAM
#pragma target 3.5
#pragma vertex vert_img
#pragma fragment frag
#include "UnityCG.cginc"
sampler2D _MainTex;float4 _MainTex_TexelSize; float _Amount, _Loss26, _BunkerAus27, _BunkerTorch27;
UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
float zview(float2 uv){return LinearEyeDepth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture,uv));}
float3 viewPoint(float2 uv,float z,float2 invScale){
    return float3((2*uv-1)*invScale*z,z);
}
// Local darkening along joinery and floor contacts. Reject samples across large depth jumps.
float occlusion(float2 uv){
    float z=zview(uv);
    if(z<.16||z>19.5)return 1;
    float2 invScale=1/float2(unity_CameraProjection._m00,unity_CameraProjection._m11);
    float3 c=viewPoint(uv,z,invScale);
    float2 pixel=abs(_MainTex_TexelSize.xy);
    float2 dx=float2(pixel.x,0)*1.6,dy=float2(0,pixel.y)*1.6;
    float3 u=viewPoint(uv+dx,zview(uv+dx),invScale)-c;
    float3 v=c-viewPoint(uv-dx,zview(uv-dx),invScale);
    float3 r=viewPoint(uv+dy,zview(uv+dy),invScale)-c;
    float3 q=c-viewPoint(uv-dy,zview(uv-dy),invScale);
    float3 n=normalize(cross(abs(r.z)<abs(q.z)?r:q,abs(u.z)<abs(v.z)?u:v));
    float a=frac(52.982*frac(dot(floor(uv/pixel),float2(.06711,.005837))))*6.283185;
    float2 rot=float2(cos(a),sin(a));
    float result=0;
    [unroll] for(int k=0;k<12;k++){
        float f=(k+.5)/12;
        float2 t=uv+rot*(.003+.104*f*f)/(z*invScale);
        float3 delta=viewPoint(t,zview(t),invScale)-c;
        float d2=max(dot(delta,delta),.0000001);
        result+=max(0,(dot(n,delta)-.002)*rsqrt(d2)-.078)*saturate(1-d2*12);
        rot=mul(float2x2(-.73737,-.67549,.67549,-.73737),rot);
    }
    return max(.54,1-result*.13);
}
fixed4 frag(v2f_img i):SV_Target{
 float2 sampleUV=i.uv;
 #if UNITY_UV_STARTS_AT_TOP
 if(_MainTex_TexelSize.y<0)sampleUV.y=1-sampleUV.y;
 #endif
 float2 d=i.uv-.5;
 float g=frac(52.982*frac(dot(floor(i.pos.xy)+floor(_Time.y*26),float2(.06711,.005837))));
 float3 col=tex2D(_MainTex,i.uv).rgb;
 col*=occlusion(sampleUV)*(1-.38*dot(d,d));
 col=col*(1.07-.054*col);
 if(_Loss26>.001){
    float grey=dot(col,float3(.26,.65,.09));
    col=lerp(col,grey*float3(.88,.696,.49),_Loss26*.94);
    col*=1-_Loss26*saturate(.31+1.87*dot(d,d));
 }
 // Apply the mains blackout to the 3D view only; the journal and HUD remain readable.
 float2 wallBeam=d*float2(abs(_MainTex_TexelSize.z/_MainTex_TexelSize.w),1);
 float beam=(1-smoothstep(.105,.47,length(wallBeam)))*_BunkerTorch27;
 float exposed=lerp(1,_BunkerTorch27>1.5?1:beam,_BunkerAus27);
 return float4(col*exposed+(g-.5)*_Amount*.65*(1-_BunkerAus27),1);
}
ENDCG
} } }
