using UnityEngine;
using V=UnityEngine.Vector3;
using P=UnityEngine.Vector2;
using Q=UnityEngine.Quaternion;

public partial class Survey {
    float look80,nightDepth97,withdraw97;
    bool tilt80;
    Transform desk80,ruler80,slip80,track80,shoe80,tray97,night97,lock97;
    readonly Transform[] keys97=new Transform[3];
    readonly V start80=new(-.132f,0,-.139f), dock80=new(0,0,.105f);
    readonly V grip80=new(0,-.026f,-.036f);
    public Mesh[] wache103,band104;
    int picked97,lifting103=-1;
    float take103;
    const float rest103=.0612f, start103=.2112f;
    static V Hook103(int i)=>new V((i-1)*.118f,-.029f,-.072f);
    float bind101,bookSlide101;
    int refused101=-1;
    static readonly View61[] keyIds101={View61.Dietz,View61.NightKey,View61.Rehm};
    static readonly Q keyAxis101=Q.AngleAxis(-90,V.forward)*Q.AngleAxis(-90,V.right);
    bool OwnKey101(int i)=>i==1?parts61.night97:(parts61.otherKeys101&(1<<i))!=0;
    void LiftKey101(){
        if(lifting103>=0||OwnKey101(picked97))return;
        lifting103=picked97;take103=0;
        if(picked97==1)parts61.night97=true;
        else parts61.otherKeys101|=1<<picked97;
        Sfx61("Schluessel");RequestStand();
    }
    void WrongKey101(int i){
        refused101=i;bind101=.61f;
        Seat61(keys97[i],lock97,V.back*start103,keyAxis101);
        keys97[i].gameObject.SetActive(true);Sfx61("Anschlag",.41f);
    }
    void ReleaseWrong101(){
        if(refused101>=0)keys97[refused101].gameObject.SetActive(false);
        bind101=0;refused101=-1;
    }
    bool OwnRule80=>parts61.ruler&&!parts61.inTrack;
    void Install80(){
        foreach(var name in new[]{"Innenzug Meldebuch","Innenzug Ausgabe"}){
            var old=GameObject.Find(name);if(old)old.SetActive(false);
        }
        var root=GameObject.Find("Meldepult 19").transform;
        root.Find("Dienstverteiler").GetComponent<MeshRenderer>().enabled=false;
        foreach(var pull in posts19)pull.gameObject.SetActive(false);
        foreach(var print in root.GetComponentsInChildren<TextMesh>()){
            if(print.text is "Wache" or "Lazarett" or "Küche")print.gameObject.SetActive(false);
            if(print.text.Contains("Nachtschicht"))print.text="Nacht   ·   Roth";
        }
        desk80=Werk61.NightDesk97(root.Find("Schreibpult"),wache103,werk80,out tray97,out lock97);
        foreach(var hit in GameObject.Find("Meldestelle").GetComponentsInChildren<BoxCollider>()){
            if(!hit.name.StartsWith("Posten"))continue;
            hit.enabled=false;
        }
        Werk61.Pick(tray97,"Posten1",new V(0,.013f,-.070f),new V(.634f,.179f,.126f));
        night97=Werk61.NightBoard97(keys97,wache103,werk80);
        Werk61.Pick(night97,"Nacht97",V.zero,new V(.406f,.391f,.138f));
        var ink=new Color(.135f,.11f,.072f);
        for(int i=0;i<3;i++)
            Stamp78(night97,new[]{"Dietz","Roth","Rehm"}[i],new V((i-1)*.118f,.067f,-.0241f),.00254f,new Color32(208,185,135,255));
        Stamp78(night97,"NACHTDIENST",new V(0,.120f,-.0229f),.0031f,new Color32(218,209,170,255));
        slip80=Werk61.Slip80();
        foreach(var r in bookPins19[2].GetComponentsInChildren<Renderer>(true))r.enabled=false;
        track80=Werk61.Slot97(shelfH,band104,werk80,out shoe80,out ruler80);
        var brown=new Color32(57,37,22,255);
        Stamp78(ruler80,"III",new V(0,.049f,-.10288f),.00345f,brown);
        Stamp78(ruler80,"U 1",new V(0,-.062f,-.10192f),.00247f,new Color32(206,171,115,255));
        Stamp78(shoe80,"III",new V(0,.024f,.00021f),.00345f,brown);
        Stamp78(slip80,"VERLADESCHEIN",new V(.006f,.046f,-.0008f),.00167f,ink);
        Stamp78(slip80,"18. IV.    /   Wagen 4\n12 Kisten      11 Marken\nDecken   ·   07 / L",new V(.006f,.001f,-.0008f),.00149f,ink);
        Stamp78(slip80,"eine ohne Quittung",new V(.01f,-.04f,-.0008f),.00156f,new Color(.41f,.128f,.064f),Q.Euler(0,0,3));
    }
    void Reset80(){
        var s=parts61;
        ReleaseWrong101();lifting103=-1;
        if(assigned&&!s.ruler){
            s.ruler=s.slip80=s.deskL=s.deskR=s.deskC=s.unfolded=true;
            s.track=s.inTrack=bookOpen19||lineLatched||unlockedH||releasedH;
        }
        if(s.deskC)s.night97=true;
        if(!s.night97)s.deskL=s.deskR=false;
        if(s.inTrack&&!s.track){s.inTrack=false;s.unfolded=true;}
        nightDepth97=s.deskL?1:0;withdraw97=s.deskR?1:0;
    }
    void Fit80(){
        var s=parts61;
        if(view61!=View61.Dispatch)ReleaseWrong101();
        if(view61!=View61.NightBoard)lifting103=-1;
        for(int i=0;i<3;i+=2){
            if(display61==keys97[i]||i==refused101)continue;
            Seat61(keys97[i],night97,Hook103(i),Q.identity);
            keys97[i].gameObject.SetActive(!OwnKey101(i));
        }
        if(display61!=keys97[1]){
            if(s.deskL)Seat61(keys97[1],lock97,V.back*rest103,keyAxis101);
            else Seat61(keys97[1],night97,Hook103(1),Q.identity);
            keys97[1].gameObject.SetActive(!s.night97||s.deskL&&(!s.deskR||withdraw97<1));
        }
        if(display61!=ruler80){
            if(s.inTrack||view61==View61.Track&&s.ruler)
                Seat61(ruler80,track80,s.inTrack?dock80:start80,Q.identity);
            else Seat61(ruler80,tray97,new V(-.112f,-.024f,.211f),Q.Euler(0,0,90));
            ruler80.gameObject.SetActive(!s.ruler||s.inTrack||view61==View61.Track&&offered92==View61.Rule);
        }
        if(display61!=slip80){
            Seat61(slip80,tray97,new V(.144f,-.0615f,.224f),Q.Euler(90,0,0));
            slip80.gameObject.SetActive(!s.slip80);
        }
        Move80(0);
    }
    void Move80(float dt){
        var s=parts61;
        tray97.localPosition=V.back*(.329f*Amount61(Grab61.Middle,s.deskC));
        if(lifting103>=0){
            take103+=dt;
            var t=keys97[lifting103];
            t.localPosition=Hook103(lifting103)+V.up*(.016f*Ease24(take103,0,.097f))+V.back*(.080f*Ease24(take103,.097f,.312f));
            if(take103>=.312f){t.gameObject.SetActive(false);lifting103=-1;}
        }
        float resisted=0;
        if(refused101>=0){
            bind101=Mathf.Max(0,bind101-dt);
            var wrong=keys97[refused101];
            float blocked=Ease24(.61f-bind101,0,.16f)*Ease24(bind101,0,.22f);
            wrong.localPosition=V.back*Mathf.Lerp(start103,rest103,blocked);
            resisted=-5*Ease24(.61f-bind101,.16f,.24f)*Ease24(bind101,.22f,.36f);
            wrong.localRotation=keyAxis101;
            if(bind101==0)ReleaseWrong101();
        }
        if(!s.deskR)withdraw97=0;
        else if(view61!=View61.Dispatch)withdraw97=1;
        else withdraw97=Mathf.Min(1,withdraw97+dt*1.7f);
        float back=Ease24(withdraw97,.14f,.53f);
        lock97.localRotation=Q.AngleAxis(resisted-90*Amount61(Grab61.NightTurn,s.deskR)*(1-back),V.forward);
        if(s.deskL&&display61!=keys97[1]){
            // Turn back in the barrel, then draw the key straight out of the moving drawer.
            if(s.deskR&&withdraw97>=1)keys97[1].gameObject.SetActive(false);
            nightDepth97=Mathf.MoveTowards(nightDepth97,1,dt*3.5f);
            keys97[1].localPosition=V.back*(rest103+(start103-rest103)*(1-Ease24(nightDepth97,0,1)+Ease24(withdraw97,.54f,.92f)))+V.down*(.094f*Ease24(withdraw97,.86f,1));
            keys97[1].localRotation=keyAxis101;
        }
        if(view61!=View61.Track)bookSlide101=0;
        if(bookSlide101>0)bookSlide101=Mathf.Min(1,bookSlide101+dt*2.43f);
        float push=bookSlide101>0?.49f+.51f*bookSlide101:Amount61(Grab61.Dock,s.inTrack);
        float travel=.221f*Ease24(push,.49f,1);
        // The cover meets the leather pads at z=.089. The last 16 mm press the slide.
        shoe80.localPosition=V.forward*(.1915f+Mathf.Clamp(travel-.205f,0,.016f));
        if(view61==View61.Track&&s.ruler){
            ruler80.localPosition=V.Lerp(start80,new V(0,0,-.116f),Ease24(push,0,.49f))+V.forward*travel;
            if(bookSlide101==1){bookSlide101=0;Release80();}
        }
    }
    Grab61 Pick80(P mouse){
        bool Near(Transform t,V local,float radius)=>P.Distance(mouse,Local61(t,local))<=radius;
        var s=parts61;
        if(view61==View61.NightBoard){
            for(int i=0;i<3;i++)if(keys97[i].gameObject.activeInHierarchy&&Near(keys97[i],V.zero,71)){picked97=i;return Grab61.TakeNight;}
        }
        if(view61==View61.Dispatch){
            if(s.deskC){
                if(!s.ruler&&Near(ruler80,V.zero,138))return Grab61.TakeRule;
                if(!s.slip80&&Near(slip80,V.zero,111))return Grab61.TakeSlip;
            }else{
                if(s.deskL&&!s.deskR&&nightDepth97>=1&&Near(lock97,V.zero,51))return Grab61.NightTurn;
                if(Near(tray97,grip80,102))return Grab61.Middle;
            }
        }
        if(view61==View61.Track&&OwnRule80&&offered92==View61.Rule&&Near(ruler80,V.back*.084f,151))return Grab61.Dock;
        return Grab61.None;
    }
    void GetPaper80(bool form){
        var s=parts61;
        if(form)s.ruler=s.unfolded=true;else s.slip80=true;
        assigned=s.slip80&&s.ruler;
        Sfx61(form?"Griff":"Blatt");
        if(assigned)Inspect61(form?View61.Rule:View61.Slip);else Fit80();
        RequestStand();
    }
    void Release80(){
        parts61.track=parts61.inTrack=parts61.unfolded=true;Sfx61("Klinke");
        Exit61();pin19=2;pull19=0;latch19=false;
        RequestStand();
    }
    void ResetDesk80(){
        var s=parts61;
        if(view61==View61.Dispatch&&!s.deskC){s.deskL=s.deskR=false;nightDepth97=0;}
    }
}
