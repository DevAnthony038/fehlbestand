using UnityEngine;
using P=UnityEngine.Vector2;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;

public partial class Survey {
    View61 parcel92,offered92,returnView92;
    P press92,cursor92;
    bool carried92;
    Transform held101;
    // Preserve the two world poses across the hand-off to the assembly cradle.
    readonly Pose[] initial102=new Pose[2];
    readonly V[] sizes102=new V[2];
    float assembly102;
    void BeginPair102(){
        for(int i=0;i<2;i++){
            bool axle=i==1;
            var t=(parcel92==View61.Axle)==axle?held101:display61;
            initial102[i]=new Pose(t.position,t.rotation);sizes102[i]=t.lossyScale;
        }
        CancelParcel92();Inspect61(View61.Pair);assembly102=.31f;PosePair102(0);Sfx61("Griff");
    }
    void PosePair102(float dt){
        assembly102=Mathf.Max(0,assembly102-dt);
        float f=Ease24(.31f-assembly102,0,.31f);
        for(int i=0;i<2;i++){
            var t=i==1?shaft61:pinion61;
            var pose=initial102[i];
            var a=pair61.InverseTransformPoint(pose.position);
            var b=i==0?Centre61:parts61.joined?Centre61:ShaftStart61;
            t.localPosition=V.Lerp(a,b,f);
            var turn=i==0&&!parts61.aligned?Q.Euler(0,0,90):Q.identity;
            t.localRotation=Q.Slerp(Q.Inverse(pair61.rotation)*pose.rotation,turn,f);
            t.localScale=V.Lerp(sizes102[i]/pair61.lossyScale.x,V.one,f);
        }
    }
    V centre101;
    float size101;
    void CancelParcel92(){
        if(held101){held101.gameObject.SetActive(false);Destroy(held101.gameObject);held101=null;}
        parcel92=View61.None;carried92=false;
    }
    void Choose92(View61 slot,P at){
        CancelParcel92();
        parcel92=slot;press92=cursor92=at;
        noticeTime61=0;
        // A temporary rendering of the actual carried mesh. Its source stays in the
        // saved hierarchy so a cancelled drag cannot move a world object or duplicate it.
        var source=Model101(slot);
        held101=Instantiate(source);
        held101.SetPositionAndRotation(V.zero,Q.identity);held101.localScale=V.one;
        foreach(var c in held101.GetComponentsInChildren<Collider>(true))c.enabled=false;
        held101.gameObject.SetActive(true);
        var bounds=new Bounds();bool first=true;
        foreach(var r in held101.GetComponentsInChildren<Renderer>()){
            if(!r.enabled)continue;
            if(first){bounds=r.bounds;first=false;}else bounds.Encapsulate(r.bounds);
        }
        centre101=bounds.center;
        size101=Mathf.Max(.01f,bounds.size.x,bounds.size.y,bounds.size.z);
        if(slot is View61.Gear or View61.Axle or View61.Key or View61.Watch)Watch61.InWorld(held101,Fixed92);
        Follow101(at);
    }
    // Shared by hovering and release. All points are in the receiving object's
    // local frame, including the approach along the actual socket axis.
    bool Receiver101(P p,out Pose aim,out float scale,out float align){
        Transform frame=null;
        V local=V.zero,centre=V.zero;
        Q q=Q.identity;
        float range=76,factor=1;
        var s=parts61;
        var id=parcel92;
        switch(view61,id){
            case (View61.Compare,View61.Chart):
                frame=board85;centre=local=Paper108(p);local.z=-.010f;range=87;break;
            case (View61.Dispatch,View61.NightKey or View61.Dietz or View61.Rehm) when !s.deskL:
                frame=lock97;local=V.back*start103;q=keyAxis101;break;
            case (View61.Watch,View61.Key) when s.key&&!s.lid&&!keyIn61&&V.Dot(watch61.forward,cam.transform.forward)<-.39f:
                frame=watch61;centre=Bolt61;local=Bolt61+V.forward*.31f;q=Q.Euler(0,180,0);break;
            case (View61.Locker,View61.Ward) when bedToken19&&s.wardBolt&&!s.wardKey:
                frame=plug76;local=V.back*.16f;q=keyAxis101;factor=.86f;break;
            case (View61.Socket,View61.Drive) when HasDrive61:
                frame=socket61;local=V.back*.373f;q=follower84.localRotation;range=101;break;
            case (View61.Mangle,View61.Crank) when CarryWheel76:
                frame=hub76;local=V.forward*crankRest76.z;q=crankAxis76;factor=.846f/.411f;range=106;break;
            case (View61.Panel,View61.Service) when HasLever78:
                frame=knives26[1];local=V.forward*.046f;range=85;break;
            case (View61.Track,View61.Rule) when OwnRule80:
                frame=track80;centre=dock80;local=new V(0,0,-.116f);range=81;break;
            case (View61.Store,View61.Tag) when s.tag&&!s.match:
                frame=display61;centre=local=tagSeat81;q=Q.Euler(0,180,0);break;
            case (View61.Transport,View61.Fare) when HasTicket81:
                frame=reading81;range=98;break;
            case (View61.Release,View61.Seal) when !cover86&&!key86:
                frame=panel86;centre=lock86.localPosition;local=keyAt86+V.back*.065f;q=keyAxis101;factor=1.23f;break;
            case (View61.Release,View61.Peg) when cover86&&!pin86:
                frame=panel86;centre=pinAt86;local=pinAt86+V.back*.074f;q=Q.Euler(-90,0,0);factor=1.23f;break;
            case (View61.Axle,View61.Gear) or (View61.Gear,View61.Axle) when PairReady61:
                frame=display61;local=V.back*.28f;range=162;break;
        }
        aim=default;scale=1;align=0;
        if(!frame||p.x<146)return false;
        float d=P.Distance(p,Local61(frame,centre));
        align=1-Ease24(d,range*.37f,range*1.5f);
        aim=new Pose(frame.TransformPoint(local),frame.rotation*q);
        scale=frame.lossyScale.x*factor;
        return d<=range;
    }
    bool Follow101(P p){
        cursor92=p;
        bool fit=Receiver101(p,out var aim,out var size,out float k);
        V screen=(p-new P(640,360))*UIScale61+new P(Screen.width*.5f,Screen.height*.5f);
        float z=Mathf.Max(cam.nearClipPlane*2.5f,Fixed92?.32f:.72f);
        screen.z=z;
        var turn=parcel92 switch {
            View61.Crank=>Q.Euler(-9,74,-5),View61.Service=>Q.Euler(18,161,-10),
            View61.Axle=>Q.Euler(-12,72,-14),View61.Key=>Q.Euler(0,0,38)*Q.Euler(0,82,0),
            _=>Q.Euler(-12,16,-14)
        };
        var rotation=cam.transform.rotation*turn;
        float unit=2*z*Mathf.Tan(cam.fieldOfView*.5f*Mathf.Deg2Rad)*UIScale61/Screen.height;
        float moveScale=157*unit/size101;
        var point=cam.ScreenToWorldPoint(screen)-rotation*(centre101*moveScale);
        if(k>0){
            // Interpolate in projection so the item stays under the pointer as depth changes.
            var contact=cam.WorldToScreenPoint(aim.position);
            var target=V.Lerp(screen,contact,k);
            float projected=Mathf.Lerp(moveScale/z,size/Mathf.Max(.01f,contact.z),k);
            held101.localScale=V.one*(projected*target.z);
            held101.SetPositionAndRotation(cam.ScreenToWorldPoint(target)-rotation*(centre101*moveScale*(1-k)),Q.Slerp(rotation,aim.rotation,k));
        }else{
            held101.localScale=V.one*moveScale;
            held101.SetPositionAndRotation(point,rotation);
        }
        return fit;
    }
    void Carry92(P p,bool up){
        if(P.Distance(p,press92)>8)carried92=true;
        bool fits=Follow101(p);
        if(!up)return;
        var item=parcel92;
        bool drag=carried92;
        if(drag&&fits&&(item is View61.Gear or View61.Axle)){BeginPair102();return;}
        CancelParcel92();
        if(!drag){
            if(view61==item)return;
            if(Fixed92)returnView92=view61;
            Inspect61(item);return;
        }
        if(p.x<146)return;
        if(!fits){Sfx61("Anschlag",.28f);return;}
        var s=parts61;
        string effect="Griff";
        switch(item){
            case View61.Chart:
                offered92=item;Fit61();
                chart85.localPosition=Paper108(p)+V.back*.003f;
                if(Mathf.Abs(chart85.localPosition.x)>.2f)Compare85();else Sfx61("Blatt");
                return;
            case View61.Dietz:case View61.Rehm:WrongKey101(item==View61.Dietz?0:2);return;
            case View61.NightKey:nightDepth97=0;s.deskL=true;effect="Schluessel";break;
            case View61.Key:keyIn61=true;keyTime61=.7f;effect="Schluessel";break;
            case View61.Ward:s.wardKey=true;keyIn76=.51f;effect="Schluessel";break;
            case View61.Drive:s.inserted=true;depth61=0;break;
            case View61.Crank:s.crankFitted=true;seat76=0;break;
            case View61.Service:s.serviceFit=true;effect="Schieber";break;
            case View61.Rule:bookSlide101=.001f;offered92=item;break;
            case View61.Tag:
                if(selected81!=2){Sfx61("Anschlag");return;}
                s.match=true;effect="Klinke";break;
            case View61.Fare:s.stamped=true;effect="Klinke";break;
            case View61.Seal:key86=true;seatKey94=0;break;
            case View61.Peg:pin86=true;seatPin94=0;break;
        }
        Fit61();Animate61(0);Pose61();Sfx61(effect,.59f);RequestStand();
    }
    void Back92(){
        if(parcel92!=View61.None){CancelParcel92();return;}
        if(returnView92!=View61.None&&!Fixed92){
            var previous=returnView92;
            returnView92=View61.None;Inspect61(previous);
        }else Exit61();
    }
}
