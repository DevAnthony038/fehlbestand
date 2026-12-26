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
        View61.Lamp=>"Schreibtischlampe",View61.Watch=>"Taschenuhr",View61.Chest=>"Werkzeugkasten",
        View61.Key=>"Messingschlüssel",View61.Axle=>"Vierkantachse",View61.Gear=>"Messingrad",
        View61.Pair=>"Rad und Achse",View61.Drive=>"Reglerantrieb",View61.Socket=>"Aufnahme am Regler",
        _=>"Gepäck"
    };
    string Prompt61()=>target switch{
        "Lampe61"=>"Schreibtischlampe untersuchen","Uhr61"=>"Taschenuhr einstecken",
        "Kasten61"=>"Werkzeugkasten untersuchen","Antrieb61"=>phase==0?"Regleraufnahme prüfen":"",
        "Prueflampe"=>parts61.box&&!acquired?"Prüflampe nehmen":"",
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
            case "Prueflampe":if(parts61.box&&!acquired)CollectLamp();break;
            default:return false;
        }
        RequestStand();return true;
    }
    void ReturnModel61(){
        if(display61){
            display61.SetParent(parent61,false);display61.SetLocalPositionAndRotation(home61,pose61);
            display61.localScale=scale61;
            display61=null;
        }
        keyIn61=false;keyTime61=return61=0;depth61=parts61.inserted?1:0;
        grab61=hover61=Grab61.None;
        view61=View61.None;
        table61.gameObject.SetActive(false);backdrop61.gameObject.SetActive(false);
        Fit61();
    }
    void Exit61(){
        ReturnModel61();
        cam.transform.SetLocalPositionAndRotation(oldEye61,oldView61);
        Open("");cam.fieldOfView=oldFov61;
        RequestStand();Animate61(0);
        if(!running)Save19();
    }
    void Inspect61(View61 next){
        if(!AtBench61){
            Relax26();comparing=false;
            oldEye61=cam.transform.localPosition;oldView61=cam.transform.localRotation;oldFov61=cam.fieldOfView;
            Open(Bench61);
        }else ReturnModel61();
        view61=next;notice61="";noticeTime61=zoom61=0;
        var scene=next switch {
            View61.Lamp=>lamp61,View61.Watch=>watch61,View61.Chest=>chest61,View61.Socket=>socket61,
            View61.Key=>key61,View61.Axle=>shaft61,View61.Gear=>pinion61,_=>pair61
        };
        display61=scene;origin61=scene.position;parent61=scene.parent;
        home61=scene.localPosition;pose61=scene.localRotation;scale61=scene.localScale;
        table61.gameObject.SetActive(true);backdrop61.gameObject.SetActive(true);
        cam.transform.SetPositionAndRotation(Studio61+V.back*2.7f,Q.identity);
        cam.fieldOfView=34;
        Seat61(scene,pivot61,V.zero,Q.identity);
        scene.gameObject.SetActive(true);
        Fit61();DefaultView61();Animate61(0);StartPowerLight27();
    }
    void DefaultView61(){
        zoom61=1;
        var s=parts61;
        angle61=view61 switch{
            View61.Lamp=>Q.Euler(-8,14,0),View61.Watch=>s.lid||keyIn61?Q.Euler(0,180,0):Q.Euler(0,-14,0),
            View61.Chest=>Q.Euler(s.box?-49:-16,-8,0),View61.Pair=>Q.Euler(8,-18,0),
            View61.Drive=>Q.Euler(12,-36,0),View61.Socket=>Q.identity,
            View61.Key or View61.Axle=>Q.Euler(-26,65,21),_=>Q.Euler(4,-17,0)
        };
        Pose61();
    }
    void Pose61(){
        var s=parts61;
        float unit=view61 switch{
            View61.Lamp=>1.073f,View61.Watch=>s.lid?.829f:.919f,View61.Chest=>s.box?.824f:1.17f,
            View61.Socket=>1.029f,View61.Key or View61.Axle=>1.836f,View61.Gear or View61.Drive=>1.52f,
            _=>1.35f
        };
        float x=view61==View61.Lamp?.126f:view61==View61.Socket&&HasDrive61?.255f:view61==View61.Watch&&s.lid?-.409f:0;
        float y=view61==View61.Watch?-.097f:view61==View61.Chest?(s.box?-.149f:-.046f):0;
        pivot61.SetLocalPositionAndRotation(new V(x+.084f,y,0),angle61);
        pivot61.localScale=V.one*unit*zoom61;
    }
    void Note61(string text,float delay=3.1f){notice61=text;noticeTime61=delay;}
    void ResetPuzzle61(){
        var s=parts61;
        grab61=Grab61.None;keyIn61=false;keyTime61=0;
        switch(view61){
            case View61.Lamp:if(!s.key)s.sleeve=false;break;
            case View61.Watch:if(!s.axle)s.slideA=s.slideB=false;break;
            case View61.Chest:if(!s.box)s.left=s.right=s.pin=false;break;
            case View61.Pair:if(!s.secured)s.joined=s.aligned=false;break;
            case View61.Socket:
                if(!s.turned){s.inserted=false;depth61=return61=0;noticeTime61=0;}
                break;
        }
        Sfx61("Raste");Fit61();DefaultView61();Animate61(0);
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
    Grab61 Pick61(P p){
        var s=parts61;
        bool Near(Transform t,V local,float size=32)=>P.Distance(p,Local61(t,local))<size;
        bool Front(Transform t,float min=.22f)=>V.Dot(t.forward,cam.transform.forward)>min;
        switch(view61){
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
                if(!s.pin&&Near(pin61,new V(0,-.036f,-.065f),41))return Grab61.Pin;
                if(!s.left&&Near(left61,new V(.044f,0,-.041f),48))return Grab61.Left;
                if(!s.right&&Near(right61,new V(-.044f,0,-.041f),48))return Grab61.Right;
                if(Near(boxLid61,new V(0,.259f,-.31f),69)||Near(boxLid61,new V(0,.12f,-.632f),59))return Grab61.Lid;
            }
            if(s.box&&boxOpen61>.85f&&V.Dot(chest61.up,cam.transform.forward)<-.19f){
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
            if(HasDrive61&&return61==0&&Near(pair61,Head61,Mathf.Max(56,Radius61(pair61,.155f))))return Grab61.Insert;
            if(s.inserted&&!s.turned&&depth61==1){
                float r=P.Distance(p,Project61(pair61.position))/Radius61(pair61,1);
                if(r>.17f&&r<.42f)return Grab61.Turn;
            }
            break;
        }
        return Grab61.None;
    }
    bool StartGrip61(Grab61 g,P p){
        var s=parts61;
        string why="";
        switch(g){
        case Grab61.Lock:
            if(!s.key)why="Eine winzige, flache Öffnung im Deckel.";
            else if(!keyIn61){
                keyIn61=true;Sfx61("Schluessel");Fit61();return false;
            }else if(keyTime61<.95f)return false;
            break;
        case Grab61.B:if(!s.slideA)why="Die beiden Laschen greifen ineinander.";break;
        case Grab61.Axle:if(!s.slideB)why="Die Achse sitzt noch unter der Feder.";break;
        case Grab61.Left:case Grab61.Right:if(!s.pin)why="Der mittlere Stift hält beide Riegel.";break;
        case Grab61.Lid:if(!s.left||!s.right)why="Der Deckel hängt noch an den Beschlägen.";break;
        case Grab61.Turn:if(!s.inserted)why=HasDrive61?"Die Aufnahme ist noch leer.":"Auf der Welle fehlt ein Zahnrad.";break;
        }
        if(why!=""){Note61(why);Sfx61("Anschlag",.32f);return false;}
        mouseStart61=lastCursor61=p;grab61=g;travel61=turnAngle61=0;noticeTime61=0;
        return true;
    }
    void Pull61(P p){
        P d=p-mouseStart61;
        float Along(Transform t,V delta,float min=42){
            var line=Local61(t,delta)-Local61(t,V.zero);
            return P.Dot(d,line.normalized)/Mathf.Max(min,line.magnitude*.9f);
        }
        float Turn(Transform t,float degrees){
            P c=Project61(t.position);
            P from=lastCursor61-c,to=p-c;
            if(from.magnitude>=16&&to.magnitude>=16)
                turnAngle61=Mathf.Clamp(turnAngle61-P.SignedAngle(from,to),-degrees,degrees);
            return Mathf.Abs(turnAngle61)/degrees;
        }
        float v=grab61 switch{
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
        bool click=g==Grab61.Switch||g==Grab61.Key||g==Grab61.Axle||g==Grab61.Lid||g==Grab61.Gear||g==Grab61.UV;
        if(click?P.Distance(p,mouseStart61)>32:travel61<.74f){
            if(g==Grab61.Insert){return61=travel61;Note61("Die Achse mittig an die Buchse ziehen und dort loslassen.");}
            else if(g==Grab61.Join&&!s.aligned&&travel61>.45f)Note61("Die flache Seite der Achse stößt am Rand an.");
            else if(travel61<.15f&&!click)Note61(Rotates61(g)?"Am Rand fassen und im Bogen ziehen.":"Den Griff entlang seiner Führung ziehen.");
            Sfx61("Anschlag",.34f);return;
        }
        string sound="Raste";
        switch(g){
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
            case Grab61.Lid:s.box=true;sound="Deckel";break;
            case Grab61.Gear:s.gear=true;sound="Zahn";Note61("Messingrad eingesteckt.");break;
            case Grab61.UV:CollectLamp();uvLamp.localScale=uvScale61;Note61("Prüflampe eingesteckt.   F   Filterlicht");break;
            case Grab61.Align:s.aligned=true;break;
            case Grab61.Join:s.joined=true;sound="Zahn";break;
            case Grab61.Secure:s.secured=true;Sfx61("Zahn");Inspect61(View61.Drive);Note61("Die Sicherung sitzt. Reglerantrieb im Gepäck.");RequestStand();return;
            case Grab61.Insert:s.inserted=true;sound="Griff";break;
            case Grab61.Turn:s.turned=true;sound="Drehung";Note61("Die Kupplung greift. Oben hat sich der Hebel gelöst.");break;
        }
        Sfx61(sound);Fit61();Animate61(0);RequestStand();
    }
    static bool Rotates61(Grab61 g)=>g==Grab61.Align||g==Grab61.Secure||g==Grab61.Turn||g==Grab61.Lock;
    void PointerInput61(P p,bool left,bool right,bool held,bool up,float wheel,float dt){
        if(!AtBench61)return;
        if(grab61==Grab61.None&&Mathf.Abs(wheel)>.01f){
            zoom61=Mathf.Clamp(zoom61+wheel*.083f,.71f,view61==View61.Socket&&HasDrive61?1.08f:1.56f);Pose61();
        }
        if(grab61==Grab61.None){
            hover61=Pick61(p);
            if(left&&BagClick61(p))return;
            if(right){grab61=Grab61.Spin;lastCursor61=p;}
            else if(left&&hover61!=Grab61.None)StartGrip61(hover61,p);
        }
        if(grab61==Grab61.Spin&&held){
            var d=p-lastCursor61;
            angle61=Q.AngleAxis(-d.x*.46f,V.up)*Q.AngleAxis(d.y*.46f,V.right)*angle61;
            lastCursor61=p;Pose61();
        }else if(grab61!=Grab61.None&&held)Pull61(p);
        if(up)Drop61(p);
        if(view61==View61.Chest&&parts61.box&&boxOpen61<1&&grab61==Grab61.None){
            angle61=Q.RotateTowards(angle61,Q.Euler(-49,-8,0),dt*55);Pose61();
        }
        if(view61==View61.Watch&&parts61.lid&&caseOpen61<1)Pose61();
        Animate61(dt);noticeTime61=Mathf.Max(0,noticeTime61-dt);
    }
    // Update sees only the final cursor position when a complete gesture lands in one frame.
    // Unity's event queue retains the position of the press, each drag and the release.
    void BenchEvent61(Event e){
        if(running||!Application.isFocused||e.button>1)return;
        bool down=e.type==EventType.MouseDown,up=e.type==EventType.MouseUp;
        if(!down&&!up&&e.type!=EventType.MouseDrag)return;
        if(grab61!=Grab61.None&&(grab61==Grab61.Spin)!=(e.button==1))return;
        P p=new P(e.mousePosition.x,720-e.mousePosition.y);
        var from=grab61;
        PointerInput61(p,down&&e.button==0,down&&e.button==1,!up,up,0,0);
        if(native61&&(up||down))Debug.Log($"QA61 gesture {Time.frameCount} {e.type} {p} {from}->{grab61} distance={travel61:F2} inserted={parts61.inserted} turned={parts61.turned}");
        e.Use();
    }
    bool BenchControl61(float dt,bool escape){
        if(!AtBench61)return false;
        if(escape||!running&&(Input.GetKeyDown(KeyCode.Tab)||Input.GetKeyDown(KeyCode.I))){Exit61();return true;}
        if(!running){
            if(Input.GetKeyDown(KeyCode.R))ResetPuzzle61();
            if(Input.GetKeyDown(KeyCode.Space))DefaultView61();
            if(Input.GetKeyDown(KeyCode.H))Note61(Hint61(),5);
            PointerInput61(Window61(Input.mousePosition),false,false,false,false,Input.mouseScrollDelta.y,dt);
            if(!Application.isFocused){grab61=Grab61.None;hover61=Grab61.None;}
        }
        return true;
    }
    void OpenBag61(){
        if(WorkInHand19()||EntryActive38||ride>0&&ride<1)return;
        Inspect61(HasDrive61?View61.Drive:PairReady61?View61.Pair:LooseAxle61?View61.Axle:
            LooseGear61?View61.Gear:parts61.watch?View61.Watch:View61.Key);
    }
    string Hint61(){
        var s=parts61;
        if(view61==View61.Chest&&!s.box)return !s.pin?"Unter dem roten Kopf ist das Blech blank.":"Die beiden Riegel laufen in entgegengesetzte Richtungen.";
        if(view61==View61.Watch&&!s.lid)return !s.key?"Der Deckel braucht ein feines Werkzeug.":"Auf der Rückseite sitzt ein kleiner Zylinder.";
        if(view61==View61.Pair)return !s.aligned?"Am Rand der Bohrung ist eine Nut.":!s.joined?"Das kurze Ende muss durchs Lager.":"Der gerändelte Ring hält die Achse.";
        if(!s.key)return s.lit?"Die Hülse am Schaft hat Schleifspuren.":"Auf dem Schreibtisch in der Wache steht eine alte Lampe.";
        if(!s.watch)return "Auf dem Umschlag neben der Lampe liegt etwas Rundes.";
        if(!s.axle)return s.lid?"Welche der Laschen kann sich zuerst bewegen?":"Sieh dir das Gehäuse der Uhr von allen Seiten an.";
        if(!s.gear)return "In Vorrat 02 steht eine Werkzeugkiste zwischen den Verbandsachen.";
        if(!s.secured)return "Die beiden Fundstücke haben denselben Anschliff.";
        if(!s.inserted)return "Vorn am Schrank über den Bodenschienen fehlt ein Antrieb.";
        if(!s.turned)return "Die blanken Stellen am Rad liegen weit außen.";
        if(dimmed||powerStage<6)return "Das Relais braucht Strom. Der Hauptschalter sitzt im Gang.";
        return "Das Foto in der Wache zeigt den Schrank im Betrieb.";
    }
}
