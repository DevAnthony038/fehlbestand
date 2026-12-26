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
        actions61=Array.IndexOf(args,"-paper61")>=0?CheckPaper61():Check61();return true;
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
    }
    void Aim61(Transform part,V at=default){
        Arrive61(transform.position,part.TransformPoint(at));
    }
    void Click61(P at,Grab61 g){
        Expect61(Pick61(at)==g,"pick "+g+" at "+at+" got "+Pick61(at));
        PointerInput61(at,true,false,true,false,0,.0167f);
        PointerInput61(at,false,false,false,true,0,.0167f);
    }
    void Drag61(P at,P by,Grab61 g,float degrees=0){
        if(g!=Grab61.Spin)Expect61(Pick61(at)==g,"grip "+g+" got "+Pick61(at)+" at "+at);
        PointerInput61(at,g!=Grab61.Spin,g==Grab61.Spin,true,false,0,.0167f);
        P p=at;
        for(int j=1;j<=20;j++){
            float f=j/20f;
            p=degrees==0?at+by*f:at-by+(P)(Q.Euler(0,0,-degrees*f)*(V)by);
            PointerInput61(p,false,false,true,false,0,.0167f);
            if(j==10&&g!=Grab61.Spin)Capture61("during-"+g);
        }
        PointerInput61(p,false,false,false,true,0,.0167f);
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
    IEnumerator Check61(){
        yield return null;
        Debug.Log("QA61 actual entry "+Application.dataPath);
        ResetGame();wake=5;clock=7;torch=true;SetSwitch(true);yield return null;
        var desk=new V(-4.46f,.012f,5.65f);
        Arrive61(desk,lamp61.position);yield return null;
        Capture61("01-wache-torch");
        Select61("Lampe61");yield return null;
        Capture61("02-lamp");
        Click61(Local61(button61,V.up*.026f),Grab61.Switch);
        Pause61(.83f);yield return null;
        Capture61("03-stem");
        Expect61(parts61.lit&&light61==1,"stem opens");
        Drag61(Local61(sleeve61,V.back*.106f),P.down*86,Grab61.Sleeve);
        Expect61(parts61.sleeve,"sleeve down");ResetPuzzle61();
        Expect61(!parts61.sleeve&&!parts61.key,"reset sleeve");
        Drag61(Local61(sleeve61,V.back*.106f),P.down*86,Grab61.Sleeve);
        yield return null;Capture61("04-key");
        Click61(Project61(key61.position),Grab61.Key);
        Expect61(parts61.key&&!key61.gameObject.activeSelf,"single key");
        Reload61("key");torch=false;yield return null;Capture61("05-desk-on");
        Aim61(watch61);Select61("Uhr61");yield return null;
        Capture61("06-watch");
        var initial=angle61;
        Drag61(new P(175,324),P.right*(360/.46f),Grab61.Spin);
        Expect61(Q.Angle(initial,angle61)<.2f,"360 rotation");
        PointerInput61(new P(650,200),false,false,false,false,1,.02f);
        Expect61(zoom61>1,"zoom");
        Drag61(new P(353,331),P.right*(166/.46f),Grab61.Spin);
        yield return null;Capture61("07-rear");
        Click61(Local61(watch61,Bolt61),Grab61.Lock);Pause61(.54f);yield return null;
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
        var icon=Slot61(0).center;
        PointerInput61(new P(icon.x,720-icon.y),true,false,true,false,0,.0167f);
        Expect61(view61==View61.Watch&&parts61.lid&&!watch61.Find("Axle").gameObject.activeSelf,"watch icon reopens changed model");
        Capture61("10-stripped");Exit61();
        powerTime=5;powerStage=powerCue28=6;SetSwitch(false);StartPowerLight27();
        Arrive61(new V(4.88f,.012f,5),chest61.position);yield return null;
        Capture61("11-vorrat");Select61("Kasten61");yield return null;
        Capture61("12-box");
        Drag61(Local61(left61,new V(.044f,0,-.041f)),P.left*102,Grab61.Left);
        Expect61(!parts61.left,"locked catches");
        Drag61(Local61(pin61,new V(0,-.036f,-.065f)),P.down*95,Grab61.Pin);
        Drag61(Local61(left61,new V(.044f,0,-.041f)),P.left*106,Grab61.Left);
        Expect61(parts61.left&&!parts61.right,"partially open");
        ResetPuzzle61();Expect61(!parts61.pin&&!parts61.left,"toolbox reset");
        Drag61(Local61(pin61,new V(0,-.036f,-.065f)),P.down*95,Grab61.Pin);
        Drag61(Local61(right61,new V(-.044f,0,-.041f)),P.right*106,Grab61.Right);
        Drag61(Local61(left61,new V(.044f,0,-.041f)),P.left*106,Grab61.Left);
        Click61(Local61(boxLid61,new V(0,.259f,-.31f)),Grab61.Lid);
        Pause61(1.27f);yield return null;Capture61("13-tray");
        Expect61(parts61.box&&boxOpen61==1,"box lid");
        Click61(Project61(uvLamp.position),Grab61.UV);
        Click61(Project61(pinion61.position),Grab61.Gear);
        Expect61(acquired&&PairReady61,"UV and wheel taken");Reload61("loose pair");
        Expect61(acquired&&uvLamp.parent==cam.transform,"UV retained");
        OpenBag61();yield return null;Expect61(view61==View61.Pair,"physical combination");Capture61("14-pair");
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
        Select61("Antrieb61");yield return null;Capture61("18-socket");
        var head=Local61(pair61,Head61);
        var axis=Local61(socket61,Head61+V.back*.373f)-head;
        Expect61(Pick61(Project61(pair61.position)+P.up*144)==Grab61.None,"loose rim is not a handle");
        Drag61(head,axis*.36f,Grab61.Insert);Pause61(.4f);
        Expect61(!parts61.inserted&&HasDrive61&&pair61.localPosition==Rest61,"short drag returns");
        Drag61(head,axis+P.up*220,Grab61.Insert);Pause61(.4f);
        Expect61(!parts61.inserted&&HasDrive61,"miss returns");
        Drag61(head,axis,Grab61.Insert);
        Expect61(parts61.inserted&&depth61<1&&Pick61(Project61(pair61.position)+P.up*136)==Grab61.None,"seat travels before turning");
        Pause61(.4f);ResetPuzzle61();
        Expect61(!parts61.inserted&&HasDrive61&&!PairReady61,"unseat without duplication");
        Drag61(head,axis,Grab61.Insert);Pause61(.4f);Reload61("inserted");
        Arrive61(hall,socket61.position);Select61("Antrieb61");
        Expect61(Pick61(Project61(pair61.position))==Grab61.None,"seated centre is not a rim");
        Expect61(parts61.inserted&&!HasDrive61,"inserted");
        yield return null;Capture61("19-fitted");Ring61(pair61,136,Grab61.Turn,137);
        Expect61(parts61.turned,"drive engaged");Reload61("engaged");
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
