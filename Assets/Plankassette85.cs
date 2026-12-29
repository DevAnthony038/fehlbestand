using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using P=UnityEngine.Vector2;

static partial class Werk61 {
    public static Transform Case85(out Transform cam,out Transform strap,out Transform lid,out Transform grab){
        var b=Part(null,"Plankassette");
        // A fitted oak cradle brings the face latches above the deep drawer recess.
        Plate(b,"Eicheneinsatz",new V(0,-.0425f,0),new V(.409f,.020f,.304f),Oak,.004f);
        foreach(int side in new[]{-1,1})
            Plate(b,"Kufe",new V(side*.163f,-.11075f,0),new V(.037f,.1165f,.281f),Oak,.004f);
        Plate(b,"Stahlblech",new V(0,-.027f,0),new V(.37f,.011f,.276f),Green);
        Plate(b,"Filz",new V(0,-.0205f,0),new V(.357f,.004f,.261f),Felt);
        for(int i=-1;i<=1;i+=2){
            Plate(b,"Seite",new V(.179f*i,0,0),new V(.012f,.058f,.27f),Green,.004f);
            Plate(b,"Wandung",new V(0,0,.131f*i),new V(.365f,.058f,.012f),Green,.004f);
            Rod(b,"Scharnier",new V(.11f*i,.035f,.137f),new V(.153f*i,.035f,.137f),.008f,Brass);
        }
        lid=Part(b,"Klappe",new V(0,.032f,.138f));
        Plate(lid,"Deckel",new V(0,.011f,-.139f),new V(.376f,.022f,.28f),Enamel,.008f);
        Plate(lid,"Namensfeld",new V(0,.023f,-.13f),new V(.21f,.004f,.068f),Brass,.005f);
        grab=Part(lid,"Lasche",new V(-.082f,.006f,-.286f));
        Plate(grab,"Fang",new V(0,-.024f,0),new V(.056f,.064f,.012f),Steel,.003f);
        Plate(grab,"Niederhalter",new V(0,-.022f,-.007f),new V(.048f,.023f,.002f),Black,.002f);
        for(int i=-1;i<=1;i+=2){
            Plate(lid,"Rippe",new V(.144f*i,.021f,-.138f),new V(.014f,.009f,.232f),Green,.004f);
            Screw(grab,.018f*i,0,-.007f,.004f);
        }
        Plate(b,"Führung",new V(.01f,-.007f,-.145f),new V(.118f,.033f,.014f),Black,.003f);
        strap=Part(b,"Riegel",new V(-.041f,-.007f,-.158f));
        Plate(strap,"Zunge",new V(.017f,0,0),new V(.147f,.013f,.009f),Brass,.001f);
        Plate(strap,"Daumen",new V(.006f,0,-.009f),new V(.034f,.027f,.01f),Gold,.003f);
        for(int i=0;i<5;i++)Plate(strap,"Riffel",new V(-.006f+.006f*i,0,-.015f),new V(.002f,.021f,.002f),Felt,.0004f);
        cam=Part(b,"Sicherung",new V(.107f,-.007f,-.153f));
        Disc(cam,"Drehkranz",V.zero,.031f,.029f,Brass);
        Plate(cam,"Sperrfinger",new V(-.034f,0,-.008f),new V(.063f,.02f,.012f),Steel,.004f);
        Plate(cam,"Flügel",new V(0,0,-.019f),new V(.055f,.012f,.01f),Gold,.003f);
        Screw(cam,0,0,-.025f,.006f);
        return b;
    }
    public static Transform Key85(){
        var t=Part(null,"Dienstschlüssel");
        Disc(t,"Bogen",new V(0,.052f,0),.028f,.01f,Brass,Q.identity,.017f);
        Rod(t,"Halm",new V(0,.03f,0),new V(0,-.079f,0),.006f,Brass);
        for(int i=-1;i<=1;i+=2){
            Disc(t,"Bund",new V(0,i*.021f,0),.011f,.007f,Gold,Q.Euler(90,0,0));
            Plate(t,"Bart",new V(.009f,-.062f+.009f*i,0),new V(.024f,.012f,.008f),Brass,.002f);
        }
        return t;
    }
    public static Transform Order85(){
        var t=Part(null,"Freigabevermerk");
        Plate(t,"Blatt",V.zero,new V(.235f,.251f,.001f),Ink,.002f);
        for(int i=-1;i<=1;i+=2){
            Plate(t,"Satzlinie",new V(0,.061f*i,-.00061f),new V(.21f,.0008f,.00015f),Felt,.0001f);
            Disc(t,"Lochung",new V(-.11f,.047f*i,-.00061f),.003f,.00016f,Felt);
        }
        Disc(t,"Dienstsiegel",new V(.074f,-.033f,-.00072f),.022f,.00012f,Red,Q.identity,.0206f);
        return t;
    }
    public static Transform Pull85(Transform drawer){
        var brass=Part(drawer,"Archivzug",new V(0,.033f,-.07f));
        Plate(brass,"Schild",V.zero,new V(.35f,.104f,.014f),Brass,.009f);
        Plate(brass,"Einlage",new V(0,0,-.009f),new V(.327f,.079f,.005f),Ink,.004f);
        for(int i=-1;i<=1;i+=2){
            Screw(brass,.155f*i,0,-.013f,.006f);
            Rod(brass,"Stütze",new V(i*.089f,-.081f,.026f),new V(i*.089f,-.081f,-.073f),.011f,Brass);
        }
        Rod(brass,"Griff",new V(-.089f,-.081f,-.073f),new V(.089f,-.081f,-.073f),.015f,Brass);
        return brass;
    }
}

