#ifndef TASCHENLICHT27_INCLUDED
#define TASCHENLICHT27_INCLUDED
float3 _Beam,_TorchOrigin27,_UVLamp,_UVOrigin27;
float _NetzStufe27;
float4 _Desk61;
float3 Desk61(float3 p,float3 n){
    float3 beamVec = p-_Desk61.xyz;
    float d2=max(dot(beamVec,beamVec),.0001);
    float3 dir=beamVec*rsqrt(d2);
    float beam=smoothstep(.03,.81,dot(dir,normalize(float3(.21,-1,-.38))));
    float shade=(.12+.88*beam)*(.16+.84*saturate(dot(n,-dir)));
    return _Desk61.w*float3(1,.731,.395)*shade*2.7*(1-smoothstep(.25,1.3,d2))/(1+10*d2);
}
float NetzLampe27(float3 fixture){
    if(fixture.x>30)return 1;
    float stage=fixture.y>4.5?6:fixture.x>7.16?5:
        abs(fixture.x)<1.9?(fixture.z<5?2:fixture.z<11?1:fixture.z<17?3:4):
        fixture.z<8.5?2:fixture.z<15?3:4;
    return step(stage,_NetzStufe27);
}
float FlurEinfluss27(float3 p){
    return (1-smoothstep(1.76,2.16,abs(p.x)))*(1-smoothstep(2.93,3.5,p.y))*(1-smoothstep(21.3,22.95,p.z));
}
float FlurSchein27(float3 p){
    float spread=0;
    [unroll]for(int i=0;i<4;i++){
        float3 lamp=float3(0,2.65,2+6*i);
        float dz=p.z-lamp.z;
        spread+=NetzLampe27(lamp)/(1+.095*dz*dz+.13*p.x*p.x);
    }
    return saturate(spread);
}
float NetzWand27(float3 p){
    if(p.y<-60)return 1;
    return lerp(NetzLampe27(p),FlurSchein27(p),FlurEinfluss27(p));
}
float Torch27(float3 p,float3 n){
    float3 ray=p-_TorchOrigin27;
    float d2=max(dot(ray,ray),.0001);
    float3 fromLamp=ray*rsqrt(d2);
    float aim=dot(fromLamp,_Beam);
    float spot=.37*smoothstep(.864,.966,aim)+.63*smoothstep(.948,.994,aim);
    return 2.45*spot*saturate(dot(n,-fromLamp)+.17)/(1+.13*d2);
}
float UV27(float3 p,float3 n){
    float3 ray=p-_UVOrigin27;
    float d2=max(dot(ray,ray),.0001);
    float3 fromLamp=ray*rsqrt(d2);
    return smoothstep(.846,.986,dot(fromLamp,_UVLamp))*saturate(dot(n,-fromLamp)+.14)/(1+.18*d2);
}
#endif
