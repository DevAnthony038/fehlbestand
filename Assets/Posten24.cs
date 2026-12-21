using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Survey {
    Transform head24,coat24;
    readonly Transform[] gateLimbs24=new Transform[10];
    void WatchPose24(float time){
        if(!guard22)return;
        if(!head24){
            head24=guard22.Find("Schirm24");coat24=guard22.Find("Dienstrock24");
            for(int j=0;j<2;j++){
                string side=j==0?"L":"R";
                var a=gateLimbs24[j]=guard22.Find("Bein24"+side);
                var b=gateLimbs24[j+2]=a.Find("Schaft24"+side);
                gateLimbs24[j+4]=b.Find("Stiefel24"+side);
                var d=gateLimbs24[j+6]=guard22.Find("Oberarm24"+side);
                gateLimbs24[j+8]=d.Find("Unterarm24"+side);
            }
            guard22.Find("Abdruck").localPosition=V.up*.026f;
        }
        // Weight on the forward boot. He notices the movement and turns, without sliding on the floor.
        var turn=Ease24(time,.17f,.86f);var settle=Ease24(time,.54f,1.35f);
        float breath=.0024f*Mathf.Sin(3.1f*time);
        guard22.localPosition=new V(-.739f,.006f,11.46f);
        guard22.localRotation=Quaternion.Euler(0,12,0);
        float yaw=Quaternion.LookRotation(eye-head24.position).eulerAngles.y;
        float look=Mathf.Clamp(Mathf.DeltaAngle(guard22.eulerAngles.y+180,yaw),-39,39);
        head24.localRotation=Quaternion.Euler(-10+5*turn-2*settle,Mathf.Lerp(-34,look,turn),1.6f-settle);
        head24.localPosition=new V(-.007f,1.53f+breath,-.031f-.011f*turn);
        coat24.localScale=new V(1,1+breath*.59f,1+.005f*turn);
        for(int j=0;j<2;j++){
            float s=j==0?-1:1;
            float upper=j==0?16:-5;
            float lower=j==0?-8:-12;
            gateLimbs24[j].localRotation=Quaternion.Euler(upper,0,0);
            gateLimbs24[j+2].localRotation=Quaternion.Euler(lower,0,0);
            gateLimbs24[j+4].localRotation=Quaternion.Euler(-upper-lower,s*10,0);
            var arm=gateLimbs24[j+6];
            arm.localPosition=new V(s*.208f,1.418f+breath,0);
            arm.localRotation=Quaternion.Euler(j==0?-13+6*turn:-5+2*turn,j==0?-11:15,s*(4.4f+turn*1.9f));
            gateLimbs24[j+8].localRotation=Quaternion.Euler(j==0?35+14*turn-5*settle:15+3*turn,0,j==0?2:-6);
        }
    }
}
