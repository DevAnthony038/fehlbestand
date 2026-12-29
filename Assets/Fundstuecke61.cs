using System;
using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;

public partial class Survey {
    // Collected parts remain provenance flags. Their exclusive location is derived from the assembly stage.
    [Serializable] sealed class Parts61 {
        public bool lit,sleeve,key,watch,lid,slideA,slideB,axle;
        public bool pin,left,right,box,gear,aligned,joined,secured,inserted,turned;
        public bool boxShut,tag,ticketIn,serviceFit,loaded;
        public int circuits;
        public bool labelMoved95,loose95,open95;
        public bool archiveCam,archiveBolt,archiveLid;
        public bool indexOpen,map,peg;
        public bool match,tray,fare,report,stamped;
        public int otherKeys101;
        public bool night97,deskL,deskR,deskC,ruler,slip80,unfolded,inTrack,track;
        public bool wardCatch,wardBolt,wardKey,wardOpen,crank,crankFitted;
        public bool Valid(bool uv,int phase) =>
            (!archiveBolt||archiveCam)&&(!archiveLid||archiveBolt)&&(!map&&!peg||indexOpen)&&(!stamped||fare&&report)&&(!tray||match)&&(!match||tag)&&
            (!deskC||deskL&&deskR)&&(!ruler&&!slip80||deskC)&&(!unfolded||ruler)&&(!inTrack||unfolded&&slip80)&&(!track||inTrack)&&
            (!open95||loose95)&&(!loose95||labelMoved95)&&(!ticketIn||tag)&&(!serviceFit||tag)&&circuits>=0&&circuits<=15&&(!loaded||serviceFit&&(circuits==TestLoad78||circuits==13))&&
            (!boxShut||box)&&(!wardBolt||wardCatch)&&(!wardKey||wardBolt)&&(!wardOpen||wardBolt)&&(!crank||wardOpen)&&(!crankFitted||crank)&&
            (!key||sleeve)&&(!lid||watch&&key)&&(!slideA||lid)&&(!slideB||slideA)&&(!axle||slideB)
            &&(!left&&!right||pin)&&(!box||left&&right)&&(!gear&&!uv||box)
            &&(!aligned||gear&&axle)&&(!joined||aligned)&&(!secured||joined)
            &&(!inserted||secured)&&(!turned||inserted)&&(phase==0||turned);
    }
    sealed partial class Stand19 { public Parts61 mechanisms; }
    Parts61 parts61=new();
    enum View61 { None,Lamp,Watch,Chest,Pair,Drive,Socket,Key,Axle,Gear,Bag,Locker,Crank,Mangle,Tag,Issue,Service,Panel,Dispatch,Rule,Slip,Track,Store,Fare,Report,Transport,Index,Map,Peg,Archive,Compare,Chart,Seal,Order,Release,Ward,NightBoard,NightKey,Dietz,Rehm }
    enum Grab61 { None,Spin,Switch,Sleeve,Key,Lock,A,B,Axle,Pin,Left,Right,Lid,Gear,UV,Align,Join,Secure,Insert,Turn,WardCatch,WardBolt,WardKey,WardTurn,CrankFit,Roll,Label95,Catch95,Tray95,TakeLever,FitLever,Knife,TakeNight,NightTurn,Middle,TakeRule,TakeSlip,Dock,Match,Draw,Fare,Report,Scan,Flip,Trip,Index,Map,Peg,Guard,Strap,CaseLid,Dossier,Overlay,SetKey,Authorize,Withdraw,Flap,SetPin,Unbolt,Seal }
    View61 view61;
    Grab61 grab61,hover61;
    Transform handle96,counter77,rack77,follower84,plunger84;
    Transform table61,pivot61,backdrop61,lamp61,chest61,watch61,socket61,pair61,key61,pinion61,shaft61,nut61;
    Transform cover61,button61,sleeve61,case61,lock61,a61,b61,boxLid61,pin61,left61,right61;
    V oldEye61,origin61,home61,scale61,localA61,localB61,uvScale61;
    Transform parent61,display61;
    Q oldView61,pose61,angle61;
    float oldFov61,zoom61,travel61,caseOpen61,light61,boxOpen61,keyTime61,turnAngle61;
    Vector2 mouseStart61,lastCursor61;
    string notice61="";
    float noticeTime61,depth61,return61;
    bool keyIn61;
    static readonly V Studio61=new V(0,-80,0),Centre61=new V(.205f,0,.063f),GearSeat61=new V(-.346f,-.113f,0);
    static readonly V ShaftStart61=new V(-.437f,0,-.268f),Bolt61=new V(.279f,.016f,.203f);
    static readonly Q FaceUp61=Q.Euler(90,0,0);
    bool AtBench61=>page=="Werk61";
    bool HasDrive61=>parts61.secured&&!parts61.inserted;
    bool LooseGear61=>parts61.gear&&!parts61.secured;
    bool LooseAxle61=>parts61.axle&&!parts61.secured;
    bool InBag61=>parts61.watch||parts61.key||parts61.gear||parts61.axle||CarryWheel76||parts61.tag||HasLever78;
    bool PairReady61=>LooseGear61&&LooseAxle61;
    public Mesh[] koffer80,antrieb84,lampe87;
    MeshFilter bulb87;
    public Material werk80;
    void Install61(){
        foreach(var name in new[]{"Gelenkleuchte","Taschenuhr24"}){
            var obj=GameObject.Find("Wachstube24/Annahme24/"+name);
            if(!obj)throw new InvalidOperationException(name+" missing from desk");
            obj.SetActive(false);
        }
        ArrangeStores92();
        foreach(var r in lockerDoor26.GetComponentsInChildren<Renderer>())if(r.name.Contains("Prüflampe"))r.gameObject.SetActive(false);
        table61=Werk61.Part(null,"Gepäck",Studio61);
        pivot61=Werk61.Part(table61,"Ansicht");
        backdrop61=Werk61.Backdrop();
        lamp61=Werk61.Part(null,"Gelenkleuchte · 01");
        Transform LampPart(int i,string id,V at)=>Werk61.Cast(lamp61,id,at,lampe87[i],werk80);
        LampPart(0,"Gestell",V.zero);
        LampPart(1,"Schirm",new V(-.260778f,.591968f,.004204f));
        button61=LampPart(2,"Druckschalter",new V(.092f,-.439f,-.157f));
        cover61=LampPart(3,"Schaftklappe",new V(-.072f,-.049f,-.081f));
        sleeve61=LampPart(4,"Hülse",new V(0,-.222f,0));
        bulb87=LampPart(5,"Birne",new V(-.34f,.351f,-.009f)).GetComponent<MeshFilter>();
        lamp61.SetPositionAndRotation(new V(-5.747f,1.067f,5.854f),Q.Euler(0,-90,0));
        lamp61.localScale=V.one*.43f;
        Werk61.Pick(lamp61,"Lampe61",new V(-.09f,.016f,0),new V(.796f,1.159f,.568f));
        watch61=Watch61.Create(null);
        watch61.SetPositionAndRotation(new V(-5.422f,.867f,5.678f),Q.Euler(0,-72,0)*FaceUp61);
        watch61.localScale=V.one*.117f;
        Werk61.Pick(watch61,"Uhr61",new V(0,.05f,0),new V(1.48f,1.73f,.56f));
        case61=watch61.Find("Lid");lock61=case61.Find("Lock");a61=watch61.Find("SlideA");b61=watch61.Find("SlideB");
        localA61=a61.localPosition;localB61=b61.localPosition;
        key61=Watch61.Key(lamp61);
        chest61=Werk61.Box(koffer80,werk80);
        chest61.SetPositionAndRotation(new V(6.331f,1.0065f,5.162f),Q.Euler(0,90,0));
        chest61.localScale=V.one*.532f;
        Werk61.Pick(chest61,"Kasten61",new V(0,.013f,0),new V(1.28f,.61f,.721f));
        boxLid61=chest61.Find("Deckel");pin61=chest61.Find("Sperrstift");left61=chest61.Find("Riegel links");right61=chest61.Find("Riegel rechts");
        handle96=boxLid61.Find("Bügel");
        uvScale61=uvLamp.localScale;
        foreach(var label in lockerDoor26.GetComponentsInChildren<TextMesh>(true))
            if(label.text.Trim()=="Prüflampe")label.text="Reserve";
        pair61=Werk61.Part(null,"Antrieb");
        pinion61=Watch61.Gear(chest61);shaft61=Watch61.Axle(pair61);nut61=Werk61.Fastener(pair61);
        socket61=Werk61.Part(null,"Regleraufnahme · 04");
        Transform Cast(int i,string name,V p=default)=>Werk61.Cast(socket61,name,p,antrieb84[i],werk80);
        Cast(0,"Sitz");Cast(1,"Brücke");follower84=Cast(2,"Mitnehmer");
        rack77=Cast(3,"Klinke");counter77=Cast(4,"Vorgelege",new V(0,.463f,-.084f));
        plunger84=Cast(5,"Druckstück",V.forward*.085f);
        socket61.SetParent(locker,false);
        socket61.SetLocalPositionAndRotation(new V(1.02325f,.676f,12),Q.Euler(0,90,0));
        socket61.localScale=V.one*.388f;
        Werk61.Pick(socket61,"Antrieb61",V.zero,new V(1.21f,1.18f,.23f));
        for(int i=0;i<3;i++){
            // Read left-to-right while facing east along +X.
            var roman=Werk61.Part(locker,"Kennzeichnung",new V(1.075f,1.751f,11.43f+.57f*i),Q.Euler(0,90,0));
            Werk61.Roman(roman,i+1);
        }
        Werk61.Riemen100(gurt106,werk80);Install76();Install78();Install80();Install81();Install83();Install85();Install86();
        table61.gameObject.SetActive(false);backdrop61.gameObject.SetActive(false);
    }
    void Reset61(Parts61 data=null){
        returnView92=View61.None;
        if(display61)ReturnModel61();
        parts61=data??new Parts61();
        grab61=hover61=Grab61.None;view61=View61.None;
        keyIn61=false;keyTime61=turnAngle61=return61=0;
        depth61=parts61.inserted?1:0;
        light61=parts61.lit?1:0;caseOpen61=parts61.lid?1:0;boxOpen61=LidOpen77?1:0;
        Reset76();Reset78();Reset80();Reset81();Reset83();Reset85();Reset86();Fit61();Animate61(1);
    }
    static void Seat61(Transform t,Transform parent,V at,Q rotation,float size=1){
        t.SetParent(parent,false);t.SetLocalPositionAndRotation(at,rotation);t.localScale=V.one*size;
    }
    void Fit61(){
        Fit76();Fit78();Fit80();Fit81();Fit83();Fit85();Fit86();
        var s=parts61;
        if(display61!=bedKey19&&bedToken19)bedKey19.gameObject.SetActive(false);
        watch61.gameObject.SetActive(!s.watch||display61==watch61);
        watch61.Find("Axle").gameObject.SetActive(!s.axle);
        if(display61!=key61){
            bool inserted=view61==View61.Watch&&(keyIn61||keyTime61>0);
            key61.gameObject.SetActive(!s.key||inserted);
            if(!inserted)Seat61(key61,lamp61,new V(0,-.067f,-.055f),Q.Euler(-90,0,0),.471f);
        }
        if(!acquired){
            // The original UV lamp is the object in the tray. Its hit box never bypasses the lid.
            uvLamp.GetComponent<BoxCollider>().enabled=false;
            uvLamp.SetParent(chest61,false);
            uvLamp.SetLocalPositionAndRotation(new V(.23f,-.072f,0),Q.Euler(0,90,0));
            uvLamp.localScale=uvScale61/.532f;
            uvLamp.gameObject.SetActive(s.box||view61==View61.Chest);
        }
        if(display61!=pair61){
            if(s.inserted||view61==View61.Socket&&HasDrive61&&offered92==View61.Drive){
                Seat61(pair61,socket61,s.inserted?new V(0,0,-.084f):new V(-.948f,0,-.373f),Q.Euler(0,0,s.turned?-135:0));
                pair61.gameObject.SetActive(true);
            }else{
                pair61.SetParent(null,false);pair61.gameObject.SetActive(false);
            }
        }
        if(display61!=pinion61){
            if(!s.gear)Seat61(pinion61,chest61,GearSeat61,FaceUp61,.531f);
            else Seat61(pinion61,pair61,s.secured?V.zero:Centre61,Q.Euler(0,0,s.aligned?0:90));
            pinion61.gameObject.SetActive(s.box||view61==View61.Chest);
        }
        if(display61!=shaft61)Seat61(shaft61,pair61,s.secured?V.zero:s.joined?Centre61:ShaftStart61,Q.identity);
        nut61.gameObject.SetActive(s.joined);
        nut61.localPosition=(s.secured?V.zero:Centre61)+V.back*.136f;
        nut61.localRotation=Q.Euler(0,0,s.secured?-90:0);
        foreach(var obj in new[]{watch61,key61,shaft61,pinion61})Watch61.InWorld(obj,!obj.IsChildOf(table61));
    }
    float Amount61(Grab61 g,bool end)=>grab61==g?travel61:end?1:0;
    void Animate61(float dt){
        var s=parts61;
        Motion76(dt);Move78(dt);Move80(dt);Move81(dt);Move83(dt);Move85(dt);Move86(dt);
        float oldLight=light61;
        light61=Mathf.MoveTowards(light61,s.lit?1:0,dt*1.65f);
        if(dt<.2f&&(oldLight<.08f)!=(light61<.08f))Foley26("Relais",AtBench61?eye:lamp61.position,.44f);
        caseOpen61=Mathf.MoveTowards(caseOpen61,s.lid?1:0,dt*1.1f);
        boxOpen61=grab61==Grab61.Lid?(LidOpen77?1-travel61:travel61):Mathf.MoveTowards(boxOpen61,LidOpen77?1:0,dt*2.4f);
        var l=bulb87.transform.position;
        var glass=lampe87[s.lit?6:5];
        if(bulb87.sharedMesh!=glass)bulb87.sharedMesh=glass;
        Shader.SetGlobalVector("_Desk61",new Vector4(l.x,l.y,l.z,s.lit?1:0));
        cover61.localRotation=Q.Euler(0,117*Ease24(light61,.045f,1),0);
        button61.localPosition=new V(.092f,s.lit?-.454f:-.439f,-.157f);
        sleeve61.localPosition=new V(0,-.222f-.109f*Amount61(Grab61.Sleeve,s.sleeve),0);
        case61.localRotation=Q.Euler(0,-138*Ease24(caseOpen61,.16f,1),0);
        var turnKey=Q.Euler(0,0,80*Amount61(Grab61.Lock,s.lid));
        lock61.localRotation=turnKey;
        if(view61==View61.Watch&&(keyIn61||keyTime61>0)){
            keyTime61=Mathf.MoveTowards(keyTime61,keyIn61?1:0,dt*(keyIn61?2.54f:6.7f));
            var pos=Bolt61+V.forward*(.195f+.523f*(1-Ease24(keyTime61,0,1)));
            Seat61(key61,watch61,pos,turnKey*Q.Euler(0,180,0));
            key61.gameObject.SetActive(keyTime61>0);
            Watch61.InWorld(key61,false);
        }
        a61.localPosition=localA61+V.right*(.135f*Amount61(Grab61.A,s.slideA));
        b61.localPosition=localB61+V.up*(.172f*Amount61(Grab61.B,s.slideB));
        pin61.localPosition=new V(0,-.026f-.116f*Amount61(Grab61.Pin,s.pin),-.392f);
        left61.localPosition=new V(-.228f-.136f*Amount61(Grab61.Left,s.left),-.005f,-.38f);
        right61.localPosition=new V(.228f+.136f*Amount61(Grab61.Right,s.right),-.005f,-.38f);
        boxLid61.localRotation=Q.Euler(108*boxOpen61,0,0);
        float lift96=grab61==Grab61.Lid?Mathf.Sin(Mathf.PI*travel61):0;
        handle96.localRotation=Q.Euler(70*lift96,0,0);
        if(view61==View61.Pair){
            pinion61.localRotation=Q.Euler(0,0,90*(1-Amount61(Grab61.Align,s.aligned)));
            var target=Centre61;
            float f=Amount61(Grab61.Join,s.joined);
            shaft61.localPosition=V.Lerp(ShaftStart61,target+V.back*.419f,Mathf.Clamp01(f/.76f))
                +V.forward*(.419f*Ease24(f,.76f,1));
            nut61.localRotation=Q.Euler(0,0,-90*Amount61(Grab61.Secure,s.secured));
        }
        float angle=135*Amount61(Grab61.Turn,s.turned);
        counter77.localRotation=Q.Euler(0,0,angle*2.8f);
        rack77.localPosition=V.left*(.4552168f*angle/135f);
        follower84.localRotation=Q.Euler(0,0,-angle);
        if(view61==View61.Socket&&pair61.gameObject.activeSelf){
            return61=Mathf.MoveTowards(return61,0,dt*3.9f);
            float lateral=grab61==Grab61.Insert?travel61:s.inserted?1:return61;
            float before=depth61;
            depth61=Mathf.MoveTowards(depth61,s.inserted?1:0,dt*3.6f);
            pair61.localPosition=new V(-.948f*(1-lateral),0,-.373f+.289f*Ease24(depth61,0,1));
            if(before<1&&depth61==1)Sfx61("Zahn");
            if(s.inserted&&before<1&&!Fixed92){
                var c=pivot61.localPosition;
                c.x=.084f+.255f*(1-Ease24(depth61,0,1));
                pivot61.localPosition=c;
            }
            pair61.localRotation=follower84.localRotation;
        }
        // The spring only compresses after a concentric shaft reaches the back of the socket.
        float press=s.inserted?Mathf.Max(0,pair61.localPosition.z+.241f):0;
        plunger84.localPosition=V.forward*(.085f+Mathf.Min(.157f,press));
    }
}
