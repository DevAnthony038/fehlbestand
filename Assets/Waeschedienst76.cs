using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using P=UnityEngine.Vector2;

public partial class Survey {
    Transform safe76,catch76,bolt76,plug76,key76,hub76;
    BoxCollider wheelPick76;
    float keyIn76,seat76;
    static readonly V crankRest76=new V(-1.084f,0,-.26f);
    static readonly Q crankAxis76=Q.Euler(0,90,0);
    bool CarryWheel76=>parts61.crank&&!parts61.crankFitted;
    void Install76(){
        Werk61.Haken76();
        safe76=Werk61.Spind76();
        safe76.SetPositionAndRotation(new V(-6.288f,.928f,19.017f),Q.Euler(0,-90,0));
        safe76.localScale=V.one*.26f;
        safe76.SetParent(lockerSeven19,true);
        catch76=safe76.Find("Sperrklinke");bolt76=safe76.Find("Schubriegel");
        plug76=safe76.Find("Zylinder");key76=plug76.Find("Bart");
        hub76=Werk61.Flansch76();
        hub76.SetPositionAndRotation(crank24.position,Q.identity);
        hub76.localScale=V.one*.411f;
        wheelPick76=Werk61.Pick(crank24,"Kurbel76",new V(.07f,0,0),new V(.198f,.458f,.46f));
    }
    void Reset76(){
        var s=parts61;
        // A carried-over save may have already opened the old locker or rolled the cloth.
        if(hem24==2||found24)s.crankFitted=s.crank=true;
        if(letterOpen19||s.crank)s.wardOpen=s.wardBolt=s.wardCatch=true;
        keyIn76=s.wardKey?1:0;seat76=s.crankFitted?1:0;
    }
    void Fit76(){
        var s=parts61;
        if(display61==crank24)return;
        wheelPick76.enabled=!s.crank&&letterOpen19&&letterAngle19>.9f;
        if(s.crankFitted||view61==View61.Mangle&&s.crank&&offered92==View61.Crank){
            Seat61(crank24,hub76,s.crankFitted?V.zero:crankRest76,crankAxis76*Q.Euler(hem24==2?180:0,0,0),.846f/.411f);
            crank24.gameObject.SetActive(true);
        }else{
            crank24.SetParent(null,false);
            crank24.SetPositionAndRotation(new V(-6.696f,.928f,19),Q.identity);
            crank24.localScale=V.one*.846f;
            crank24.gameObject.SetActive(!s.crank);
        }
    }
    void Motion76(float dt){
        var s=parts61;
        float slide=Amount61(Grab61.WardBolt,s.wardBolt);
        catch76.localPosition=new V(-.302f,.12f+.193f*Amount61(Grab61.WardCatch,s.wardCatch),-.123f);
        bolt76.localPosition=new V(.143f-.35f*slide,-.074f,-.123f);
        plug76.localRotation=Q.Euler(0,0,-88*Amount61(Grab61.WardTurn,s.wardOpen));
        keyIn76=Mathf.MoveTowards(keyIn76,s.wardKey&&!s.wardOpen?1:0,dt*3.72f);
        key76.gameObject.SetActive(keyIn76>.001f);
        key76.localPosition=V.back*.33f*(1-Ease24(keyIn76,0,1));
        if(view61==View61.Mangle&&(s.crankFitted||offered92==View61.Crank)){
            var before=seat76;
            seat76=Mathf.MoveTowards(seat76,s.crankFitted?1:0,dt*3.38f);
            if(before<1&&seat76==1)Sfx61("Zahn");
            float seat=Ease24(seat76,0,1);
            crank24.localPosition=new V(crankRest76.x*(1-Amount61(Grab61.CrankFit,s.crankFitted)),0,crankRest76.z*(1-seat));
            crank24.localRotation=crankAxis76*Q.Euler(180*Amount61(Grab61.Roll,hem24==2),0,0);
            if(Fixed92)return;
            var pos=pivot61.localPosition;
            pos.x=.084f+.544f*(1-seat);
            pivot61.localPosition=pos;
        }
    }
    void ResetLock76(){
        var s=parts61;
        if(view61==View61.Locker&&!s.wardOpen){
            s.wardKey=s.wardCatch=s.wardBolt=false;keyIn76=0;
        }
        if(view61==View61.Mangle&&hem24!=2){s.crankFitted=false;seat76=0;}
    }
    Grab61 Pick76(P p){
        var s=parts61;
        if(view61==View61.Locker&&!s.wardOpen&&V.Dot(safe76.forward,cam.transform.forward)>.25f){
            if(!s.wardCatch&&P.Distance(p,Local61(catch76,V.back*.078f))<49)return Grab61.WardCatch;
            if(!s.wardBolt&&P.Distance(p,Local61(bolt76,new V(-.108f,0,-.089f)))<71)return Grab61.WardBolt;
            if(s.wardBolt&&P.Distance(p,Local61(plug76,V.back*.083f))<72)return s.wardKey?Grab61.WardTurn:Grab61.WardKey;
        }
        if(view61==View61.Mangle&&s.crank&&V.Dot(hub76.forward,cam.transform.forward)>.4f){
            var d=P.Distance(p,Project61(crank24.position));
            var radius=Radius61(hub76,.49f);
            if(!s.crankFitted&&offered92==View61.Crank&&d<radius*1.2f)return Grab61.CrankFit;
            if(s.crankFitted&&seat76==1&&hem24!=2&&d>=radius*.39f&&d<radius*1.43f)return Grab61.Roll;
        }
        return Grab61.None;
    }
    void OpenLocker76(){
        var s=parts61;
        s.wardOpen=true;s.wardKey=false;
        var p=lockerSeven19.parent.InverseTransformPoint(transform.position);
        if(p.z<1.17f&&p.x>-.634f&&p.x<.56f){Note61("Zu nah an der Tür.");return;}
        letterOpen19=true;
    }
}