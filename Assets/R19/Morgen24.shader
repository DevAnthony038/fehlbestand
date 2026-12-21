Shader "Bau17/Im Hof" {
Properties {
    _Ground("Splitt",2D)="gray"{} _Bark("Holz",2D)="gray"{}
    _Paint("Anstrich",2D)="gray"{} _Plaster("Staub",2D)="gray"{}
}
SubShader {
    Tags{"RenderType"="Opaque"}
    Pass {
    CGPROGRAM
    #pragma target 3.5
    #pragma vertex vert
    #pragma fragment frag
    #include "UnityCG.cginc"
    sampler2D _Ground,_Bark,_Paint,_Plaster;
    struct IO { float4 pos:SV_POSITION;float4 tint:COLOR;float2 uv:TEXCOORD0;float3 p:TEXCOORD1;float3 n:TEXCOORD2;float2 edge:TEXCOORD3; };
    IO vert(appdata_full v) {
        IO o; o.pos=UnityObjectToClipPos(v.vertex);o.tint=v.color;o.uv=v.texcoord.xy;
        o.edge=v.texcoord1.xy;o.p=mul(unity_ObjectToWorld,v.vertex).xyz;o.n=UnityObjectToWorldNormal(v.normal);
        return o;
    }
    float4 frag(IO v):SV_Target {
        float3 n=normalize(v.n),p=v.p,view=_WorldSpaceCameraPos-p;
        float3 d=normalize(view);
        float3 sun=normalize(float3(.29,.103,1));
        float r=length(view),cat=floor(v.tint.a*255+.5);
        float2 uv=v.uv,ground=p.xz-float2(21.59,45.25);
        float3 albedo=v.tint.rgb;
        float3 gravel=tex2D(_Ground,uv*.619).rgb;
        float grain=tex2D(_Plaster,uv*1.77).r;
        float rust=tex2D(_Paint,uv*1.41).r;
        float wood=tex2D(_Bark,uv*1.103).r;
        float3 base=albedo*(.62+gravel*.69+.22*(grain-.71));
        float spec=.092;
        if(cat==1)base=albedo*(.53+wood*.97);
        if(cat==2||cat==3){base=albedo*(.44+rust*.85+grain*.14);spec=.238;}
        if(cat==8){base=albedo*(.98+grain*.16);spec=.506;}
        float3 fog=float3(.694,.702,.674)+float3(.164,.084,.022)*saturate(-dot(sun,d));
        float3 irradiance=float3(.454,.534,.607)*(.896+.46*n.y)+float3(1,.713,.396)*saturate(dot(n,sun))*1.104;
        float light=pow(saturate(dot(normalize(sun+d),n)),34);
        float3 col=base*irradiance+spec*light*float3(1,.85,.58);
        if(cat==10)col=albedo*.793;
        if(p.y<6.846&&n.y>.79){
            float wet=smoothstep(.15,.55,tex2D(_Ground,ground*.0621).g+gravel.r*.12);
            float glimmer=pow(saturate(-dot(sun.xz,d.xz)),9)*smoothstep(.26,.65,gravel.g+.28*wet);
            col=base*(float3(.638,.708,.774)+gravel.r*.44)*(.88+.19*wet);
            col+=float3(.412,.296,.16)*glimmer;
            // Cool cast shadow at the stair mouth and contact shadows at the bases of the posts.
            col*=.631+.369*smoothstep(-.033,.026,ground.y+.289*ground.x-1.11);
            float fenceDistance=ground.y-4.81;
            float dx=ground.x-fenceDistance*.29;
            float posts=abs(frac((dx+1.63)/2.61+.5)-.5);
            col*=1-.212*(1-smoothstep(.017,.039,posts))*saturate(1+fenceDistance*.168)*step(fenceDistance,0);
            col*=.76+.24*smoothstep(.03,.31,abs(fenceDistance));
        }
        col*=clamp(v.edge.y,.56,1);
        float mist=1-exp(-max(0,r-1)*(.0406+.0161*saturate(9-p.y)));
        mist=max(mist,smoothstep(22,31,r));
        return float4(lerp(col,fog,mist),1);
    }
    ENDCG
    }
}
}