public partial class Survey {
    Transform case85,cam85,strap85,lid85,grab85,board85,original85,decoy85,chart85,seal85,order85;
    bool tilt85;
    float opening96;
    static readonly V rest85=new(0,-.014f,-.00703f), slotA85=new(-.365f,-.014f,-.00667f), slotB85=new(.365f,-.014f,-.00667f);
    static readonly V catch85=new(-.041f,-.007f,-.158f);
    bool Dossier85=>records22>=3;
    bool Evidence85=>records22==7;
    void Install85(){
        var drawer=drawers24[4];
        foreach(Transform t in drawer)if(t.name=="Schubfachinhalt"||t.name=="Sperrwerk26"||t.name.StartsWith("Schrift · Kopfzahl"))t.gameObject.SetActive(false);
        var ink=new Color(.112f,.076f,.045f);
        Stamp78(Werk61.Pull85(drawer),"PLANARCHIV     /     43",new V(0,0,-.012f),.00304f,ink);
        case85=Werk61.Case85(out cam85,out strap85,out lid85,out grab85);
        case85.SetParent(drawer,false);case85.position=new V(24.7f,5.684f,38.723f);
        Stamp78(lid85,"B 17   /   43",new V(0,.0255f,-.13f),.00251f,ink,FaceUp61);
        Werk61.Pick(case85,"Kassette85",V.zero,new V(.392f,.109f,.291f));
        Install108();
        original85=Plan83(true,false);decoy85=Plan83(false,false);chart85=Plan83(false,true);
        seal85=Werk61.Key85();
        order85=Werk61.Order85();
        var red=new Color(.412f,.112f,.064f);
        Stamp78(order85,"Bau 17    ·    21. IV. 1945",new V(0,.099f,-.001f),.00172f,ink);
        Stamp78(order85,"Freigabe zur Stilllegung",new V(0,.077f,-.001f),.0019f,ink);
        Stamp78(order85,"Materialakte im Ostlager belassen.\nPlan II dem Spähtrupp zuspielen.\nHofstiege endgültig verschließen.",new V(.002f,.03f,-.001f),.00146f,ink);
        Stamp78(order85,"Zurückgebliebene Personen     0",new V(0,-.006f,-.001f),.00172f,ink);
        Werk61.Pen85(order85,"K. Mertens",new V(-.031f,-.046f,-.001f),.111f,4,false);
        Stamp78(order85,"B 17",new V(.074f,-.033f,-.001f),.00132f,red,Q.Euler(0,0,-9));
        Werk61.Pen85(order85,"Den Amerikaner",new V(-.007f,-.091f,-.001f),.159f,3,true);
        Werk61.Pen85(order85,"nicht eintragen.",new V(.008f,-.114f,-.001f),.164f,3,true);
    }
    void Reset85(){
        tilt85=false;
        if(Dossier85)parts61.archiveCam=parts61.archiveBolt=parts61.archiveLid=true;
        Fit85();
    }
    void Fit85(){
        bool table=view61==View61.Compare;
        bool box=view61==View61.Archive;
        if(!table)match108=0;
        if(table){
            Seat61(original85,board85,slotA85,Q.identity);
            Seat61(decoy85,board85,slotB85,Q.identity);
            original85.localScale=decoy85.localScale=new V(1,1,.4f);
        }else{
            Seat61(original85,case85,new V(-.024f,-.0178f,.016f),Q.Euler(90,0,180));
            Seat61(decoy85,case85,new V(-.042f,-.0163f,-.017f),FaceUp61);
        }
        original85.gameObject.SetActive(table||!Dossier85);
        decoy85.gameObject.SetActive(table||!Dossier85);
        if(display61!=chart85){
            Seat61(chart85,board85,rest85,Q.identity);
            chart85.gameObject.SetActive(table&&offered92==View61.Chart);
        }
        if(display61!=seal85&&!sealed86){
            Seat61(seal85,case85,new V(.114f,-.008f,-.007f),Q.Euler(90,0,-13));
            seal85.gameObject.SetActive(!Dossier85);
        }
        order85.gameObject.SetActive(display61==order85);
        if(!box)tilt85=false;
    }
    void Move85(float dt){
        var s=parts61;
        Move108(dt);
        if(view61==View61.Compare)return;
        bool box=view61==View61.Archive;
        cam85.localRotation=Q.Euler(0,0,-90*Amount61(Grab61.Guard,s.archiveCam));
        strap85.localPosition=catch85+V.right*(.078f*Amount61(Grab61.Strap,s.archiveBolt));
        lid85.localRotation=Q.Euler(box?96*Amount61(Grab61.CaseLid,s.archiveLid):0,0,0);
        if(!box){tilt85=false;opening96=s.archiveLid?1:0;}
        if(tilt85){
            opening96=Mathf.MoveTowards(opening96,1,dt*2.36f);
            angle61=Q.Euler(Mathf.Lerp(-58,-65,opening96),6,0);
            if(opening96==1)tilt85=false;
            Pose61();
        }
    }
    Grab61 Pick85(P p){
        bool Over(Transform t,float r)=>P.Distance(p,Project61(t.position))<r;
        if(view61==View61.Compare)return offered92==View61.Chart&&match108<=0&&Over(chart85,Mathf.Clamp(Radius61(chart85,.088f),78,208))?Grab61.Overlay:Grab61.None;
        var s=parts61;
        if(s.archiveLid)return !Dossier85&&(Over(decoy85,131)||Over(original85,137)||Over(seal85,84))?Grab61.Dossier:Grab61.None;
        if(!s.archiveCam&&Over(cam85,69))return Grab61.Guard;
        if(!s.archiveBolt&&Over(strap85,57))return Grab61.Strap;
        if(Over(grab85,70)||P.Distance(Local61(lid85,new V(0,.025f,-.136f)),p)<141)return Grab61.CaseLid;
        return Grab61.None;
    }
    float Slide85(P p){
        V Hit(P pos){
            var ray=cam.ScreenPointToRay((pos-new P(640,360))*UIScale61+new P(Screen.width*.5f,Screen.height*.5f));
            var plane=new Plane(board85.forward,board85.TransformPoint(rest85));
            return plane.Raycast(ray,out float f)?board85.InverseTransformPoint(ray.GetPoint(f)):V.zero;
        }
        var v=rest85+Hit(p)-Hit(mouseStart61);
        chart85.localPosition=new V(Mathf.Clamp(v.x,-.383f,.383f),Mathf.Clamp(v.y,-.148f,.148f),-.010f);
        return V.Distance(chart85.localPosition,slotB85)<.048f?1:0;
    }
    void Compare85(){
        if(V.Distance(chart85.localPosition,slotB85)>=.048f){
            if(V.Distance(chart85.localPosition,slotA85)<.048f)Note61("Auf meinem Blatt fehlt der Ostflügel.");
            else Note61("Die Kanten liegen nicht übereinander.");
            Sfx61("Blatt");match108=-.19f;return;
        }
        match108=.46f;Sfx61("Blatt");
    }
    void FinishCompare108(){
        records22=7;Sfx61("Marke");RequestStand();Inspect61(View61.Order);
        Note61("Der gleiche Druckfehler. Meine Karte war der Köder.",4.6f);
    }
    void Recover85(){
        records22=3;count22=12;Sfx61("Griff");RequestStand();
        Exit61();Say("Zwei Pläne. Dieselbe Nummer. Und ein Dienstschlüssel.",4.2f);
    }
}
