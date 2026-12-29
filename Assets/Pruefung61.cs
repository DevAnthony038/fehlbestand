using System;
using System.Collections;
using System.IO;
using UnityEngine;
using P=UnityEngine.Vector2;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;

public partial class Survey {
    IEnumerator actions61;
    int frame61,steps61;
    bool StartCheck61(string[] args){
        if(Array.IndexOf(args,"-probe61")<0)return false;
        if(!SilentDiagnostics49||string.IsNullOrWhiteSpace(folder))
            throw new InvalidOperationException("Use -silentQA49 and -surveyQA with a dedicated run folder");
        Application.targetFrameRate=-1;Time.captureDeltaTime=1f/60;
        actions61=Array.IndexOf(args,"-schalt100")>=0?Check100():Array.IndexOf(args,"-strom98")>=0?Check98():Array.IndexOf(args,"-nacht97")>=0?Check97():Array.IndexOf(args,"-aufzug88")>=0?CheckLift88():Array.IndexOf(args,"-archiv85")>=0?Check85():Array.IndexOf(args,"-kette82")>=0?Check82():Array.IndexOf(args,"-licht75")>=0?CheckLight75():Array.IndexOf(args,"-walls63")>=0?CheckWalls63():Array.IndexOf(args,"-paper61")>=0?CheckPaper61():Check61();return true;
    }
    IEnumerator Check100(){
        yield return null;Load19();images19=true;
        Expect61(parts61.tag&&!found24&&phase==4,"reachable laundry checkpoint");
        WerkProbe75("werkIssue");yield return null;
        Reload61("lever in inventory");
        Arrive61(new V(4.21f,.015f,19.1f),knives26[1].position);
        WerkProbe75("werkLoad");
        Expect61(GridReady78,"control linked");
    }
    IEnumerator Check98(){
        yield return null;Load19();images19=true;
        V[] feet={new V(19.55f,-2.99f,14.65f),new V(19.93f,-2.99f,8.04f),new V(19.13f,-2.99f,24.12f)};
        foreach(int i in new[]{1,0,2}){
            Arrive61(feet[i],stations98[i].TransformPoint(V.back*.118f));
            Capture61("trenn-"+i);
            Select61("Lift"+i);yield return null;
            for(int j=0;j<251;j++)Control(1/60f,P.zero,P.zero,false,false);
            Expect61(Live98(i)&&lever98[i]==1,"service switch "+i);
            Capture61("leistung-"+i);
            Reload61("isolator "+i);
            Expect61(Live98(i)&&cut98==0,"power retained without replay");
        }
        Expect61(lines98==7&&opening==1&&contacts==3,"gate clear in alternate order");
        for(int n=0;n<=3;n++){
            Restore98(0,n);
            Expect61(contacts==n&&lines98==(1<<n)-1&&cut98==0&&reveal==(n==3?1:0),"legacy contacts "+n);
        }
        Load19();
        Expect61(lines98==7&&opening==1&&contacts==3&&cut98==0,"saved gate resumes with lift");
    }
    IEnumerator Check97(){
        yield return null;Load19();images19=true;
        Expect61(phase==6&&GridReady78&&!assigned,"reachable pre-desk save");
        WerkProbe75("werkDispatch");yield return null;
        Arrive61(new V(15.27f,-2.99f,14.15f),track80.position);
        WerkProbe75("werkTrack");
        for(int i=0;i<245;i++)Control(1/60f,P.zero,P.zero,false,false);
        Expect61(bookOpen19&&!ShelfInMotion19,"shelf clears");
        Reload61("shelf open");Capture61("offen-u1");
        Expect61(bookOpen19&&parts61.track&&!OwnRule80,"clear on load");
        Expect61(ruler80.parent==track80&&V.Distance(ruler80.localPosition,dock80)<.0001f&&Mathf.Abs(shoe80.localPosition.z-.2075f)<.0001f,"r17 contact retained on load");
    }
    bool RunCheck61(){
        if(actions61==null)return false;
        try{
            frame61++;
            if(frame61>4800)throw new Exception("QA timeout");
            if(actions61.MoveNext())return true;
            Debug.Log($"QA COMPLETE 61 {steps61} assertions, {frame61} frames, {Screen.width}x{Screen.height} peak={meter.peak} input={meter.inputPeak}");
        }catch(Exception e){
            Debug.LogException(e);Capture61("failed");
        }
        actions61=null;Quit();return true;
    }
    void Expect61(bool ok,string name){
        if(!ok)throw new InvalidOperationException("QA61 "+name+" @ "+page+" "+view61+" / "+grab61+" target="+target+" pos="+transform.position);
        Debug.Log("QA61 pass "+(++steps61)+" "+name);
    }
    void Capture61(string id){
        DrawHands19(.05f);StartPowerLight27();Physics.SyncTransforms();
        Still19(Path.Combine(folder,id+".png"),Screen.width);
        if(!Application.isBatchMode)ScreenCapture.CaptureScreenshot(Path.Combine(folder,id+"-hud.png"));
        Debug.Log("QA61 shot "+id+" "+view61+" at "+cam.transform.position);
    }
    void Arrive61(V feet,V look){
        motor.enabled=false;transform.position=feet;motor.enabled=true;
        cam.transform.localPosition=V.up*1.59f;cam.fieldOfView=68;
        var rot=Q.LookRotation(look-eye).eulerAngles;
        yaw=rot.y;pitch=Mathf.DeltaAngle(0,rot.x);Look();Physics.SyncTransforms();
        Control(1/60f,P.zero,P.zero,false,false);
    }
    void Select61(string id){
        Expect61(target==id,"line of sight "+id+" actual "+target);
        Control(1/60f,P.zero,P.zero,true,true);
        for(int i=0;i<160&&Stepping26;i++)Control(1/60f,P.zero,P.zero,false,false);
        if(Fixed92)Pause61(.34f);
    }
    void Aim61(Transform part,V at=default){
        Arrive61(transform.position,part.TransformPoint(at));
    }
    void Pointer92(P p,EventType type,bool right=false){
        P screen=(p-new P(640,360))*UIScale61+new P(Screen.width*.5f,Screen.height*.5f);
        P cursor=Window61(new P(Mathf.Round(screen.x),Mathf.Round(screen.y)));
        DispatchPointer92(type,right?1:0,new P(cursor.x,720-cursor.y));
        if(type==EventType.MouseUp&&assembly102>0){
            Expect61(V.Distance(shaft61.position,initial102[1].position)<.001f&&V.Distance(pinion61.position,initial102[0].position)<.001f,"no jump on release");
            Capture61("uebergabe-start");
        }
        if(AtBench61)PointerInput61(p,false,false,false,false,0,1/60f);
    }
    void Bag92(View61 id,P? drop=null){
        int index=Array.IndexOf(bag61,id,0,Slots61());
        Expect61(index>=0,"available in sidebar "+id);
        var c=Slot61(index).center;
        var start=new P(c.x-7,720-c.y+4);
        var end=drop??start;
        Expect61(end.x>0&&end.x<1280&&end.y>0&&end.y<720,"on screen "+id+" "+end);
        Pointer92(start,EventType.MouseDown);
        if(drop.HasValue){
            Expect61(held101&&held101.gameObject.activeInHierarchy&&parcel92==id,"3D item on press "+id);
            for(int j=1;j<=14;j++){
                var p=P.Lerp(start,end,j/14f)+P.up*(25*Mathf.Sin(Mathf.PI*j/14));
                Pointer92(p,EventType.MouseDrag);
                if(j==5){
                    Expect61(P.Distance(Project61(held101.TransformPoint(centre101)),p)<2.25f,"pointer follows "+id);
                    if(images19)Capture61("hand-"+id);
                }
                if(j==14&&images19)Capture61("kontakt-"+id);
            }
        }
        Pointer92(end,EventType.MouseUp);
        Expect61(!held101&&parcel92==View61.None,"release "+id);
    }
    void PreparePair92(){
        OpenBag61();
        Expect61(view61!=View61.Pair&&PairReady61,"no automatic combination");
        Bag92(View61.Gear);
        Expect61(view61==View61.Gear,"wheel chosen");
        Bag92(View61.Axle,Project61(pinion61.position));
        Expect61(view61==View61.Pair&&assembly102>0,"axle brought to wheel");
        var first102=V.Lerp(initial102[1].position,pair61.TransformPoint(ShaftStart61),Ease24(1/60f,0,.31f));
        Expect61(V.Distance(shaft61.position,first102)<.001f,"continuous first assembly frame");
        Pause61(.15f);Capture61("uebergabe-achse");Pause61(.19f);
        Expect61(assembly102==0&&shaft61.localScale==V.one&&pinion61.localScale==V.one,"assembly ready");
    }
    void Click61(P at,Grab61 g){
        Expect61(Pick61(at)==g,"pick "+g+" at "+at+" got "+Pick61(at));
        Pointer92(at,EventType.MouseDown);
        Pointer92(at,EventType.MouseUp);
    }
    void Drag61(P at,P by,Grab61 g,float degrees=0){
        if(g!=Grab61.Spin)Expect61(Pick61(at)==g,"grip "+g+" got "+Pick61(at)+" at "+at);
        Pointer92(at,EventType.MouseDown,g==Grab61.Spin);
        P p=at;
        for(int j=1;j<=20;j++){
            float f=j/20f;
            p=degrees==0?at+by*f:at-by+(P)(Q.Euler(0,0,-degrees*f)*(V)by);
            Pointer92(p,EventType.MouseDrag,g==Grab61.Spin);
            if(j==10&&g!=Grab61.Spin)Capture61("during-"+g);
        }
        Pointer92(p,EventType.MouseUp,g==Grab61.Spin);
    }
    void Ring61(Transform t,float radius,Grab61 g,float degrees){
        var r=new P(0,radius);Drag61(Project61(t.position)+r,r,g,degrees);
    }
    void Pause61(float seconds){
        for(int j=0;j<Mathf.CeilToInt(60*seconds);j++)
            PointerInput61(new P(200,150),false,false,false,false,0,1/60f);
    }
    void Reload61(string goal){
        if(AtBench61)Exit61();
        Expect61(Save19(),"save "+goal);
        string prior=JsonUtility.ToJson(parts61);
        Load19();
        Expect61(prior==JsonUtility.ToJson(parts61)&&parts61.Valid(acquired,phase),"restore "+goal);
    }
    // Silent standalone input rig. Each shortcut moves to the object, never solves it.
    bool native61,driveRig61;
    int nativeEvents61;
    void NativeStart61(string[] args){
        if(Array.IndexOf(args,"-native61")<0||!SilentDiagnostics49||Application.isBatchMode||string.IsNullOrWhiteSpace(folder))return;
        native61=true;Application.runInBackground=true;ResetGame();clock=7;wake=5;
        powerTime=7;powerStage=powerCue28=6;SetSwitch(false);StartPowerLight27();
        driveRig61=Array.IndexOf(args,"-drive61")>=0;
        NativeShortcut61(0);
    }
    void NativeShortcut61(int i){
        if(!driveRig61){NativeObject61(i);return;}
        if(AtBench61)Exit61();
        // Dedicated, muted QA save only. F7/F8 load reproducible cases. No action completes the insertion.
        if(i<2){
            bool made=i==1;
            Reset61(new Parts61{pin=true,left=true,right=true,box=true,gear=true,sleeve=made,key=made,
                watch=made,lid=made,slideA=made,slideB=made,axle=made,aligned=made,joined=made,secured=made});
        }
        if(i==2)Load19();
        if(i==3){
            Arrive61(new V(.26f,.01f,3.29f),new V(0,1.56f,-.46f));return;
        }
        NativeObject61(4);
        Debug.Log("QA61 native socket "+i+" "+JsonUtility.ToJson(parts61));
    }
    void NativeObject61(int i){
        if(AtBench61)Exit61();
        if(i==3){if(InBag61)OpenBag61();return;}
        var part=i==0?lamp61:i==1?watch61:i==2?chest61:socket61;
        if(i==1&&parts61.watch){Inspect61(View61.Watch);return;}
        Arrive61(i<2?new V(-4.46f,.012f,5.65f):i==2?new V(4.88f,.012f,5):new V(-.314f,.01f,12),part.position);
        Control(.02f,P.zero,P.zero,true,true);
        Debug.Log("QA61 native view "+view61+" target="+target);
    }
    void NativeLog61(){
        if(!native61)return;
        if(Input.GetKeyDown(KeyCode.F12)||Time.realtimeSinceStartup>480){
            Debug.Log("QA61 native end "+nativeEvents61+" events "+JsonUtility.ToJson(parts61)+" peak="+meter.peak+" input="+meter.inputPeak);
            Quit();return;
        }
        for(int i=0;i<5;i++)if(Input.GetKeyDown(KeyCode.F7+i))NativeShortcut61(i);
        if(Input.GetKeyDown(KeyCode.F6)||Input.GetMouseButtonUp(0)||Input.GetMouseButtonUp(1)||Input.mouseScrollDelta.y!=0){
            var path=Path.Combine(folder,"native-"+(++nativeEvents61).ToString("00")+".png");
            ScreenCapture.CaptureScreenshot(path);
            Debug.Log("QA61 OS input "+nativeEvents61+" mouse="+Input.mousePosition+" zoom="+zoom61+" view="+view61+" event="+grab61+" aim="+angle61.eulerAngles);
        }
    }
    IEnumerator CheckPaper61(){
        yield return null;
        ResetGame();wake=5;clock=7;powerStage=powerCue28=6;powerTime=7;SetSwitch(false);StartPowerLight27();
        var here=new V(19.34f,-2.991f,23.75f);
        var point=new V(21.12f,-2.057f,23.75f);
        for(int pass=0;pass<3;pass++){
            Arrive61(here,point);
            yield return null;
            if(pass==0)Capture61("paper-desk");
            Select61("Carbon");
            Expect61(InBook26,"physical carbon book");
            for(int i=0;i<360&&BookTurning24;i++){
                Control(1f/60,P.zero,P.zero,false,false);
                if(pass==0&&(i==52||i==99||i==197)){yield return null;Capture61("paper-turn-"+i);}
            }
            yield return null;Capture61("paper-open-"+pass);
            Expect61(!BookTurning24&&InBook26,"settled book");
            if(pass==0){
                var text=transcript61[1];
                Expect61(paperReady61&&text.Contains("Ruf am Fernsprecher")&&text.Contains("Last bei der Verladung")&&
                    text.Contains("Antrieb hier in der Luftwache")&&!text.Contains("Kupplung"),"shift book matches the three separate stations");
                float fov=cam.fieldOfView;
                readPan26=readZoom26=1;Control(1f/60,P.zero,P.zero,false,false);
                Expect61(cam.fieldOfView<fov-8,"optical page zoom");
                Capture61("paper-43");
                readPan26=readZoom26=0;Control(1f/60,P.zero,P.zero,false,false);
                Expect61(Mathf.Abs(cam.fieldOfView-fov)<.01f,"book framing restored");
            }
            Expect61((carbonSlip26&&carbonSlip26.gameObject.activeSelf)==(pass!=2),"slip available only before pickup");
            Control(.01f,P.zero,P.zero,pass!=0,false,pass==0);
            for(int i=0;i<360&&InBook26;i++){
                Control(1f/60,P.zero,P.zero,false,false);
                if(pass==1&&(i==28||i==71||i==118)){yield return null;Capture61("paper-pull-"+i);}
            }
            Expect61(!InBook26&&copy==(pass>0),"close and take "+pass);
            if(pass==1)Reload61("carbon");
        }
        yield return null;Capture61("paper-closed");
    }
    // This route walks up to the props first. Use the same E target, grabs and detents as the player.
    void WerkProbe75(string id){
        switch(id){
        case "werkEnd86":BranchTest86();break;
        case "werkArchive85":ArchiveTest85();break;
        case "werkProof85":EvidenceTest85();break;
        case "werkFile83":{
            void Approach(){Arrive61(transform.position,index83.position+V.back*.03f);Select61("File");}
            Aim61(index83);Capture61("register-raum");
            Approach();Capture61("register-13");
            Drag61(Local61(drawer83,pull83),P.down*29,Grab61.Index);
            Expect61(!parts61.indexOpen,"drawer short drag returns");
            Drag61(Local61(drawer83,pull83),P.down*194,Grab61.Index);
            Pause61(.58f);Capture61("register-inhalt");
            foreach(var obj in new[]{plan83,pin83}){
                V a=drawer83.InverseTransformPoint(cam.transform.position),b=drawer83.InverseTransformPoint(obj.position);
                V edge=V.Lerp(a,b,Mathf.InverseLerp(a.z,b.z,.021f));
                P pix=Project61(obj.position);
                Expect61(edge.y>.207f&&pix.x>145&&pix.x<1190&&pix.y>82&&pix.y<642,"visible above front "+obj.name);
            }
            Click61(Project61(pin83.position),Grab61.Peg);Reload61("maintenance pin");
            Expect61(Mathf.Abs(drawer83.localPosition.z+.336f)<.001f,"open Fach 13 in world after reload");Capture61("register-wieder");
            Approach();Expect61(!pin83.gameObject.activeSelf&&plan83.gameObject.activeSelf,"only plan remains");
            Click61(Project61(plan83.position),Grab61.Map);
            Expect61(parts61.map&&parts61.peg&&filing&&!AtBench61,"rack release after retrieval");
            break;}
        case "werkIssue81":
            void Store(int index){
                Arrive61(transform.position,new V(18.71f+index*.55f,-2.17f,12.53f));
                Select61("Fach"+index);Expect61(view61==View61.Store,"real drawer");
            }
            void Stamp(){Bag92(View61.Tag,Local61(display61,tagSeat81));Pause61(.24f);}
            void Drawer(){Drag61(Local61(display61,trayHandle81),P.down*162,Grab61.Draw);Pause61(.62f);}
            Store(1);Stamp();Expect61(!parts61.match,"other bin rejects tag");Exit61();
            if(images19){
                if(!uvOn)ToggleUV();
                Arrive61(transform.position,new V(19.81f,-2.113f,12.466f));
                for(int j=0;j<31;j++)DrawHands19(.03f);
                Capture61("lager-filter");ToggleUV();
            }
            Store(2);if(images19)Capture61("fach-zu");
            Drawer();Expect61(!parts61.tray,"label interlock");
            Stamp();Drawer();Expect61(parts61.tray,"tray opened");
            if(images19)Capture61("fach-auf");
            Click61(Project61(ticket81.position),Grab61.Fare);Expect61(HasTicket81&&!parts61.report,"ticket only");
            Reload61("ticket taken");Store(2);Stamp();Drawer();
            Expect61(!ticket81.gameObject.activeSelf&&bill81.gameObject.activeSelf,"unique ticket");
            Click61(Project61(bill81.position),Grab61.Report);Expect61(parts61.report&&unlockedH,"report in bag");
            break;
        case "werkSend81":
            void Freight(){
                Aim61(tagsI[1]);Select61("Trage1");
                Expect61(view61==View61.Transport,"real transport board");
            }
            void Scan(){Bag92(View61.Fare,Project61(reading81.position));Pause61(.24f);}
            void Flip(int i){Drag61(Project61(tagsI[i].position),P.right*101,Grab61.Flip);Pause61(.28f);}
            void Trip(){Drag61(Local61(tripH,V.forward*.07f),P.down*131,Grab61.Trip);Pause61(.28f);}
            Freight();Trip();Expect61(!releasedH,"lever needs token");
            if(images19)Capture61("tafel-leer");
            Scan();Flip(0);Flip(1);Flip(2);Trip();
            Expect61(!releasedH&&carriers==7,"wrong transport settings");
            ResetPuzzle61();Expect61(HasTicket81&&carriers==0,"ticket returned");
            Scan();Flip(0);Flip(2);Reload61("half register");Freight();
            Expect61(carriers==5&&parts61.stamped&&!HasTicket81,"aligned marks restored");
            Flip(3);if(images19)Capture61("tafel-gesetzt");
            Trip();Expect61(releasedH&&carriers==13&&!AtBench61,"transport interlock released");
            break;
        case "werkDispatch":
            void Desk(){
                Aim61(tray97);Select61("Posten1");
                Expect61(view61==View61.Dispatch,"real centre drawer");
            }
            void Pull(){Drag61(Local61(tray97,grip80),P.down*163,Grab61.Middle);Pause61(.61f);}
            Desk();if(images19)Capture61("pult-zu");
            Pull();Expect61(!parts61.deskC,"locked at handle");Exit61();
            Aim61(night97);Capture61("nacht-wand");Select61("Nacht97");Capture61("schluesselbrett");
            foreach(int i in new[]{0,2,1}){
                var k=keys97[i];
                Expect61(k.GetComponent<MeshFilter>().sharedMesh==wache103[i+1]&&V.Distance(k.localPosition,Hook103(i))<.001f,"r16 mounted "+i);
                Click61(Project61(k.position),Grab61.TakeNight);Pause61(.1f);
                Expect61(k.localPosition.y>Hook103(i).y+.015f,"hook cleared before lifting "+i);
                Pause61(.095f);if(i==0)Capture61("schluessel-abnehmen");Pause61(.14f);
                Expect61(!k.gameObject.activeSelf&&OwnKey101(i),"key stowed "+i);
            }
            Expect61(parts61.night97&&parts61.otherKeys101==5&&view61==View61.NightBoard,"three independent keys");
            Reload61("night keys");Desk();
            foreach(int i in new[]{0,2}){
                Bag92(keyIds101[i],Project61(lock97.position));Pause61(.21f);
                Expect61(refused101==i&&!parts61.deskL&&keys97[i].parent==lock97,"key stops at barrel "+i);
                Expect61(V.Distance(keys97[i].localPosition,V.back*rest103)<.001f&&Q.Angle(lock97.localRotation,Q.identity)<6,"mismatched bit resisted "+i);
                Capture61("pult-probe-"+i);Pause61(.5f);
                Expect61(!parts61.deskR&&refused101<0&&OwnKey101(i)&&!keys97[i].gameObject.activeSelf,"wrong key returned");
            }
            Reload61("wrong keys safe");Desk();
            int slot=Array.IndexOf(bag61,View61.NightKey,0,Slots61());
            var from=Slot61(slot).center;
            Pointer92(new P(from.x,720-from.y),EventType.MouseDown);
            Pointer92(new P(420,349),EventType.MouseDrag);Back92();
            Expect61(!held101&&!parts61.deskL&&parts61.night97&&view61==View61.Dispatch,"cancel 3D key");
            Bag92(View61.NightKey,Project61(lock97.position));Pause61(.41f);
            Expect61(parts61.deskL&&!parts61.deskR,"key in original lock");Capture61("pult-schloss");
            Ring61(lock97,33,Grab61.NightTurn,95);
            Expect61(parts61.deskR,"key turned");
            var held=keys97[1];
            Expect61(held.parent==lock97&&held.gameObject.activeInHierarchy&&V.Distance(held.TransformPoint(V.down*.060f),lock97.position-lock97.forward*.0012f)<.001f,"desk blade through escutcheon");
            Expect61(V.Distance(lock97.position,new V(14.77f,-2.167f,12.60423f))<.001f&&Q.Angle(lock97.localRotation,Q.AngleAxis(-90,V.forward))<.1f,"r16 barrel rotates on original axis");
            Capture61("pult-gedreht");Pause61(.39f);Capture61("pult-abziehen");Pause61(.26f);
            Expect61(!held.gameObject.activeSelf&&parts61.night97&&withdraw97>=1,"desk key back in bag");
            ResetPuzzle61();Expect61(!parts61.deskL&&parts61.night97,"key recovered");
            Bag92(View61.NightKey,Project61(lock97.position));Pause61(.38f);
            Ring61(lock97,30,Grab61.NightTurn,98);
            Reload61("unlocked desk");Desk();Pull();Expect61(parts61.deskC&&!held.gameObject.activeSelf,"central drawer free, lock empty after reload");
            Expect61(V.Distance(lock97.position,new V(14.77f,-2.167f,12.93323f))<.001f,"r16 lock follows drawer");
            Expect61(Mathf.Abs(ruler80.localPosition.y-.5f*band104[2].bounds.size.x+.0625f)<.0004f,"r17 volume on drawer floor");
            if(images19)Capture61("pult-auf");Click61(Project61(slip80.position),Grab61.TakeSlip);
            Expect61(!assigned&&parts61.slip80,"slip only");
            Reload61("slip in bag");Desk();
            Click61(Project61(ruler80.position),Grab61.TakeRule);
            Expect61(assigned&&OwnRule80,"volume and slip");Reload61("both from desk");
            Inspect61(View61.Slip);if(images19)Capture61("verladeschein");
            break;
        case "werkTrack":
            void Track(){
                Arrive61(transform.position,new V(16.26f,-1.55f,14.666f));Select61("Band2");
                Expect61(view61==View61.Track,"actual rail");
            }
            Track();Capture61("band-luecke");
            Expect61(!parts61.track&&!bookOpen19&&!ruler80.gameObject.activeInHierarchy,"clear shelf gap");
            Bag92(View61.Slip,Local61(track80,dock80));
            Expect61(!parts61.inTrack&&OwnRule80,"loose receipt cannot trip shelf");
            Bag92(View61.Rule,new P(325,423));Expect61(OwnRule80&&!bookOpen19,"book misses slot");
            Bag92(View61.Rule,Local61(track80,dock80));Pause61(.14f);Capture61("band-bereit");
            Expect61(Mathf.Abs(shoe80.localPosition.z-.1915f)<.0001f,"r17 no premature contact");
            Pause61(.22f);
            Expect61(Mathf.Abs(shoe80.localPosition.z-.1915f-Mathf.Max(0,ruler80.localPosition.z-.089f))<.0002f,"r17 moving contact");
            Capture61("band-kontakt");Pause61(.14f);
            Expect61(Mathf.Abs(shoe80.localPosition.z-.2075f)<.0001f&&V.Distance(ruler80.localPosition,dock80)<.0002f,"r17 fully seated");
            Expect61(parts61.track&&parts61.inTrack&&!OwnRule80&&pin19==2&&!AtBench61,"volume presses concealed linkage");
            break;
        case "werkTag":
            Arrive61(transform.position,new V(-11.67f,1.132f,18.863f));
            if(images19){
                Capture61("waesche-frei");
                bool oldMirror=mirrorEquipped19,oldLamp=torch;
                mirrorEquipped19=false;torch=true;Capture61("waesche-licht");
                mirrorEquipped19=oldMirror;torch=oldLamp;
            }
            Select61("Mangeltuch");
            Expect61(parts61.tag&&view61==View61.Tag&&!found24,"tag on cloth");
            if(images19)Capture61("marke");
            Reload61("tag");break;
        case "werkIssue":
            if(running&&SilentDiagnostics49&&images19&&Save19())File.Copy(StandFile,Path.Combine(folder,"07-l.json"),true);
            Aim61(issue78);Capture61("leinen-regal");
            void Shelf(){
                Arrive61(transform.position,new V(-10.018f,.721f,21.07f));Select61("Leinen37");
                Expect61(view61==View61.Issue,"issue rack");
            }
            Shelf();
            if(images19)Capture61("ausgabe-zu");
            Drag61(Project61(pull95.position),P.down*132,Grab61.Tray95);
            Expect61(!found24&&!parts61.open95,"latch holds drawer");
            Drag61(Project61(label95.position)+P.right*18,P.right*256,Grab61.Label95);
            Expect61(parts61.labelMoved95&&parts61.tag,"label moves without consuming brass tag");
            if(images19)Capture61("ausgabe-riegel");
            Drag61(Project61(catch95.position),P.down*91,Grab61.Catch95);
            Expect61(parts61.loose95,"latch released");Reload61("drawer latch");Shelf();
            Drag61(Project61(pull95.position)+P.left*15,P.down*133,Grab61.Tray95);Pause61(.65f);
            Expect61(parts61.open95&&tilt95==1,"drawer extends");
            if(images19)Capture61("ausgabe-frei");
            Expect61(V.Distance(lever78.TransformPoint(Grip78),new V(-10.018f,.876f,21.05589f))<.002f,"r15 supported grip");
            Reload61("open drawer 07/L");Shelf();
            Capture61("ausgabe-wieder");
            Drag61(Local61(lever78,Grip78),P.up*23,Grab61.TakeLever);
            Expect61(!found24,"partial pull cancelled");
            Drag61(Local61(lever78,Grip78)+P.left*14,P.up*104,Grab61.TakeLever);
            Expect61(found24&&HasLever78&&parts61.tag&&!parts61.ticketIn&&view61==View61.Service,"lever and tag retained");
            if(images19)Capture61("diensthebel");
            break;
        case "werkLoad":
            void Panel(){
                Arrive61(transform.position,new V(3.71f,1.016f,17.343f));Select61("Kreis1");
                Expect61(view61==View61.Panel,"actual board");
            }
            void Contact(int i){
                Drag61(Local61(knives26[i],Contact78),P.up*(Energised26(i)?-112:112),Grab61.Knife);
                Pause61(.28f);
            }
            void Seat(){
                Bag92(View61.Service,Project61(socket78.position));
                Expect61(parts61.serviceFit&&!HasLever78,"lever seated");
                Expect61(knives26[1].GetComponent<MeshFilter>().sharedMesh.name=="Schalt74-Griff"&&V.Distance(knives26[1].position,knives26[1].parent.Find("Schalt74-Welle").position)<.002f,"r14 shaft contact");Capture61("last-sitz");
            }
            Aim61(knives26[1]);Capture61("schalt-raum");
            Panel();if(images19)Capture61("last-offen");
            Expect61(!knives26[1].GetComponent<MeshRenderer>().enabled&&!lever78.gameObject.activeSelf,"missing ventilation lever");
            Contact(3);Expect61(parts61.circuits==0,"wrong order drops out");
            Contact(0);Expect61(parts61.circuits==1,"light independently available");
            Contact(2);Expect61(parts61.circuits==5,"pump in sequence");
            Seat();Contact(1);Contact(2);
            Expect61(parts61.circuits==1,"downstream contacts reset on reversal");
            ResetPuzzle61();Expect61(HasLever78&&parts61.circuits==0,"lever recovered");
            Seat();Contact(0);Contact(2);
            Reload61("partial switchboard");Panel();
            Expect61(parts61.circuits==5&&parts61.serviceFit&&!GridReady78,"partial sequence restored");
            Contact(1);Contact(3);Pause61(.48f);
            Expect61(GridReady78&&parts61.circuits==15,"all four in order without reading");
            if(images19)Capture61("last-angezogen");
            Reload61("loaded panel");
            Expect61(GridReady78&&!HasLever78,"loaded panel restored");
            break;
        case "werkChest":
            ToggleUV();Expect61(!uvOn&&!acquired,"no filter before toolbox");
            Aim61(chest61);Select61("Kasten61");
            Drag61(Local61(pin61,new V(0,-.036f,-.065f)),P.down*95,Grab61.Pin);
            Drag61(Local61(right61,new V(-.044f,0,-.041f)),P.right*106,Grab61.Right);
            Drag61(Local61(left61,new V(.044f,0,-.041f)),P.left*106,Grab61.Left);
            Drag61(Local61(boxLid61,handle77),P.up*243,Grab61.Lid);
            Pause61(1.27f);Click61(Project61(uvLamp.position),Grab61.UV);
            Click61(Project61(pinion61.position),Grab61.Gear);
            Expect61(acquired&&LooseGear61&&!PairReady61,"box first without axle");
            break;
        case "werkLamp":
            Aim61(lamp61);Select61("Lampe61");
            Click61(Local61(button61,V.up*.026f),Grab61.Switch);Pause61(.83f);
            Drag61(Local61(sleeve61,V.back*.106f),P.down*86,Grab61.Sleeve);
            Click61(Project61(key61.position),Grab61.Key);
            Expect61(parts61.key,"stem key");break;
        case "werkWatch":
            Aim61(watch61);Select61("Uhr61");
            Drag61(new P(353,331),P.right*(166/.46f),Grab61.Spin);
            Bag92(View61.Key,Local61(watch61,Bolt61));Pause61(.54f);
            Ring61(lock61,44,Grab61.Lock,78);Pause61(1);
            Drag61(Project61(a61.position),P.left*91,Grab61.A);
            Drag61(Project61(b61.position),P.up*118,Grab61.B);
            Click61(Local61(watch61,new V(0,-.117f,.083f)),Grab61.Axle);
            Expect61(PairReady61,"loose wheel and axle");break;
        case "werkPair":
            PreparePair92();
            Ring61(pinion61,173,Grab61.Align,92);
            Drag61(Project61(shaft61.position),P.right*410,Grab61.Join);
            Ring61(nut61,63,Grab61.Secure,90);
            Expect61(HasDrive61,"drive from inventory");break;
        case "werkDrive":
            Aim61(socket61);Select61("Antrieb61");
            Bag92(View61.Drive,Project61(socket61.position));
            Pause61(.4f);
            Ring61(pair61,136,Grab61.Turn,137);
            Expect61(parts61.turned,"cabinet engaged");break;
        case "werkJammed":case "werkLock":
            Aim61(safe76);Select61("Feldpost");Expect61(view61==View61.Locker,"real locker");
            if(images19)Capture61("spind-zu");
            Drag61(Local61(bolt76,new V(-.108f,0,-.089f)),P.left*242,Grab61.WardBolt);
            Expect61(!parts61.wardBolt,"tongue holds bolt");
            Drag61(Local61(catch76,V.back*.078f),P.up*131,Grab61.WardCatch);
            Drag61(Local61(bolt76,new V(-.108f,0,-.089f)),P.left*242,Grab61.WardBolt);
            if(bedToken19)Bag92(View61.Ward,Project61(plug76.position));else Click61(Project61(plug76.position),Grab61.WardKey);Pause61(.38f);
            if(id=="werkJammed"){
                Expect61(!parts61.wardKey&&!parts61.wardOpen,"no key before mirror");
                ResetPuzzle61();Expect61(!parts61.wardCatch&&!parts61.wardBolt,"locker reset");
                break;
            }
            Expect61(parts61.wardKey,"holder key fits");Reload61("locker with key");
            Aim61(safe76);Select61("Feldpost");Pause61(.46f);
            if(images19)Capture61("spind-schluessel");
            Ring61(plug76,46,Grab61.WardTurn,93);
            Expect61(parts61.wardOpen&&letterOpen19,"door now free");break;
        case "werkCrank":
            Aim61(crank24);Select61("Kurbel76");
            Expect61(CarryWheel76&&view61==View61.Crank,"one crank in hand");break;
        case "werkRoll":
            Aim61(hub76);Select61("Mangelrad");
            Expect61(CarryWheel76&&view61==View61.Mangle,"washer and crank");
            if(images19)Capture61("mangel-lose");
            Bag92(View61.Crank,Project61(hub76.position));
            Pause61(.38f);
            Expect61(!CarryWheel76&&parts61.crankFitted,"crank installed");
            ResetPuzzle61();Expect61(CarryWheel76,"crank recovered");
            Bag92(View61.Crank,Project61(hub76.position));
            Pause61(.38f);
            Reload61("fitted crank");Aim61(hub76);Select61("Mangelrad");Pause61(.4f);
            if(images19)Capture61("mangel-bereit");
            Ring61(hub76,186,Grab61.Roll,165);
            Expect61(hem24==2&&arc24>0&&!AtBench61,"driving rollers");break;
        default:throw new ArgumentException(id);
        }
        if(AtBench61)Exit61();
    }
    IEnumerator Check61(){
        yield return null;
        Debug.Log("QA61 actual entry "+Application.dataPath);
        ResetGame();wake=5;clock=7;torch=true;SetSwitch(true);yield return null;
        var desk=new V(-4.46f,.012f,5.65f);
        Arrive61(desk,lamp61.position);yield return null;
        Capture61("01-wache-torch");
        Select61("Lampe61");yield return null;
        Capture61("02-lamp");Expect61(bulb87.sharedMesh==lampe87[5]&&lamp61.GetComponentsInChildren<MeshFilter>().Length==7,"r09 single unlit bulb plus key");
        Click61(Local61(button61,V.up*.026f),Grab61.Switch);
        Pause61(.83f);yield return null;
        Capture61("03-stem");
        Expect61(parts61.lit&&light61==1&&bulb87.sharedMesh==lampe87[6],"stem opens and glass glows");
        Drag61(Local61(sleeve61,V.back*.106f),P.down*86,Grab61.Sleeve);
        Expect61(parts61.sleeve,"sleeve down");ResetPuzzle61();
        Expect61(!parts61.sleeve&&!parts61.key,"reset sleeve");
        Drag61(Local61(sleeve61,V.back*.106f),P.down*86,Grab61.Sleeve);
        yield return null;Capture61("04-key");
        Click61(Project61(key61.position),Grab61.Key);
        Expect61(parts61.key&&!key61.gameObject.activeSelf,"single key");
        Reload61("key");Expect61(bulb87.sharedMesh==lampe87[6]&&lamp61.GetComponentsInChildren<MeshFilter>().Length==6,"r09 single lamp restored without key");torch=false;yield return null;Capture61("05-desk-on");
        Aim61(watch61);Select61("Uhr61");yield return null;
        Capture61("06-watch");
        var initial=angle61;
        Drag61(new P(175,324),P.right*(360/.46f),Grab61.Spin);
        Expect61(Q.Angle(initial,angle61)<.2f,"360 rotation");
        PointerInput61(new P(650,200),false,false,false,false,1,.02f);
        Expect61(zoom61>1,"zoom");
        Drag61(new P(353,331),P.right*(166/.46f),Grab61.Spin);
        yield return null;Capture61("07-rear");
        Click61(Local61(watch61,Bolt61),Grab61.Lock);
        Expect61(!keyIn61,"slot alone cannot summon key");
        Bag92(View61.Chart,Local61(watch61,Bolt61));
        Expect61(!keyIn61&&parts61.key,"wrong part safe");
        Bag92(View61.Key,Local61(watch61,Bolt61));Pause61(.54f);yield return null;
        Capture61("08-key-seated");
        Ring61(lock61,44,Grab61.Lock,78);Pause61(1);yield return null;
        Capture61("09-open");Expect61(parts61.lid&&caseOpen61==1,"watch opened");
        Drag61(Project61(b61.position),P.up*105,Grab61.B);
        Expect61(!parts61.slideB,"interlock");
        Drag61(Project61(a61.position),P.left*91,Grab61.A);
        Drag61(Project61(b61.position),P.up*118,Grab61.B);
        Expect61(parts61.slideA&&parts61.slideB,"both tabs clear");
        Click61(Local61(watch61,new V(0,-.117f,.083f)),Grab61.Axle);
        Expect61(parts61.axle&&!watch61.Find("Axle").gameObject.activeSelf,"axle removed");
        Reload61("watch disassembled");
        Inspect61(View61.Axle);
        Bag92(View61.Watch);
        Expect61(view61==View61.Watch&&parts61.lid&&!watch61.Find("Axle").gameObject.activeSelf,"watch icon reopens changed model");
        Capture61("10-stripped");Exit61();
        powerTime=5;powerStage=powerCue28=6;SetSwitch(false);StartPowerLight27();
        Arrive61(new V(4.88f,.012f,5),chest61.position);yield return null;
        Expect61(linens92&&rolls92&&Mathf.Abs(linens92.bounds.min.y-.980f)<.0005f&&Mathf.Abs(rolls92.bounds.min.y-1.114625f)<.0005f,"reserve textiles on shelf");
        var chestAt92=chest61.position;
        var lastEye92=cam.transform.position;
        var lastRot92=cam.transform.rotation;
        Capture61("11-vorrat");Select61("Kasten61");yield return null;
        var foot96=chest61.Find("Korpus").GetComponent<Renderer>().bounds;
        Expect61(Mathf.Abs(foot96.min.y-.8735f)<.0001f&&foot96.min.z>4.805f&&foot96.max.z<5.34f+.18f,"r12 on table with clear edge");
        Capture61("12-box");
        var closed92=chest61.rotation;
        Drag61(new P(306,234),new P(145,-88),Grab61.Spin);
        Expect61(chest61.position==chestAt92&&chest61.rotation==closed92&&!chest61.parent&&!table61.gameObject.activeSelf,"case stays on real table under RMB");
        Exit61();
        Expect61(V.Distance(lastEye92,cam.transform.position)<.002f&&Q.Angle(lastRot92,cam.transform.rotation)<.09f,"restore player view");
        Aim61(chest61);Select61("Kasten61");
        Drag61(Local61(left61,new V(.044f,0,-.041f)),P.left*102,Grab61.Left);
        Expect61(!parts61.left,"locked catches");
        Drag61(Local61(pin61,new V(0,-.036f,-.065f)),P.down*95,Grab61.Pin);
        Drag61(Local61(left61,new V(.044f,0,-.041f)),P.left*106,Grab61.Left);
        Expect61(parts61.left&&!parts61.right,"partially open");
        ResetPuzzle61();Expect61(!parts61.pin&&!parts61.left,"toolbox reset");
        Drag61(Local61(pin61,new V(0,-.036f,-.065f)),P.down*95,Grab61.Pin);
        Drag61(Local61(right61,new V(-.044f,0,-.041f)),P.right*106,Grab61.Right);
        Drag61(Local61(left61,new V(.044f,0,-.041f)),P.left*106,Grab61.Left);
        Drag61(Local61(boxLid61,handle77),P.up*243,Grab61.Lid);
        Pause61(1.27f);yield return null;Capture61("13-tray");
        Expect61(parts61.box&&boxOpen61==1,"box lid");
        Expect61(boxLid61.Find("Bügel").GetComponent<MeshFilter>().sharedMesh==koffer80[2],"r07 hinged handle");
        Capture61("koffer-offen");
        Expect61(pinion61.gameObject.activeInHierarchy&&uvLamp.gameObject.activeInHierarchy&&chest61.position==chestAt92,"real loaded tray");
        Exit61();Capture61("welt-offen");Aim61(chest61);Select61("Kasten61");
        Drag61(Local61(boxLid61,handle77),P.down*263,Grab61.Lid);Pause61(.77f);
        Expect61(!LidOpen77&&parts61.box&&boxOpen61==0,"hinge closes");
        Click61(Local61(boxLid61,handle77),Grab61.Lid);Pause61(.4f);
        Expect61(!LidOpen77&&boxOpen61==0,"click cannot open lid");
        Drag61(Local61(boxLid61,handle77),P.up*69,Grab61.Lid);Pause61(.4f);
        Expect61(!LidOpen77&&boxOpen61==0,"short lift settles back");
        Drag61(Project61(boxLid61.Find("Bügel").position),P.up*240,Grab61.Lid);Pause61(.77f);
        Expect61(LidOpen77&&boxOpen61==1,"direct hinge drag opens");
        Click61(Project61(uvLamp.position),Grab61.UV);
        Click61(Project61(pinion61.position),Grab61.Gear);
        Expect61(acquired&&PairReady61,"UV and wheel taken");Reload61("loose pair");
        Expect61(acquired&&uvLamp.parent==cam.transform,"UV retained");
        Arrive61(new V(5.03f,.01f,5.61f),chest61.position);Capture61("welt-leer");
        Aim61(chest61);Select61("Kasten61");
        Expect61(!pinion61.IsChildOf(chest61)&&!uvLamp.IsChildOf(chest61)&&chest61.position==chestAt92,"empty tray on restore");
        Capture61("koffer-leer");Exit61();
        Arrive61(new V(4.977f,.01f,3.967f),new V(6.261f,1.43f,3.853f));
        Select61("Lampenfach");
        for(int j=0;j<91;j++)Control(1/60f,P.zero,P.zero,false,false);
        Expect61(lockerOpen26&&!LockerBusy26,"reserve cabinet opened");
        torch=true;Aim61(linens92.transform);Capture61("reserve-offen");torch=false;
        PreparePair92();yield return null;Expect61(view61==View61.Pair,"physical combination");Capture61("14-pair");
        Drag61(Project61(shaft61.position),P.right*405,Grab61.Join);
        Expect61(!parts61.joined,"keyway refuses misalignment");
        Ring61(pinion61,173,Grab61.Align,92);
        Drag61(Project61(shaft61.position),P.right*410,Grab61.Join);
        Expect61(parts61.joined,"spline mated");yield return null;Capture61("15-join");
        Ring61(nut61,63,Grab61.Secure,90);
        Expect61(HasDrive61&&!LooseGear61&&!LooseAxle61,"new item, no duplicates");
        yield return null;Capture61("16-drive");Reload61("assembled");
        var hall=new V(-.314f,.01f,12);
        Arrive61(hall,socket61.position);yield return null;Capture61("17-cabinet");
        Select61("Antrieb61");yield return null;Capture61("18-socket");lit94=true;Capture61("18-licht");
        Expect61(!pair61.gameObject.activeInHierarchy,"no automatic drive");
        Bag92(View61.Watch,Project61(socket61.position));
        Expect61(!pair61.gameObject.activeInHierarchy&&HasDrive61,"wrong choice does not insert");
        Bag92(View61.Drive,new P(254,382));Pause61(.4f);
        Expect61(!parts61.inserted&&HasDrive61&&!pair61.gameObject.activeInHierarchy,"short drive drag returns");
        Bag92(View61.Drive,Project61(socket61.position)+P.up*204);Pause61(.4f);
        Expect61(!parts61.inserted&&HasDrive61,"miss returns");
        Expect61(plunger84.localPosition.z==.085f&&counter77.GetComponent<MeshFilter>().sharedMesh==antrieb84[4],"r08 empty and clear");
        Bag92(View61.Drive,Project61(socket61.position));Capture61("18-hand");
        Expect61(parts61.inserted&&depth61<1&&Pick61(Project61(pair61.position)+P.up*136)==Grab61.None,"seat travels before turning");
        Pause61(.4f);ResetPuzzle61();
        Expect61(!parts61.inserted&&HasDrive61&&!PairReady61,"unseat without duplication");
        Bag92(View61.Drive,Project61(socket61.position));
        Pause61(.4f);Reload61("inserted");
        Arrive61(hall,socket61.position);Select61("Antrieb61");
        Expect61(Pick61(Project61(pair61.position))==Grab61.None,"seated centre is not a rim");
        Expect61(parts61.inserted&&!HasDrive61,"inserted");
        yield return null;Capture61("19-fitted");
        Expect61(Mathf.Abs(plunger84.localPosition.z-.242f)<.0001f,"r08 shaft depresses plunger on restore");
        Expect61(Mathf.Abs(pair61.localPosition.z+.084f)<.0001f&&Mathf.Abs(counter77.localPosition.y-.463f)<.0001f,"drive axes in one plane");
        Ring61(pair61,136,Grab61.Turn,-136);Pause61(.42f);
        Expect61(!parts61.turned&&rack77.localPosition==V.zero,"reverse meets rack stop");
        Ring61(pair61,136,Grab61.Turn,37);Pause61(.42f);
        Expect61(!parts61.turned&&rack77.localPosition==V.zero,"short turn re-locks");
        Ring61(pair61,136,Grab61.Turn,137);
        Expect61(rack77.localPosition.x<-.45f,"rack clears lever");Capture61("19-frei");
        Expect61(parts61.turned,"drive engaged");Reload61("engaged");
        Expect61(rack77.localPosition.x<-.45f,"rack clearance restored");
        Expect61(Q.Angle(follower84.localRotation,pair61.localRotation)<.1f&&Q.Angle(counter77.localRotation,Q.Euler(0,0,378))<.1f&&Mathf.Abs(rack77.localPosition.x+.4552168f)<1e-5f,"r08 drive train restored");
        Arrive61(hall,socket61.position);
        torch=false;yield return null;Capture61("19-ohne");
        torch=true;yield return null;Capture61("19-mit");
        Arrive61(new V(.32f,.012f,11.22f),socket61.position);
        yield return null;Capture61("19-seite");
        for(int i=0;i<3;i++){
            Aim61(knobs[i]);
            for(int j=0;j<pruefung25[i];j++)Select61("Dial"+i);
        }
        TurnControls(2);
        Arrive61(hall,new V(1.013f,.973f,12));Select61("Test");
        Expect61(moving==locker,"cabinet rolling");
        for(int i=0;i<160;i++)Control(1f/60,P.zero,P.zero,false,false);
        yield return null;Capture61("20-moved");
        Expect61(!moving&&phase==2&&V.Distance(locker.position,Stroke(locker))<.001f,"rail complete");
        Arrive61(hall,new V(2.4f,1.12f,12));Select61("Hatch");
        for(int i=0;i<120;i++)Control(1f/60,P.zero,P.zero,false,false);
        Expect61(phase==4&&hatchOpen,"room 04 accessible");Reload61("room 04 open");
        yield return null;Capture61("21-room04");
        Expect61(!patrol.gameObject.activeSelf&&meter.peak==0&&meter.inputPeak==0,"silent run, empty corridor");
        yield return null;
    }
}
