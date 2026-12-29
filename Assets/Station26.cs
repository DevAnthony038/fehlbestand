using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Survey {
    public Transform loadNeedle26;
    readonly float[] tags26=new float[4];
    float transportTime26,leverTime26;
    bool TransportBusy26=>transportTime26>0||leverTime26>0;

    void SeatTransport26(){
        transportTime26=leverTime26=0;
        PoseTransport26(1);
    }
    void PoseTransport26(float dt){
        if(!loadNeedle26)return;
        float count=0;
        for(int i=0;i<4;i++){
            float goal=(carriers&(1<<i))!=0?1:0;
            float a=tags26[i]=grab61==Grab61.Flip&&blade81==i?Mathf.Lerp(goal,1-goal,travel61):Mathf.MoveTowards(tags26[i],goal,dt*4.9f);
            float u=Ease24(a,0,1);
            tagsI[i].localRotation=Quaternion.Euler(0,180*u,0);
            count+=u;
        }
        loadNeedle26.localRotation=Quaternion.Euler(0,0,(count-2)*37.5f);
        float start=Ease24(.68f-leverTime26,.03f,.378f);
        float pull=grab61==Grab61.Trip?travel61:releasedH?start:start*Ease24(leverTime26,0,.303f)*.65f;
        tripH.localPosition=new V(0,1.494f-.19f*pull,.344f);
    }
    void TransportTick26(float dt){
        if(!TransportBusy26)return;
        transportTime26=Mathf.Max(0,transportTime26-dt);
        leverTime26=Mathf.Max(0,leverTime26-dt);
        PoseTransport26(dt);
        if(!TransportBusy26)RequestStand();
    }
}
