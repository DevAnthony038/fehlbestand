using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Survey {
    public Transform call25;
    public Transform[] gateGrid25=new Transform[2],gateEdge25=new Transform[2],gateBars25=new Transform[16];
    public BoxCollider[] gateStop25=new BoxCollider[2];
    public void PoseLift25(float t){
        if(!call25)return;
        float height=8*Mathf.SmoothStep(0,1,Mathf.InverseLerp(.121f,.881f,t));
        car.position=V.up*height;
        Shader.SetGlobalFloat("_Korb25",height-3);
        call25.localPosition=new V(.666f+.022f*Mathf.Sin(Mathf.PI*Mathf.Clamp01(t/.044f)),1.45f,-.08f);
        for(int j=0;j<2;j++){
            float extent=j==0?Ease24(t,.014f,.113f):1-Ease24(t,.892f,.997f);
            var grid=gateGrid25[j];
            float width=Mathf.Lerp(.215f,1.424f,extent);
            grid.localScale=new V(width/1.424f,1,1);
            grid.localPosition=new V(-.712f+width*.5f,0,0);
            gateEdge25[j].localPosition=new V(-.712f+width,0,0);
            for(int i=0;i<8;i++)gateBars25[j*8+i].localPosition=new V(-.712f+width*i/8f,0,0);
            gateStop25[j].enabled=j==0?t>0:t<1;
        }
    }
    void Carry25(float dt){
        float before=ride;
        ride=Mathf.Min(1,ride+dt/7.23f);
        float floor=8*Mathf.SmoothStep(0,1,Mathf.InverseLerp(.121f,.881f,ride));
        // Advance the grounded controller before raising its floor. Ordinary walking and looking run afterwards.
        motor.Move(V.up*(floor-car.position.y));
        PoseLift25(ride);
        Physics.SyncTransforms();
        if(before<.115f&&ride>=.115f)Sound(7,car.position+new V(20.85f,-1.84f,26.52f));
        if(before<.885f&&ride>=.885f)Sound(3,car.position+new V(20.85f,-1.84f,28.74f));
        if(before<.71f&&ride>=.71f)SetUpperSky23(floor);
        if(ride<1)return;
        ascending=false;RequestStand();
        Sound(12,call25.position);Say("Ein Luftzug. Aber die Treppe ist noch hinter der Schleuse.",5);
    }
}
