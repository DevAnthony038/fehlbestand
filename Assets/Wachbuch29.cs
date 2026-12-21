using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;

public partial class Survey {
    const float watchReady29=2.12f;
    float deskTime29;
    bool reverse29;
    Transform setAside29;
    V bookHome29,lampHome29;
    Q bookDir29,lampDir29;

    void WatchSide29(){
        var book=Cover26.parent;
        reverse29=V.Dot(eye-book.position,book.forward)>0;
        if(!reverse29)return;
        bookHome29=book.position;bookDir29=book.rotation;
        deskTime29=0;
        setAside29=drawn19==1?torchBody:drawn19==2?uvLamp:null;
        if(setAside29&&!setAside29.gameObject.activeSelf)setAside29=null;
        if(setAside29){lampHome29=setAside29.position;lampDir29=setAside29.rotation;}
    }
    void RestoreWatch29(){
        if(!reverse29)return;
        Cover26.parent.SetPositionAndRotation(bookHome29,bookDir29);
        if(setAside29){
            setAside29.SetPositionAndRotation(lampHome29,lampDir29);
            glove.SetPositionAndRotation(lampHome29,lampDir29);
            glove.gameObject.SetActive(true);
        }
        reverse29=false;setAside29=null;
    }
    float DeskTurn29=>Ease24(deskTime29,.994f,1.811f);
    void MoveWatch29(float dt){
        float old=deskTime29;
        deskTime29=Mathf.Clamp(old+dt,0,watchReady29);
        if(setAside29&&old<.591f&&deskTime29>=.591f)Foley26("Griff",setAside29.position,.27f);
        if(old<1&&deskTime29>=1)Foley26("Blatt",bookHome29,.39f,true);
        // Rotate across the blotter, keeping the open spread between the telephone and inkpot.
        float t=DeskTurn29;
        var across=bookDir29*V.forward*(.112f*Mathf.Sin(Mathf.PI*t));
        Cover26.parent.SetPositionAndRotation(bookHome29+across,bookDir29*Q.Euler(0,180*t,0));
    }
    void DeskLamp29(){
        var right=bookDir29*V.left;
        var away=bookDir29*V.back;
        var seat=bookHome29+right*.371f+V.up*.047f;
        float f=Ease24(deskTime29,0,.61f);
        var pos=V.Lerp(lampHome29,seat,f)+V.up*(.104f*Mathf.Sin(Mathf.PI*f));
        var rot=Q.Slerp(lampDir29,Q.LookRotation(away,V.up)*Q.Euler(0,0,90),f);
        setAside29.SetPositionAndRotation(pos,rot);
        float letGo=Ease24(deskTime29,.52f,.814f);
        glove.gameObject.SetActive(letGo<1);
        glove.SetPositionAndRotation(pos+(right*.372f-away*.24f+V.up*.104f)*letGo,rot);
    }
    void TurnWatchByHand29(){
        float weight=Ease24(deskTime29,.71f,.991f)*(1-Ease24(deskTime29,1.818f,watchReady29));
        reach26.gameObject.SetActive(weight>.008f);
        if(weight<=.008f)return;
        var point=Cover26.TransformPoint(new V(.108f,.009f,.079f));
        ReachPose26(point,weight,.49f,DeskTurn29*38,-27);
    }
}
