using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;

public partial class Survey {
    public Transform thumb26,reach26;
    public Transform[] fingers26;
    Transform heldPart26;
    V partPoint26;
    string contact26="";
    float reachTime26,reachLength26,switchTime26;
    bool reaching26=>reachTime26<reachLength26;
    bool TouchPage26=>reaching26&&reachTime26<.243f&&page!=""&&page!="Liste22"&&page!="Zahl22"&&page!="Auszug22"&&page!="Wache22"&&page!="Verloren"&&!InTitle&&!Paused26&&page!="End";

    void Relax26(){
        contact26="";heldPart26=null;reachLength26=reachTime26=switchTime26=click26=0;
        if(reach26)reach26.gameObject.SetActive(false);
        if(thumb26)thumb26.SetLocalPositionAndRotation(V.zero,Q.identity);
    }
    void StartReach26(string id,Transform fixture,V local,float length=.566f){
        if(!reach26)return;
        contact26=id;heldPart26=fixture;partPoint26=local;
        reachLength26=length;reachTime26=0;
    }
    void AimReach26(RaycastHit hit){
        if(target==""||Prompt()=="")return;
        if(target=="Türblatt"&&facing){
            var grip=facing.handle;
            StartReach26(target,grip,new V(Mathf.Sign(grip.InverseTransformPoint(eye).x)*.153f,0,-.099f),.547f);
        }else if(target=="Lampenfach")StartReach26(target,lockerDoor26,new V(.533f,0,.087f),.64f);
        else if(target=="Toggle")StartReach26(target,toggle,V.zero,.76f);
        else if(target.StartsWith("Band")&&target.Length==5){
            int i=target[4]-48;var bail=BookBail26(i);
            if(bail)StartReach26(target,bail,new V(0,-.055f,.002f),.598f);
            else if(bookPins19!=null&&i>=0&&i<bookPins19.Length&&bookPins19[i])
                StartReach26(target,bookPins19[i],bookPins19[i].InverseTransformPoint(hit.point),.598f);
        }
        else if(target=="Freigabe")StartReach26(target,tripH,V.zero,.62f);
        else if(target.StartsWith("Trage"))StartReach26(target,tagsI[target[5]-48],V.zero,.471f);
        else if(target.StartsWith("Hahn"))StartReach26(target,taps26[target[4]-48],V.zero,.581f);
        else if(target.StartsWith("Kreis"))StartReach26(target,knives26[target[5]-48],new V(0,-.139f,.128f),.531f);
        else if(target.StartsWith("Fach")&&target.Length==5)StartReach26(target,bins19[target[4]-48],new V(0,0,.064f),.623f);
        else if(target=="Auszug22"&&(records22&2)==0)return;
        else if(target.StartsWith("Lade24")||target=="Auszug22"){
            int i=target=="Auszug22"?4:target[6]-48;
            StartReach26(target,drawers24[i],new V(0,-.019f,-.153f),.669f);
        }else if(target=="TorA22"||target=="TorB22")StartReach26(target,target=="TorA22"?falseHandle24:exitHandle24,new V(-.105f,0,-.119f),.605f);
        else StartReach26(target,hit.transform,hit.transform.InverseTransformPoint(hit.point));
    }
    void WorkHands26(float dt){
        if(reaching26){float before=reachTime26;reachTime26+=dt;if(running)CheckHand26(before);}
        click26=Mathf.Max(0,click26-dt);
        if(switchTime26>0){
            switchTime26=Mathf.Max(0,switchTime26-dt);
            float t=.54f-switchTime26;
            float a=Ease24(t,.22f,.415f);
            float k=(toggle.name=="Drehknauf"?42:34)*(switchAimOff46?-1:1);
            if(dimmed!=switchAimOff46&&t>=.371f){
                SetSwitch(switchAimOff46);
                if(!dimmed&&powerTime<0)powerTime=0;
                Foley26(dimmed?"LichtAus":"LichtEin",toggle.position,.83f);
                StartPowerLight27();
                RequestStand();
                if(running)Debug.Log("FB46 switch detent "+(dimmed?"off":"on"));
            }
            toggle.localRotation=Q.Euler(0,0,Mathf.Lerp(k,-k,a)-Mathf.Sign(k)*2*Mathf.Sin(Mathf.PI*Ease24(t,.405f,.54f)));
        }
    }
    void PoseGloves26(){
        if(!reach26)return;
        float push=Mathf.Sin(Mathf.PI*Mathf.Clamp01(click26/.197f));
        thumb26.localRotation=Q.Euler(1.7f*push,-2.5f*push,-1.7f*push);
        thumb26.localPosition=new V(.0007f,-.00165f,.0026f)*push;
        if(InBook26){BookHand26();return;}
        bool show=reaching26&&wake>=5&&blackout<=0&&!search19&&(page==""||TouchPage26||page=="Wache22"&&contact26=="TorA22"||page=="Auszug22"&&drawerBusy24||page=="Liste22"&&BookTurning24);
        if(show!=reach26.gameObject.activeSelf)reach26.gameObject.SetActive(show);
        if(!show)return;
        var point=heldPart26?heldPart26.TransformPoint(partPoint26):partPoint26;
        bool spin=contact26=="Toggle"||contact26.StartsWith("Dial")||contact26.StartsWith("Hahn")||contact26=="Mangelrad"||contact26.StartsWith("Trage")||contact26=="Catch";
        bool pull=contact26.StartsWith("Lade")||contact26.StartsWith("Fach")||contact26=="Auszug22"||contact26=="File";
        bool pointFinger=contact26=="Prueflampe"||contact26.StartsWith("Lift")||contact26.StartsWith("Druck")||contact26.StartsWith("Posten");
        float u=reachTime26/reachLength26;
        float close=Ease24(u,.16f,.387f)*(1-Ease24(u,.575f,.85f));
        float approach=Ease24(u,0,pull?.226f:.312f)*(1-Ease24(u,pull?.735f:.593f,1));
        float turn=spin?Ease24(u,.218f,.602f)*-54:contact26=="Türblatt"?-18*close:contact26.StartsWith("Tor")?27*close:0;
        ReachPose26(point,approach,close,turn,pull?-22:pointFinger?-9:6,pointFinger);
    }
    void ReachPose26(V point,float u,float bend,float twist,float roll,bool pointFinger=false){
        var focus=cam.transform.InverseTransformPoint(point);
        // Keep the glove on the same sight line when reading or pointing to a distant fitting.
        float depth=Mathf.Min(.625f,Mathf.Max(.226f,focus.z-.012f));
        if(!InBook26&&focus.z>.08f){
            // Include the back of the glove and knuckles in the reach, even if the camera
            // can see over the lip of a shelf. Never move the hand through an earlier solid.
            var ray=point-cam.transform.position;
            int hits=Physics.SphereCastNonAlloc(cam.transform.position,.051f,ray.normalized,wallRays37,Mathf.Min(.774f,ray.magnitude),~0,QueryTriggerInteraction.Ignore);
            for(int i=0;i<hits;i++){
                var h=wallRays37[i];
                if(h.collider==motor||h.transform.IsChildOf(transform))continue;
                var limit=h.distance*focus.z/Mathf.Max(.01f,ray.magnitude);
                depth=Mathf.Min(depth,Mathf.Max(.091f,limit+.014f));
            }
        }
        focus*=depth/Mathf.Max(.19f,focus.z);
        focus.x=Mathf.Clamp(focus.x,-depth*.47f,depth*.53f);
        focus.y=Mathf.Clamp(focus.y,-depth*.334f,depth*.29f);
        float sz=Mathf.Clamp(depth/.432f,.666f,1);
        var hand=Q.Euler(-27+9*bend,13+6*bend,roll+twist);
        V press=focus-hand*new V(.016f,-.009f-.036f*bend,.172f-.024f*bend)*sz;
        V rest=new V(-.258f,-.416f,.263f);
        var pose=Q.Slerp(Q.Euler(-3,25,-25),hand,u);
        var at=V.Lerp(rest,press,u)+new V(-.053f,.029f,0)*Mathf.Sin(Mathf.PI*u);
        reach26.SetLocalPositionAndRotation(at,pose);
        reach26.localScale=V.one*sz;
        for(int i=0;i<4;i++){
            float fold=pointFinger&&i==0?-9:Mathf.Lerp(9+i*4.15f,39+i*5.1f,bend);
            fingers26[i].localRotation=Q.Euler(fold,(i-1.42f)*bend*2.7f,0);
        }
        fingers26[4].localRotation=Q.Euler(-16+15*bend,7-33*bend,8*bend);
    }
}
