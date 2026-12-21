using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Survey {
    public Transform lockerDoor26,lock26;
    public Transform[] wheels26,keys26;
    sealed partial class Stand19 { public bool lampDoor; }
    bool lockerOpen26;
    float lockerT26;
    bool LockerBusy26=>lockerDoor26&&lockerT26!=(lockerOpen26?1:0);
    V dialEye26;
    Quaternion dialView26;
    float dialT26,slideKnob26;
    void SetLocker26(bool open){
        lockerOpen26=open;lockerT26=open?1:0;
        PoseLocker26();
    }
    void PoseLocker26(){
        if(lockerDoor26)lockerDoor26.localRotation=Quaternion.Euler(0,-90-108*Ease24(lockerT26,0,1),0);
    }
    void ResetProps26(){
        stepTarget26=null;SetLocker26(false);dialT26=0;click26=0;slideKnob26=0;
        if(wheels26!=null)foreach(var t in wheels26)if(t)t.localRotation=Quaternion.identity;
    }
    void EnterDial26(){
        dialEye26=cam.transform.localPosition;dialView26=cam.transform.localRotation;
        dialT26=0;Open("Zahl22");
    }
    void LeaveDial26(bool valid){
        cam.transform.SetLocalPositionAndRotation(dialEye26,dialView26);
        dialT26=0;Open(valid?"Auszug22":"");
    }
    void MoveProps26(float dt){
        if(LockerBusy26){
            float next=Mathf.MoveTowards(lockerT26,lockerOpen26?1:0,dt*1.27f);
            V q=Quaternion.Euler(0,90+108*Ease24(next,0,1),0)*(transform.position-lockerDoor26.position);
            if(q.x<-.27f||q.x>.915f||Mathf.Abs(q.z)>.339f||!lockerOpen26&&q.z>0){
                lockerT26=next;PoseLocker26();
                if(!LockerBusy26){Foley26("Marke",lockerDoor26.position,.42f);RequestStand();}
            }
        }
        if(!lock26)return;
        slideKnob26=Mathf.MoveTowards(slideKnob26,0,dt);
        for(int j=0;j<2;j++){
            float press=((j==1&&slideKnob26>0)||(j==0&&slideKnob26<0))?Mathf.Sin(Mathf.PI*Mathf.Abs(slideKnob26)/.188f):0;
            keys26[j].localPosition=new V((2*j-1)*.137f,0,press*.0098f);
            var drum=wheels26[j];
            var stop=Quaternion.Euler((j==0?count22/10:count22%10)*-36,0,0);
            drum.localRotation=Quaternion.RotateTowards(drum.localRotation,stop,dt*257);
        }
        if(page=="Zahl22"){
            dialT26+=dt;
            float u=reduced19?1:Ease24(dialT26,0,.485f);
            var camera=cam.transform;
            var destination=lock26.TransformPoint(new V(0,.026f,-.591f));
            camera.localPosition=V.Lerp(dialEye26,camera.parent.InverseTransformPoint(destination),u);
            var aim=lock26.TransformPoint(new V(0,-.059f,-.068f))-destination;
            camera.localRotation=Quaternion.Slerp(dialView26,Quaternion.Inverse(camera.parent.rotation)*Quaternion.LookRotation(aim),u);
            cam.fieldOfView=Mathf.Lerp(68,36,u);
        }
    }
}
