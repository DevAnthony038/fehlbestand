using UnityEngine;
using P=UnityEngine.Vector2;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;

public partial class Survey {
    readonly Texture2D[] icons61=new Texture2D[System.Enum.GetValues(typeof(View61)).Length];
    readonly View61[] bag61=new View61[System.Enum.GetValues(typeof(View61)).Length];
    int Slots61(){
        int n=0;
        if(Evidence85)bag61[n++]=View61.Order;
        if(Dossier85)bag61[n++]=View61.Seal;
        if(parts61.map)bag61[n++]=View61.Map;
        if(parts61.peg)bag61[n++]=View61.Peg;
        if(HasTicket81)bag61[n++]=View61.Fare;
        if(parts61.report)bag61[n++]=View61.Report;
        for(int i=0;i<3;i++)if(OwnKey101(i)&&i!=refused101&&i!=lifting103&&(i!=1||!parts61.deskL||parts61.deskR&&withdraw97>=1))bag61[n++]=keyIds101[i];
        if(OwnRule80)bag61[n++]=View61.Rule;
        if(parts61.slip80)bag61[n++]=View61.Slip;
        if(HasLever78)bag61[n++]=View61.Service;
        if(parts61.tag)bag61[n++]=View61.Tag;
        if(CarryWheel76)bag61[n++]=View61.Crank;
        if(bedToken19&&!parts61.wardOpen&&!parts61.wardKey)bag61[n++]=View61.Ward;
        if(parts61.watch)bag61[n++]=View61.Watch;
        if(parts61.key&&phase<6)bag61[n++]=View61.Key;
        if(LooseGear61)bag61[n++]=View61.Gear;
        if(LooseAxle61)bag61[n++]=View61.Axle;
        if(HasDrive61)bag61[n++]=View61.Drive;
        if(view61!=View61.Compare||offered92!=View61.Chart)bag61[n++]=View61.Chart;
        return n;
    }
    void Icons61(){
        var view=new GameObject("Inventarabbild").AddComponent<Camera>();
        view.enabled=false;view.clearFlags=CameraClearFlags.SolidColor;
        view.backgroundColor=new Color(0,0,0,0);view.nearClipPlane=.1f;view.farClipPlane=4;
        view.orthographic=true;
        var rt=RenderTexture.GetTemporary(144,144,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var old=RenderTexture.active;
        var point=Studio61+V.right*23;
        view.transform.position=point+V.back*2;
        void Make(Transform model,View61 id,Q rotation,float width){
            model.SetPositionAndRotation(point,rotation);view.orthographicSize=width;
            view.Render();RenderTexture.active=rt;
            var icon=new Texture2D(144,144,TextureFormat.RGBA32,true);
            icon.ReadPixels(new Rect(0,0,144,144),0,0);icon.Apply(true,true);icons61[(int)id]=icon;
            model.gameObject.SetActive(false);Destroy(model.gameObject);
        }
        try{
            view.targetTexture=rt;
            Make(Instantiate(chart85),View61.Chart,Q.Euler(8,9,-8),.126f);
            Make(Instantiate(order85),View61.Order,Q.Euler(4,11,7),.166f);
            Make(Instantiate(seal85),View61.Seal,Q.Euler(9,10,34),.092f);
            Make(Instantiate(plan83),View61.Map,Q.Euler(8,9,4),.126f);
            Make(Instantiate(pin83),View61.Peg,Q.Euler(7,12,-35),.095f);
            Make(Instantiate(ticket81),View61.Fare,Q.Euler(7,12,9),.121f);
            Make(Instantiate(bill81),View61.Report,Q.Euler(-6,11,-7),.115f);
            Make(Instantiate(slip80),View61.Slip,Q.Euler(-7,13,-5),.113f);
            for(int i=0;i<3;i++)Make(Instantiate(keys97[i]),keyIds101[i],Q.Euler(9,3,-21),.091f);
            Make(Instantiate(ruler80),View61.Rule,Q.Euler(0,12,25),.192f);
            Make(Instantiate(tag78),View61.Tag,Q.Euler(-5,15,-8),.073f);
            var arm=Instantiate(lever78);
            arm.gameObject.SetActive(true);
            Make(arm,View61.Service,Q.Euler(17,161,-11),.245f);
            Make(Instantiate(crank24),View61.Crank,Q.Euler(-9,74,0),.286f);
            var spare=Instantiate(bedKey19);
            spare.gameObject.SetActive(true);
            Make(spare,View61.Ward,Q.Euler(0,0,-40),.113f);
            Make(Watch61.Create(null),View61.Watch,Q.Euler(0,-16,11),.772f);
            Make(Watch61.Key(null),View61.Key,Q.Euler(0,0,45)*Q.Euler(0,90,0),.315f);
            Make(Watch61.Gear(null),View61.Gear,Q.Euler(-7,-17,0),.449f);
            Make(Watch61.Axle(null),View61.Axle,Q.Euler(0,0,45)*Q.Euler(0,82,0),.384f);
            var pair=Watch61.Gear(null);Watch61.Axle(pair);Werk61.Fastener(pair).localPosition=V.back*.136f;
            Make(pair,View61.Drive,Q.Euler(19,-41,0),.495f);
        }finally{
            RenderTexture.active=old;view.targetTexture=null;RenderTexture.ReleaseTemporary(rt);Destroy(view.gameObject);
        }
    }
    Rect Slot61(int i){
        float advance=Mathf.Min(91,545f/Slots61());
        return new Rect(43,142+i*advance,87,advance-3);
    }
    static readonly Rect exit61=new Rect(1093,33,145,54),reset61=new Rect(1032,636,203,51);
    bool CanReset75()=>view61 switch{
        View61.Release=>key86||cover86,
        View61.Archive=>!Dossier85&&parts61.archiveCam,
        View61.Store=>parts61.match,
        View61.Transport=>!releasedH&&(parts61.stamped||carriers!=0),
        View61.Dispatch=>!parts61.deskC&&parts61.deskL,
        View61.Track=>parts61.inTrack&&!parts61.track,
        View61.Panel=>!parts61.loaded&&(parts61.serviceFit||parts61.circuits!=0),
        View61.Issue=>parts61.labelMoved95&&!found24,
        View61.Locker=>!parts61.wardOpen&&parts61.wardCatch,
        View61.Mangle=>parts61.crankFitted&&hem24!=2,
        View61.Lamp=>!parts61.key&&parts61.sleeve,
        View61.Watch=>!parts61.axle&&(keyIn61||parts61.slideA||parts61.slideB),
        View61.Chest=>!parts61.box&&(parts61.left||parts61.right||parts61.pin),
        View61.Pair=>!parts61.secured&&(parts61.aligned||parts61.joined),
        View61.Socket=>!parts61.turned&&parts61.inserted,
        _=>false
    };
    bool BagClick61(P mouse){
        var at=new P(mouse.x,720-mouse.y);
        if(exit61.Contains(at)){Back92();return true;}
        if(CanReset75()&&reset61.Contains(at)){ResetPuzzle61();return true;}
        for(int i=0;i<Slots61();i++){
            if(!Slot61(i).Contains(at))continue;
            Choose92(bag61[i],mouse);
            return true;
        }
        return false;
    }
    string Action61(Grab61 g)=>g switch{
        Grab61.WardCatch=>"Sperre schieben",Grab61.WardBolt=>"Riegel bewegen",
        Grab61.WardKey=>bedToken19?"Schlüssel ansetzen":"Schloss prüfen",Grab61.WardTurn=>"Schlüssel drehen",
        Grab61.Guard=>"Flügel drehen",Grab61.Strap=>"Riegel schieben",Grab61.CaseLid=>"Deckel anheben",
        Grab61.Dossier=>"Unterlagen und Schlüssel nehmen",Grab61.Overlay=>"Skizze auflegen",
        Grab61.SetKey=>"Dienstschlüssel einsetzen",Grab61.Authorize=>"Dienstschlüssel drehen",Grab61.Withdraw=>"Schlüssel zurücknehmen",
        Grab61.Flap=>"Kappe öffnen",Grab61.SetPin=>"Stift einsetzen",Grab61.Unbolt=>"Handrad drehen",Grab61.Seal=>"Endgültig verschließen",
        Grab61.Index=>"Fach ziehen",Grab61.Map=>"Lageplan nehmen",Grab61.Peg=>"Wartungsstift nehmen",
        Grab61.Match=>"Marke einsetzen",Grab61.Draw=>"Fach ziehen",Grab61.Fare=>"Fahrmarke nehmen",Grab61.Report=>"Meldung nehmen",
        Grab61.Scan=>"Marke einschieben",Grab61.Flip=>"Marke wenden",Grab61.Trip=>"Hebel ziehen",
        Grab61.TakeNight=>"Schlüssel abheben",Grab61.NightTurn=>"Schlüssel drehen",Grab61.Middle=>"Lade vorziehen",Grab61.TakeRule=>"Band nehmen",
        Grab61.TakeSlip=>"Verladeschein nehmen",Grab61.Dock=>"Band einschieben",
        Grab61.Label95=>"Schild schieben",Grab61.Catch95=>"Klinke senken",Grab61.Tray95=>"Lade ziehen",Grab61.TakeLever=>"Hebel herausheben",
        Grab61.FitLever=>"Hebel ansetzen",Grab61.Knife=>loads26[activeKnife78]+" schalten",
        Grab61.CrankFit=>"Kurbel einsetzen",Grab61.Roll=>"Kurbel drehen",
        Grab61.Switch=>parts61.lit?"Ausschalten":"Einschalten",Grab61.Sleeve=>"Hülse verschieben",
        Grab61.Key=>"Schlüssel nehmen",Grab61.Lock=>keyIn61?"Schlüssel drehen":parts61.key?"Schlüssel ansetzen":"Schloss untersuchen",
        Grab61.A or Grab61.B=>"Lasche verschieben",Grab61.Axle=>"Achse nehmen",
        Grab61.Pin=>"Stift bewegen",Grab61.Left or Grab61.Right=>"Riegel verschieben",Grab61.Lid=>LidOpen77?"Deckel senken":"Deckel anheben",
        Grab61.Gear=>"Messingrad nehmen",Grab61.UV=>"Prüflampe nehmen",Grab61.Align=>"Messingrad drehen",
        Grab61.Join=>"Achse einsetzen",Grab61.Secure=>"Sicherung festdrehen",Grab61.Insert=>"Antrieb einsetzen",
        Grab61.Turn=>parts61.inserted?"Antrieb drehen":"Welle prüfen",Grab61.Spin=>"Ansicht drehen",_=>""
    };
    string Guide61(){
        var s=parts61;
        var g=grab61==Grab61.None?hover61:grab61;
        if(view61==View61.Release&&armed86)return "Bunker endg\u00fcltig verriegeln?     Griff ganz nach unten ziehen";
        if(g==Grab61.Spin)return "";
        if(view61==View61.Socket){
            if(s.turned)return "Eingerastet";
            if(s.inserted&&depth61<1)return "";
            if(g==Grab61.Insert)return grab61==Grab61.Insert?
                (travel61>=.74f?"Loslassen":"Achse ziehen"):"Linke Maustaste halten   ·   Achse ziehen";
            if(g==Grab61.None&&HasDrive61&&offered92==View61.Drive)return "Nabe   ·   Links halten und ziehen";
            if(g==Grab61.None&&s.inserted)return "Zahnkranz   ·   Links halten und drehen";
        }
        if(g==Grab61.None)return "";
        if(g==Grab61.Lock&&keyIn61&&keyTime61<1)return "";
        bool drag=g is Grab61.SetKey or Grab61.Flap or Grab61.SetPin or Grab61.Seal or Grab61.Strap or Grab61.CaseLid or Grab61.Overlay or Grab61.Index or Grab61.Match or Grab61.Draw or Grab61.Scan or Grab61.Flip or Grab61.Trip or Grab61.Middle or Grab61.Dock
                      or Grab61.Label95 or Grab61.Catch95 or Grab61.Tray95 or Grab61.TakeLever or Grab61.FitLever or Grab61.Knife or Grab61.Lid or Grab61.Sleeve or Grab61.A or Grab61.B or Grab61.Pin or Grab61.Left or Grab61.Right
                      or Grab61.Join or Grab61.WardCatch or Grab61.WardBolt or Grab61.CrankFit||Rotates61(g)&&!(g==Grab61.Lock&&!keyIn61);
        string verb=Action61(g);
        if(verb==""||grab61!=Grab61.None)return verb;
        return (drag?"Links halten":"Linksklick")+"   ·   "+verb;
    }
    void BenchHud61(){
        var m=Event.current.mousePosition;
        var gold=new Color(.91f,.731f,.43f);
        Text(Name61(view61),48,37,27,ivory,false,false,750);
        Text("Zurück   Esc",1163,43,23,exit61.Contains(m)?Color.white:ivory,false,true,162);
        int n=Slots61();
        
        string info=noticeTime61>0?notice61:Guide61();
        for(int i=0;i<n;i++){
            var rect=Slot61(i);var v=bag61[i];
            bool hot=rect.Contains(m),on=v==view61||view61==View61.Pair&&(v==View61.Axle||v==View61.Gear);
            if(on)Text("·",rect.x-1,rect.y+21,29,gold,false,true,16);
            if(hot&&!on)info=Name61(v);
            if(v==parcel92)continue;
            float edge=Mathf.Min(74,rect.height-3);
            Tint19(new Rect(rect.center.x-edge*.5f,rect.y+2,edge,edge),icons61[(int)v],hot?Color.white:new Color(1,1,1,on?1:.86f));
        }
        if(parcel92!=View61.None)info="";
        if(info!=""){
            Text(info,641,662,19,Color.black,false,true,915);
            Text(info,640,661,19,ivory,false,true,915);
        }
        if(parcel92==View61.None&&info=="")
            Text(Fixed92?"L   Licht"+(acquired?"      F   Filter":""):"Rechts ziehen   ·   Mausrad",48,663,17,ivory,false,false,354);
        if(CanReset75())Text(view61==View61.Release&&armed86?"R   Abbrechen":"R   Zurücksetzen",1145,662,18,reset61.Contains(m)?Color.white:gold,false,true,191);
    }
    void PocketHud61(){
        if(EntryActive38||search19||comparing||ascending||wake<5)return;
        if(InBag61){
            int n=Slots61();
            var icon=icons61[(int)bag61[0]];
            Tint19(new Rect(38,33,54,54),icon,new Color(1,1,1,.92f));
            Text("Tab",65,87,17,ivory,false,true,72);
        }
        string action=Prompt61();
        if(action!=""){
            style.fontSize=21;
            float w=style.CalcSize(new GUIContent(action)).x+72;
            Text("E    "+action,641,402,21,Color.black,false,true,w);
            Text("E    "+action,640,401,21,ivory,false,true,w);
        }
    }
}
