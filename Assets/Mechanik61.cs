using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using P=UnityEngine.Vector2;

public partial class Survey {
    const string Bench61="Werk61";
    static float UIScale61=>Mathf.Min(Screen.width/1280f,Screen.height/720f);
    static P Window61(P p)=>(p-new P(Screen.width*.5f,Screen.height*.5f))/UIScale61+new P(640,360);
    P Project61(V p)=>Window61(cam.WorldToScreenPoint(p));
    P Local61(Transform t,V p)=>Project61(t.TransformPoint(p));
    static string Name61(View61 v)=>v switch {
        View61.Lamp=>"Schreibtischlampe",View61.Watch=>"Taschenuhr",View61.Chest=>"Feldkoffer",
        View61.Key=>"Messingschlüssel",View61.Axle=>"Vierkantachse",View61.Gear=>"Messingrad",
        View61.Pair=>"Rad und Achse",View61.Drive=>"Reglerantrieb",View61.Socket=>"Aufnahme am Regler",
        View61.Release=>"Hofstiege",View61.Archive=>"Plankassette",View61.Compare=>"Plansichtung",View61.Chart=>"Marschskizze",View61.Seal=>"Dienstschlüssel",View61.Order=>"Freigabevermerk",
        View61.Index=>"Registratur   ·   Fach 13",View61.Map=>"Lageplan",View61.Peg=>"Wartungsstift",
        View61.Store=>"Materialausgabe",View61.Fare=>"Fahrmarke",View61.Report=>"Bestandsmeldung",View61.Transport=>"Transportstelle",
        View61.NightBoard=>"Schlüsselbrett",View61.Dietz=>"Schlüssel · Dietz",View61.NightKey=>"Schlüssel · Roth",View61.Rehm=>"Schlüssel · Rehm",View61.Dispatch=>"Meldepult",View61.Rule=>"Fundsachen · Band III",View61.Slip=>"Verladeschein",View61.Track=>"Aktenregal",
        View61.Tag=>"Ausgabemarke",View61.Issue=>"Leinenfach",View61.Panel=>"Schalttafel 06",View61.Service=>"Schalthebel",
        View61.Ward=>"Spindschlüssel 7",View61.Locker=>"Spind 7",View61.Crank=>"Handkurbel",View61.Mangle=>"Wäschemangel",
        _=>"Gepäck"
    };
    string Prompt61()=>target switch{
        "Kurbel76"=>!parts61.crank?"Handkurbel nehmen":"",
        "Lampe61"=>"Schreibtischlampe untersuchen","Uhr61"=>"Taschenuhr einstecken",
        "Kasten61"=>"Feldkoffer untersuchen","Antrieb61"=>phase==0?"Regleraufnahme prüfen":"",
        "Prueflampe"=>LidOpen77&&!acquired?"Prüflampe nehmen":"",
        _=>""
    };
    void Sfx61(string id,float level=.57f){
        V p=display61?display61.position:eye;
        bool nearby=view61!=View61.Lamp&&view61!=View61.Chest&&view61!=View61.Socket;
        Foley26(sounds26.ContainsKey(id)?id:"Griff",nearby?eye:p,level,nearby);
    }
    bool Use61(){
        if(view61!=View61.None||moving)return false;
        switch(target){
            case "Kurbel76":
                if(!parts61.crank&&letterOpen19&&parts61.wardOpen){
                    parts61.crank=true;Fit76();Foley26("Griff",eye,.67f,true);
                    Inspect61(View61.Crank);Note61("Eine schwere Gusskurbel.",1.8f);
                }
                break;
            case "Lampe61":Inspect61(View61.Lamp);break;
            case "Kasten61":Inspect61(View61.Chest);break;
            case "Uhr61":
                if(!parts61.watch){
                    parts61.watch=true;Fit61();Foley26("Griff",eye,.45f,true);
                    Say("Die Uhr steht. Da klappert was im Gehäuse.",2.7f);
                    Inspect61(View61.Watch);
                }
                break;
            case "Antrieb61":if(phase==0)Inspect61(View61.Socket);break;
            case "Prueflampe":if(LidOpen77&&!acquired)CollectLamp();break;
            default:return false;
        }
        RequestStand();return true;
    }
    void ReturnModel61(){
        assembly102=0;
        CancelParcel92();offered92=View61.None;
        Front81();
        if(display61){
            display61.SetParent(parent61,false);display61.SetLocalPositionAndRotation(home61,pose61);
            display61.localScale=scale61;
            display61=null;
        }
        settleLid77=false;boxOpen61=LidOpen77?1:0;
        keyIn61=false;keyTime61=return61=0;depth61=parts61.inserted?1:0;
        grab61=hover61=Grab61.None;
        view61=View61.None;
        table61.gameObject.SetActive(false);backdrop61.gameObject.SetActive(false);
        Fit61();
    }
    void Exit61(){
        returnView92=View61.None;
        ReturnModel61();
        cam.transform.SetLocalPositionAndRotation(oldEye61,oldView61);
        Open("");cam.fieldOfView=oldFov61;
        if(outside89){Exterior79(true);return;}
        RequestStand();Animate61(0);
        if(!running)Save19();
    }
    Transform Model101(View61 next)=>next switch {
            View61.Release=>panel86,View61.Archive=>case85,View61.Compare=>board85,View61.Chart=>chart85,View61.Seal=>seal85,View61.Order=>order85,
            View61.Index=>index83,View61.Map=>plan83,View61.Peg=>pin83,
            View61.Store=>bins19[selected81],View61.Fare=>ticket81,View61.Report=>bill81,View61.Transport=>panel81,
            View61.NightBoard=>night97,View61.Dietz=>keys97[0],View61.NightKey=>keys97[1],View61.Rehm=>keys97[2],View61.Dispatch=>desk80,View61.Rule=>ruler80,View61.Slip=>slip80,View61.Track=>track80,
            View61.Issue=>issue78,View61.Tag=>tag78,View61.Service=>lever78,View61.Panel=>board78,
            View61.Ward=>bedKey19,View61.Locker=>safe76,View61.Mangle=>hub76,View61.Crank=>crank24,
            View61.Lamp=>lamp61,View61.Watch=>watch61,View61.Chest=>chest61,View61.Socket=>socket61,
            View61.Key=>key61,View61.Axle=>shaft61,View61.Gear=>pinion61,_=>pair61
        };
    void Inspect61(View61 next){
        if(!AtBench61){
            Relax26();comparing=false;
            oldEye61=cam.transform.localPosition;oldView61=cam.transform.localRotation;oldFov61=cam.fieldOfView;
            Open(Bench61);
        }else ReturnModel61();
        view61=next;notice61="";noticeTime61=zoom61=0;
        var scene=Model101(next);
        display61=scene;origin61=scene.position;parent61=scene.parent;
        home61=scene.localPosition;pose61=scene.localRotation;scale61=scene.localScale;
        if(Fixed92){
            lit94=torch;filter94=uvOn;
            approach92=0;
            from92=cam.transform.parent.TransformPoint(oldEye61);
            gaze92=cam.transform.parent.rotation*oldView61;
        }else{
        table61.gameObject.SetActive(true);backdrop61.gameObject.SetActive(true);
        cam.transform.SetPositionAndRotation(Studio61+V.back*2.7f,Q.identity);
        cam.fieldOfView=34;
        Seat61(scene,pivot61,V.zero,Q.identity);
        }
        scene.gameObject.SetActive(true);
        Fit61();DefaultView61();Animate61(0);StartPowerLight27();
    }
    void DefaultView61(){
        zoom61=1;look83=parts61.indexOpen?1:0;tilt80=false;look80=parts61.deskC?1:0;
        var s=parts61;
        angle61=view61 switch{
            View61.Release=>Q.Euler(-6,13,0),View61.Compare=>Q.Euler(11,0,0),View61.Archive=>Q.Euler(s.archiveLid?-65:-58,6,0),View61.Chart or View61.Seal or View61.Order=>Q.Euler(-5,6,0),
            View61.Index=>Q.Euler(s.indexOpen?-70:-10,0,0),View61.Map or View61.Peg=>Q.Euler(-7,9,0),
            View61.Store=>Q.Euler(s.tray?72:26,180,0),View61.Transport=>Q.identity,View61.Fare or View61.Report=>Q.Euler(-9,9,0),
            View61.NightBoard=>Q.identity,View61.NightKey or View61.Dietz or View61.Rehm=>Q.Euler(2,18,25),View61.Dispatch=>Q.Euler(s.deskC?-70:-16,0,0),View61.Rule=>Q.Euler(-11,29,0),View61.Track=>Q.Euler(-6,0,0),
            View61.Tag=>Q.Euler(-8,9,0),View61.Service=>Q.Euler(16,159,12),View61.Panel=>Q.identity,View61.Issue=>Q.Euler(s.open95?-57:-11,5,0),
            View61.Locker=>Q.Euler(-6,10,0),View61.Crank=>Q.Euler(-14,68,0),View61.Mangle=>Q.identity,
            View61.Lamp=>Q.Euler(-8,14,0),View61.Watch=>s.lid||keyIn61?Q.Euler(0,180,0):Q.Euler(0,-14,0),
            View61.Chest=>Q.Euler(LidOpen77?-49:-16,-8,0),View61.Pair=>Q.Euler(8,-18,0),
            View61.Drive=>Q.Euler(12,-36,0),View61.Socket=>Q.identity,
            View61.Key or View61.Axle=>Q.Euler(-26,65,21),_=>Q.Euler(4,-17,0)
        };
        Pose61();
    }
    void Pose61(){
        var s=parts61;
        float unit=view61 switch{
            View61.Release=>1.398f,View61.Archive=>Mathf.Lerp(3.16f,2.7f,opening96),View61.Compare=>2.16f,View61.Chart=>6.95f,View61.Seal=>6.53f,View61.Order=>5.24f,
            View61.Index=>2.6f+.71f*look83,View61.Map=>6.98f,View61.Peg=>6.31f,
            View61.Store=>1.81f,View61.Fare=>6.31f,View61.Report=>6.9f,View61.Transport=>1.083f,
            View61.NightBoard=>3.18f,View61.NightKey or View61.Dietz or View61.Rehm=>6.43f,View61.Dispatch=>2.71f+.22f*look80,View61.Track=>3.18f,View61.Rule=>4.31f,View61.Slip=>6.95f,
            View61.Issue=>Mathf.Lerp(3.38f,2.55f,tilt95),View61.Tag=>10,View61.Service=>4,View61.Panel=>.648f,
            View61.Ward=>5.8f,View61.Locker=>1.32f,View61.Crank=>2.14f,View61.Mangle=>CarryWheel76?.864f:1.12f,
            View61.Lamp=>1.073f,View61.Watch=>s.lid?.829f:.919f,View61.Chest=>Mathf.Lerp(1.17f,.824f,boxOpen61),
            View61.Socket=>1.029f,View61.Key or View61.Axle=>1.836f,View61.Gear or View61.Drive=>1.52f,
            _=>1.35f
        };
        float x=view61==View61.Lamp?.126f:view61==View61.Socket&&HasDrive61?.255f:view61==View61.Watch&&s.lid?-.409f:0;
        float y=view61==View61.Archive?Mathf.Lerp(.077f,-.123f,opening96):view61==View61.Track?.002f:view61==View61.Service?.287f:view61==View61.Panel?-.033f:view61==View61.Socket?-.058f:view61==View61.Watch?-.097f:view61==View61.Chest?Mathf.Lerp(-.046f,-.149f,boxOpen61):0;
        var centre=new V(x+.084f,y,0);
        if(view61==View61.Dispatch)centre-=angle61*V.back*(.174f*look80*unit*zoom61);
        if(view61==View61.Compare)zoom61=Mathf.Min(zoom61,1.173f);
        if(view61==View61.Archive)zoom61=Mathf.Min(zoom61,1.195f);
        if(view61==View61.Index)centre-=angle61*new V(0,-.032f+.157f*look83,-.208f*look83)*(unit*zoom61);
        if(view61==View61.Issue)centre-=angle61*(V.back*(.18f*tilt95))*(unit*zoom61);
        if(view61==View61.Store)centre-=angle61*V.forward*(-.034f*unit*zoom61);
        if(Fixed92){
            Frame92(centre,unit);
            return;
        }
        pivot61.SetLocalPositionAndRotation(centre,angle61);
        pivot61.localScale=V.one*unit*zoom61;
    }
    void Note61(string text,float delay=3.1f){notice61=text;noticeTime61=delay;}
    void ResetPuzzle61(){
        var s=parts61;
        CancelParcel92();offered92=View61.None;
        grab61=Grab61.None;keyIn61=false;keyTime61=0;
        switch(view61){
            case View61.Release:Clear86();break;
            case View61.Archive:if(!Dossier85)s.archiveCam=s.archiveBolt=s.archiveLid=false;break;
            case View61.Lamp:if(!s.key)s.sleeve=false;break;
            case View61.Watch:if(!s.axle)s.slideA=s.slideB=false;break;
            case View61.Chest:if(!s.box)s.left=s.right=s.pin=false;break;
            case View61.Pair:if(!s.secured)s.joined=s.aligned=false;break;
            case View61.Socket:
                if(!s.turned){s.inserted=false;depth61=return61=0;noticeTime61=0;}
                break;
        }
        ResetMachine81();ResetDesk80();ResetPanel78();ResetLock76();Sfx61("Raste");Fit61();DefaultView61();Animate61(0);
        RequestStand();
    }
    static readonly V Head61=new V(0,0,-.225f),Rest61=new V(-.948f,0,-.373f);
    float Radius61(Transform t,float r){
        var c=Local61(t,V.zero);
        return Mathf.Max(P.Distance(c,Local61(t,V.right*r)),P.Distance(c,Local61(t,V.up*r)));
    }
    float InsertTravel61(P d){
        var line=Local61(socket61,Rest61+V.right*.948f+Head61)-Local61(socket61,Rest61+Head61);
        float projected=P.Dot(d,line.normalized);
        float miss=(d-projected*line.normalized).magnitude;
        return Mathf.Min(projected/Mathf.Max(1,line.magnitude),Mathf.Clamp01(1.48f-miss/Mathf.Max(160,line.magnitude*.5f)));
    }
    // Project the actual moving handle into the same virtual 1280x720 grid as the HUD.
    bool LidOpen77=>parts61.box&&!parts61.boxShut;
    bool settleLid77;
    P lidDir77;
    static readonly V handle77=new V(0,.114f,-.604f);
    bool OnHandle77(P p){
        P a=Local61(boxLid61,handle77-V.right*.508f),b=Local61(boxLid61,handle77+V.right*.508f);
        var u=b-a;
        var t=Mathf.Clamp01(P.Dot(p-a,u)/Mathf.Max(1,u.sqrMagnitude));
        return P.Distance(a+u*t,p)<46||P.Distance(Local61(boxLid61,new V(0,.173f,-.36f)),p)<65||P.Distance(Local61(boxLid61,new V(0,.18f,-.31f)),p)<67;
    }
    Grab61 Pick61(P p){
        var s=parts61;
        bool Near(Transform t,V local,float size=32)=>P.Distance(p,Local61(t,local))<size;
        bool Front(Transform t,float min=.22f)=>V.Dot(t.forward,cam.transform.forward)>min;
        switch(view61){
        case View61.Release:return Pick86(p);
        case View61.Archive:case View61.Compare:return Pick85(p);
        case View61.Index:return Pick83(p);
        case View61.Store:case View61.Transport:return Pick81(p);
        case View61.Dispatch:case View61.NightBoard:case View61.Track:return Pick80(p);
        case View61.Issue:case View61.Panel:return Pick78(p);
        case View61.Lamp:
            if(Near(button61,V.up*.026f,37))return Grab61.Switch;
            if(Front(lamp61)&&s.lit&&light61>.91f&&!s.key){
                if(!s.sleeve&&Near(sleeve61,V.back*.106f,46))return Grab61.Sleeve;
                if(s.sleeve&&Near(key61,V.zero,67))return Grab61.Key;
            }break;
        case View61.Watch:
            if(V.Dot(watch61.forward,cam.transform.forward)>-.39f)break;
            if(!s.lid&&Near(watch61,Bolt61,54))return Grab61.Lock;
            if(s.lid&&caseOpen61>.95f&&!s.axle){
                if(!s.slideA&&Near(a61,V.forward*.025f,33))return Grab61.A;
                if(!s.slideB&&Near(b61,V.forward*.025f,33))return Grab61.B;
                P a=Local61(watch61,new V(-.305f,-.117f,.083f)),b=Local61(watch61,new V(.305f,-.117f,.083f));
                if(P.Distance(p,a+P.ClampMagnitude((b-a)*Mathf.Clamp01(P.Dot(p-a,b-a)/(b-a).sqrMagnitude),(b-a).magnitude))<34)return Grab61.Axle;
            }break;
        case View61.Chest:
            if(!s.box&&Front(chest61)){
                if(!s.pin&&Near(pin61,new V(0,-.015f,-.039f),48))return Grab61.Pin;
                if(!s.left&&Near(left61,V.back*.045f,53))return Grab61.Left;
                if(!s.right&&Near(right61,V.back*.045f,53))return Grab61.Right;
            }
            if(Front(chest61,.1f)&&OnHandle77(p))return Grab61.Lid;
            if(LidOpen77&&boxOpen61>.85f&&V.Dot(chest61.up,cam.transform.forward)<-.19f){
                if(!s.gear&&Near(pinion61,V.zero,87))return Grab61.Gear;
                if(!acquired&&Near(uvLamp,V.zero,96))return Grab61.UV;
            }break;
        case View61.Pair:
            if(!Front(pair61,.35f))break;
            if(s.joined&&Near(nut61,V.zero,102))return Grab61.Secure;
            if(!s.joined&&Near(shaft61,V.zero,98))return Grab61.Join;
            if(!s.aligned&&Near(pinion61,V.zero,215))return Grab61.Align;
            break;
        case View61.Socket:
            if(!Front(socket61,.53f))break;
            if(HasDrive61&&offered92==View61.Drive&&return61==0&&Near(pair61,Head61,Mathf.Max(56,Radius61(pair61,.155f))))return Grab61.Insert;
            if(s.inserted&&!s.turned&&depth61==1){
                float r=P.Distance(p,Project61(pair61.position))/Radius61(pair61,1);
                if(r>.17f&&r<.42f)return Grab61.Turn;
            }
            break;
        }
        return Pick76(p);
    }
    bool StartGrip61(Grab61 g,P p){
        var s=parts61;
        string why="";
        switch(g){
        case Grab61.Seal:if(warnAge86<1.05f)why="Der Bolzen läuft noch vor. Endgültiger Verschluss.";break;
        case Grab61.Unbolt:if(!pin86||seatPin94<1)why="Das Rad steht unter Spannung.";break;
        case Grab61.Strap:if(!s.archiveCam)why="Die Zunge stößt am Flügel an.";break;
        case Grab61.CaseLid:if(!s.archiveBolt)why="Die Lasche sitzt fest.";break;
        case Grab61.Draw:if(!s.match)why="Der Griff gibt nicht nach.";break;
        case Grab61.Trip:if(!s.stamped)why="Keine Fahrmarke im Leser.";break;
        case Grab61.Middle:if(!s.deskR)why="Ein kleines Schlüsselloch über dem Griff.";break;
        case Grab61.Tray95:if(!s.loose95)why="Oben links hakt etwas.";break;
        case Grab61.WardBolt:if(!s.wardCatch)why="Metall auf Metall. Der Riegel stößt an.";break;
        case Grab61.WardKey:why="Ein kleines Schloss. Die Sieben ist noch zu lesen.";break;
        case Grab61.WardTurn:if(keyIn76<.98f)return false;break;
        case Grab61.Lock:
            if(!keyIn61)why="Eine winzige, flache Öffnung im Deckel.";
            else if(keyTime61<.95f)return false;
            break;
        case Grab61.B:if(!s.slideA)why="Die beiden Laschen greifen ineinander.";break;
        case Grab61.Axle:if(!s.slideB)why="Die Achse sitzt noch unter der Feder.";break;
        case Grab61.Left:case Grab61.Right:if(!s.pin)why="Der Riegel sitzt fest.";break;
        case Grab61.Lid:
            if(!s.left||!s.right)why="Der Deckel hängt noch an den Beschlägen.";
            else{
                V at=boxLid61.localPosition;
                P lift=Local61(chest61,at+Q.Euler(86,0,0)*handle77)-Local61(chest61,at+handle77);
                lidDir77=lift.normalized*(LidOpen77?-1:1);
                settleLid77=false;
            }
            break;
        case Grab61.Turn:if(!s.inserted)why=HasDrive61?"Die Aufnahme ist noch leer.":"Auf der Welle fehlt ein Zahnrad.";break;
        }
        if(why!=""){Note61(why);Sfx61("Anschlag",.32f);return false;}
        slideAxis92=P.zero;mouseStart61=lastCursor61=p;grab61=g;travel61=turnAngle61=0;noticeTime61=0;
        return true;
    }
    void Pull61(P p){
        P d=p-mouseStart61;
        float Along(Transform t,V delta,float min=42){
            if(slideAxis92==P.zero){
                var line=Local61(t,delta)-Local61(t,V.zero);
                bool outward=grab61 is Grab61.Tray95 or Grab61.Draw or Grab61.Middle or Grab61.Index or Grab61.TakeLever;
                slideAxis92=outward&&line.magnitude<38?P.down:line.normalized;
                slideLength92=Mathf.Clamp(line.magnitude*.90f,min,outward?142:452);
            }
            return P.Dot(d,slideAxis92)/slideLength92;
        }
        float Turn(Transform t,float degrees){
            P c=Project61(t.position);
            P from=lastCursor61-c,to=p-c;
            if(from.magnitude>=16&&to.magnitude>=16)
                turnAngle61=Mathf.Clamp(turnAngle61-P.SignedAngle(from,to),-degrees,degrees);
            if(grab61==Grab61.Turn){
                // The rack is already against its right-hand stop.
                turnAngle61=Mathf.Max(0,turnAngle61);
                return turnAngle61/degrees;
            }
            return Mathf.Abs(turnAngle61)/degrees;
        }
        float v=grab61 switch{
            Grab61.SetKey=>Along(panel86,keyAt86-keyFrom86,117),Grab61.Authorize=>Turn(lock86,78),
            Grab61.SetPin=>Along(panel86,pinAt86-pinFrom86,117),Grab61.Flap=>Along(panel86,V.right*.147f,77),
            Grab61.Unbolt=>Turn(exitHandle24,92),Grab61.Seal=>Along(panel86,V.down*.122f,99),
            Grab61.Guard=>Turn(cam85,90),Grab61.Strap=>Along(case85,V.right*.078f,83),
            Grab61.CaseLid=>d.y/172f,Grab61.Overlay=>Slide85(p),
            Grab61.Index=>Along(index83,V.back*.336f,138),
            Grab61.Match=>Along(display61,tagSeat81-tagStart81,108),
            Grab61.Draw=>Along(display61,V.forward*.327f,112),
            Grab61.Scan=>Along(panel81,reading81.localPosition-ticketStart81,228),
            Grab61.Flip=>Mathf.Abs(d.x)/89,
            Grab61.Trip=>Along(panel81,V.down*.19f,104),
            Grab61.NightTurn=>Turn(lock97,90),
            Grab61.Middle=>Along(desk80,V.back*.301f,105),
            Grab61.Dock=>Mathf.Max(d.x,d.y)/137f,
            Grab61.Label95=>Along(issue78,V.right*.158f,62),
            Grab61.Catch95=>Along(issue78,V.down*.047f,52),
            Grab61.Tray95=>Along(issue78,V.back*.334f,109),
            Grab61.TakeLever=>d.y/104f,
            Grab61.FitLever=>FitLever78(p),
            Grab61.Knife=>Along(board78,V.up*(Energised26(activeKnife78)?-.367f:.367f),48),
            Grab61.Lid=>P.Dot(d,lidDir77)/204f,
            Grab61.WardCatch=>Along(safe76,V.up*.193f),
            Grab61.WardBolt=>Along(safe76,V.left*.35f),
            Grab61.WardTurn=>Turn(plug76,88),
            Grab61.CrankFit=>Along(hub76,V.right*1.084f),
            Grab61.Roll=>Turn(hub76,156),
            Grab61.Sleeve=>Along(lamp61,V.down*.109f),
            Grab61.Lock=>Turn(lock61,80),
            Grab61.A=>Along(watch61,V.right*.135f),
            Grab61.B=>Along(watch61,V.up*.172f),
            Grab61.Pin=>Along(chest61,V.down*.116f),
            Grab61.Left=>Along(chest61,V.left*.136f),
            Grab61.Right=>Along(chest61,V.right*.136f),
            Grab61.Align=>Turn(pinion61,90),
            Grab61.Join=>Along(pair61,Centre61-ShaftStart61),
            Grab61.Secure=>Turn(nut61,90),
            Grab61.Insert=>InsertTravel61(d),
            Grab61.Turn=>Turn(pair61,135),
            _=>travel61
        };
        if(grab61==Grab61.Join&&!parts61.aligned)v=Mathf.Min(v,.721f);
        travel61=Mathf.Clamp01(v);lastCursor61=p;
    }
    void Drop61(P p){
        var s=parts61;
        var g=grab61;
        if(g==Grab61.Spin||g==Grab61.None){grab61=Grab61.None;return;}
        Pull61(p);grab61=Grab61.None;
        if(g==Grab61.Overlay){Compare85();return;}
        bool click=g==Grab61.TakeNight||g==Grab61.Withdraw||g==Grab61.Dossier||g==Grab61.Map||g==Grab61.Peg||g==Grab61.Fare||g==Grab61.Report||g==Grab61.TakeRule||g==Grab61.TakeSlip||g==Grab61.WardKey||g==Grab61.Switch||g==Grab61.Key||g==Grab61.Axle||g==Grab61.Gear||g==Grab61.UV;
        if(g==Grab61.Lid){
            settleLid77=true;
            if(travel61<.54f){
                if(travel61<.06f)Note61("Am Rand halten und ziehen.",1.5f);
                Sfx61("Anschlag",.23f);return;
            }
            s.boxShut=LidOpen77;s.box=true;
            Sfx61(s.boxShut?"Klinke":"Deckel");Fit61();RequestStand();return;
        }
        if(click?P.Distance(p,mouseStart61)>32:travel61<(g==Grab61.Seal?.982f:g is Grab61.TakeLever or Grab61.Tray95 or Grab61.Draw or Grab61.Middle or Grab61.Index?.54f:.74f)){
            if(g==Grab61.Insert){return61=travel61;Note61("Die Achse sitzt noch nicht.",1.4f);}
            else if(g==Grab61.Join&&!s.aligned&&travel61>.45f)Note61("Die flache Seite der Achse stößt am Rand an.");
            else if(travel61<.15f&&!click)Note61(Rotates61(g)?"Am Rand fassen und im Bogen ziehen.":"Den Griff entlang seiner Führung ziehen.");
            Sfx61("Anschlag",.34f);return;
        }
        string sound="Raste";
        switch(g){
            case Grab61.SetKey:key86=true;sound="Griff";break;
            case Grab61.Authorize:armed86=true;warnAge86=0;sound="Klinke";break;
            case Grab61.Withdraw:offered92=View61.None;Clear86();break;
            case Grab61.Flap:cover86=true;sound="Scharnier";break;
            case Grab61.SetPin:pin86=true;sound="Klinke";break;
            case Grab61.Unbolt:case Grab61.Seal:Latch86(g==Grab61.Seal);return;
            case Grab61.Guard:s.archiveCam=true;break;
            case Grab61.Strap:s.archiveBolt=true;sound="Schieber";break;
            case Grab61.CaseLid:s.archiveLid=true;tilt85=true;sound="Deckel";break;
            case Grab61.Dossier:Recover85();return;
            case Grab61.Index:s.indexOpen=true;tilt83=true;sound="Lade";break;
            case Grab61.Map:case Grab61.Peg:Collect83(g==Grab61.Map);return;
            case Grab61.Match:
                if(selected81!=2){Note61("Die Kerbe passt nicht.");Sfx61("Anschlag");return;}
                s.match=true;sound="Klinke";break;
            case Grab61.Draw:s.tray=true;focus81=true;sound="Lade";break;
            case Grab61.Fare:case Grab61.Report:Collect81(g==Grab61.Fare);return;
            case Grab61.Scan:s.stamped=true;sound="Klinke";break;
            case Grab61.Flip:carriers^=1<<blade81;sound="Marke";break;
            case Grab61.Trip:Trip81();return;
            case Grab61.TakeNight:LiftKey101();return;
            case Grab61.NightTurn:s.deskR=true;sound="Schluessel";break;
            case Grab61.Middle:s.deskC=true;tilt80=true;sound="Lade";break;
            case Grab61.TakeRule:case Grab61.TakeSlip:GetPaper80(g==Grab61.TakeRule);return;
            case Grab61.Dock:Release80();return;
            case Grab61.Label95:s.labelMoved95=true;sound="Schieber";break;
            case Grab61.Catch95:s.loose95=true;sound="Klinke";break;
            case Grab61.Tray95:s.open95=true;sound="Lade";break;
            case Grab61.TakeLever:
                found24=true;Sfx61("Griff");Inspect61(View61.Service);RequestStand();return;
            case Grab61.FitLever:s.serviceFit=true;sound="Schieber";break;
            case Grab61.Knife:sound=Switch95();break;
            case Grab61.WardCatch:s.wardCatch=true;sound="Schieber";break;
            case Grab61.WardBolt:s.wardBolt=true;sound="Schieber";break;
            case Grab61.WardKey:s.wardKey=true;sound="Schluessel";break;
            case Grab61.WardTurn:OpenLocker76();Sfx61("Klinke");Exit61();return;
            case Grab61.CrankFit:s.crankFitted=true;sound="Griff";break;
            case Grab61.Roll:
                hem24=2;arc24=180;Sfx61("Drehung");Exit61();SeatMangle24();return;
            case Grab61.Switch:s.lit=!s.lit;sound="Schalter";break;
            case Grab61.Sleeve:s.sleeve=true;sound="Schieber";break;
            case Grab61.Key:s.key=true;sound="Schluessel";Note61("Messingschlüssel eingesteckt.");break;
            case Grab61.Lock:s.lid=true;keyIn61=false;sound="Uhr";break;
            case Grab61.A:s.slideA=true;sound="Schieber";break;
            case Grab61.B:s.slideB=true;break;
            case Grab61.Axle:s.axle=true;sound="Zahn";Note61("Vierkantachse eingesteckt.");break;
            case Grab61.Pin:s.pin=true;break;
            case Grab61.Left:s.left=true;sound="Schieber";break;
            case Grab61.Right:s.right=true;sound="Schieber";break;
            case Grab61.Gear:s.gear=true;sound="Zahn";Note61("Messingrad eingesteckt.");break;
            case Grab61.UV:CollectLamp();Note61("Prüflampe eingesteckt.   F   Filterlicht");break;
            case Grab61.Align:s.aligned=true;break;
            case Grab61.Join:s.joined=true;sound="Zahn";break;
            case Grab61.Secure:s.secured=true;Sfx61("Zahn");Inspect61(View61.Drive);Note61("Die Sicherung sitzt. Reglerantrieb im Gepäck.");RequestStand();return;
            case Grab61.Insert:s.inserted=true;sound="Griff";break;
            case Grab61.Turn:s.turned=true;sound="Drehung";Note61("Die Kupplung greift.",1.4f);break;
        }
        Sfx61(sound);Fit61();Animate61(0);RequestStand();
    }
    static bool Rotates61(Grab61 g)=>g==Grab61.NightTurn||g==Grab61.Unbolt||g==Grab61.Authorize||g==Grab61.Guard||g==Grab61.WardTurn||g==Grab61.Roll||g==Grab61.Align||g==Grab61.Secure||g==Grab61.Turn||g==Grab61.Lock;
    void PointerInput61(P p,bool left,bool right,bool held,bool up,float wheel,float dt){
        if(!AtBench61)return;
        if(Fixed92&&approach92<1){
            approach92=Mathf.Min(1,approach92+dt*3.4f);
            Pose61();
            if(approach92<1){Animate61(dt);return;}
        }
        if(assembly102>0){PosePair102(dt);return;}
        if(lifting103>=0||refused101>=0||bookSlide101>0||match108>0){Animate61(dt);return;}
        if(parcel92!=View61.None){
            if(right){CancelParcel92();return;}
            if(held||up)Carry92(p,up);
            if(AtBench61&&assembly102==0)Animate61(dt);
            return;
        }
        if(grab61==Grab61.None&&Mathf.Abs(wheel)>.01f){
            zoom61=Mathf.Clamp(zoom61+wheel*.083f,.71f,view61==View61.Socket&&HasDrive61||view61==View61.Mangle&&CarryWheel76?1.08f:1.56f);Pose61();
        }
        if(grab61==Grab61.None){
            hover61=Pick61(p);
            if(left&&BagClick61(p))return;
            if(right&&!Fixed92){grab61=Grab61.Spin;lastCursor61=p;}
            else if(left&&hover61!=Grab61.None)StartGrip61(hover61,p);
        }
        if(grab61==Grab61.Spin&&held){
            var d=p-lastCursor61;
            angle61=Q.AngleAxis(-d.x*.46f,V.up)*Q.AngleAxis(d.y*.46f,V.right)*angle61;
            lastCursor61=p;Pose61();
        }else if(grab61!=Grab61.None&&held)Pull61(p);
        if(up)Drop61(p);
        if(view61==View61.Dispatch&&tilt80){
            if(grab61==Grab61.Spin)tilt80=false;
            else{
                look80=Mathf.MoveTowards(look80,1,dt*2.56f);
                angle61=Q.RotateTowards(angle61,Q.Euler(-70,0,0),dt*122);
                Pose61();if(look80==1)tilt80=false;
            }
        }
        if(view61==View61.Chest){
            if(grab61==Grab61.Spin)settleLid77=false;
            if(settleLid77&&grab61==Grab61.None){
                var look=Q.Euler(LidOpen77?-49:-16,-8,0);
                angle61=Q.RotateTowards(angle61,look,dt*60);
                if(Q.Angle(look,angle61)<.01f)settleLid77=false;
            }
            Pose61();
        }
        if(view61==View61.Watch&&parts61.lid&&caseOpen61<1)Pose61();
        Animate61(dt);if(view61==View61.Mangle||view61==View61.Socket)Pose61();noticeTime61=Mathf.Max(0,noticeTime61-dt);
    }
    // Update sees only the final cursor position when a complete gesture lands in one frame.
    // Unity's event queue retains the position of the press, each drag and the release.
    void BenchEvent61(Event e){
        if(running||!Application.isFocused)return;
        if(DispatchPointer92(e.type,e.button,e.mousePosition))e.Use();
    }
    bool DispatchPointer92(EventType type,int button,P gui){
        if(button>1)return false;
        bool down=type==EventType.MouseDown,up=type==EventType.MouseUp;
        if(!down&&!up&&type!=EventType.MouseDrag)return false;
        if(grab61!=Grab61.None&&(grab61==Grab61.Spin)!=(button==1))return false;
        P p=new P(gui.x,720-gui.y);
        var from=grab61;
        PointerInput61(p,down&&button==0,down&&button==1,!up,up,0,0);
        if(native61&&(up||down))Debug.Log($"QA61 gesture {Time.frameCount} {type} {p} {from}->{grab61} distance={travel61:F2} inserted={parts61.inserted} turned={parts61.turned}");
        return true;
    }
    bool BenchControl61(float dt,bool escape){
        if(!AtBench61)return false;
        if(escape||!running&&(Input.GetKeyDown(KeyCode.Tab)||Input.GetKeyDown(KeyCode.I))){Back92();return true;}
        if(!running){
            if(Fixed92&&Input.GetKeyDown(KeyCode.L)){
                lit94=!lit94;filter94=false;Sfx61("Schalter",.53f);
            }
            if(Fixed92&&acquired&&Input.GetKeyDown(KeyCode.F)){
                filter94=!filter94;lit94=false;Sfx61("Schalter",.53f);
            }
            if(Input.GetKeyDown(KeyCode.R)&&CanReset75()){CancelParcel92();ResetPuzzle61();}
            if(Input.GetKeyDown(KeyCode.Space))DefaultView61();
            if(Input.GetKeyDown(KeyCode.H))Note61(Hint61(),5);
            PointerInput61(Window61(Input.mousePosition),false,false,false,false,Input.mouseScrollDelta.y,dt);
            if(!Application.isFocused){CancelParcel92();grab61=Grab61.None;hover61=Grab61.None;}
        }
        return true;
    }
    void OpenBag61(){
        if(WorkInHand19()||EntryActive38||ride>0&&ride<1)return;
        Inspect61(Evidence85?View61.Order:parts61.map?View61.Map:parts61.peg?View61.Peg:HasTicket81?View61.Fare:parts61.report?View61.Report:OwnRule80?View61.Rule:parts61.slip80?View61.Slip:HasLever78?View61.Service:parts61.tag?View61.Tag:CarryWheel76?View61.Crank:HasDrive61?View61.Drive:LooseAxle61?View61.Axle:
            LooseGear61?View61.Gear:parts61.watch?View61.Watch:View61.Key);
    }
    string Hint61(){
        var s=parts61;
        if(view61==View61.Dispatch)return s.deskC?"Unterlagen und Einband liegen nebeneinander.":"Der Nachtdienst ist auf der Tafel vermerkt.";
        if(view61==View61.Track)return "Hinten im leeren Fach ist eine Druckstelle.";
        if(view61==View61.Chest&&!s.box)return !s.pin?"Unter dem roten Kopf ist das Blech blank.":"Die beiden Riegel laufen in entgegengesetzte Richtungen.";
        if(view61==View61.Watch&&!s.lid)return !s.key?"Der Deckel braucht ein feines Werkzeug.":"Auf der Rückseite sitzt ein kleiner Zylinder.";
        if(view61==View61.Pair)return !s.aligned?"Am Rand der Bohrung ist eine Nut.":!s.joined?"Das kurze Ende muss durchs Lager.":"Der gerändelte Ring hält die Achse.";
        if(!s.key)return s.lit?"Die Hülse am Schaft hat Schleifspuren.":"Auf dem Schreibtisch in der Wache steht eine alte Lampe.";
        if(!s.watch)return "Auf dem Umschlag neben der Lampe liegt etwas Rundes.";
        if(!s.axle)return "An beweglichen Teilen ist die Patina abgerieben.";
        if(!s.gear)return "In Vorrat 02 steht eine Werkzeugkiste zwischen den Verbandsachen.";
        if(!s.secured)return "Die beiden Fundstücke haben denselben Anschliff.";
        if(!s.inserted)return "Vorn am Schrank über den Bodenschienen fehlt ein Antrieb.";
        if(!s.turned)return "Die blanken Stellen am Rad liegen weit außen.";
        if(dimmed||powerStage<6)return "Das Relais braucht Strom. Der Hauptschalter sitzt im Gang.";
        return "Das Foto in der Wache zeigt den Schrank im Betrieb.";
    }
}
