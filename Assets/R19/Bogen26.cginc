// Bind every glyph and the ruled leaf to the very same moving coordinate frame.
// At both resting poses the page lies flat. The outer corner leads the lower edge.
float _Turning26;
float4x4 _FromPage26, _ToPage26;
float3 bend26(float3 wp){
    float3 q=mul(_ToPage26,float4(wp,1)).xyz;
    float u=saturate(q.x*4.48);
    float v=q.z*3.165;
    q.x-=_Turning26*_Turning26*u*u*.0094;
    q.y+=_Turning26*(sin(3.14159265*u)*.027+u*u*(.0047+v*.025));
    return mul(_FromPage26,float4(q,1)).xyz;
}
