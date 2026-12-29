using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using P=UnityEngine.Vector2;

static partial class Werk61 {
    public static Transform Ticket81(){
        var t=Part(null,"Fahrmarke · U 1");
        Plate(t,"Neusilber",V.zero,new V(.208f,.087f,.006f),Steel,.011f);
        Plate(t,"Streifen",new V(0,-.016f,-.0034f),new V(.202f,.034f,.002f),Black,.003f);
        for(int i=0;i<4;i++){
            var at=new V((i-1.5f)*.049f,-.016f,-.005f);
            if(i==1)Plate(t,"Rücklauf",at,new V(.027f,.005f,.003f),Ink,.001f);
            else{
                Disc(t,"Lochrand",at,.014f,.003f,Brass,Q.identity,.009f);
                Disc(t,"Durchlochung",at,.009f,.004f,Red);
            }
        }
        return t;
    }
    public static Transform Guide81(Transform panel){
        var t=Part(panel,"Markenleser",new V(-.413f,.416f,-.034f));
        Plate(t,"Kasten",new V(0,0,.069f),new V(.288f,.118f,.117f),Green,.01f);
        foreach(int i in new[]{-1,1}){
            Plate(t,"Führung",new V(.111f*i,0,.004f),new V(.017f,.108f,.027f),Brass,.005f);
            Screw(t,.133f*i,0,.01f,.009f);
        }
        Plate(t,"Sitz",new V(0,0,.007f),new V(.206f,.085f,.006f),Black,.006f);
        return t;
    }
    public static Transform Hood81(){
        var t=Part(null,"Ladenführung");
        Plate(t,"Deckbrett",new V(0,.151f,0),new V(.564f,.034f,.845f),Felt);
        Plate(t,"Boden",new V(0,-.151f,0),new V(.564f,.034f,.845f),Felt);
        foreach(int i in new[]{-1,1})Plate(t,"Stütze",new V(.27f*i,0,0),new V(.026f,.27f,.842f),Felt);
        return t;
    }
}

public partial class Survey {
    Transform ticket81,bill81,reading81,panel81,hood81;
    int selected81,blade81;
    bool focus81;
    readonly V ticketStart81=new(-.412f,-.474f,-.181f),tagSeat81=new(0,.047f,.035f),tagStart81=new(.006f,-.216f,.104f);
    readonly V trayHandle81=new(0,-.062f,.075f);
    bool HasTicket81=>parts61.fare&&!parts61.stamped;
    void Install81(){
        ticket81=Werk61.Ticket81();
        var ink=new Color(.114f,.084f,.054f);
        Stamp78(ticket81,"A     B     C     D",new V(0,.018f,-.0033f),.00315f,ink);
        bill81=Werk61.Slip80();
        Stamp78(bill81,"MATERIALAUSGABE",new V(.009f,.044f,-.0008f),.00149f,ink);
        Stamp78(bill81,"B 17     /     18. IV. 45\nDecken   11 ausgebucht\nIstbestand   12",new V(.006f,.001f,-.0008f),.00146f,ink);
        Werk61.Pen85(bill81,"eine Kiste ohne Marke",new V(.008f,-.048f,-.001f),.134f,4,true);
        var desk=tripH.parent;
        panel81=Werk61.Part(null,"Transportstelle",new V(19.414f,-1.44f,6.35f),Q.Euler(0,180,0));
        var pivot=Werk61.Part(null,"Hebelachse",desk.position,desk.rotation);
        pivot.localScale=desk.lossyScale;pivot.SetParent(panel81,true);tripH.SetParent(pivot,true);
        loadNeedle26.parent.SetParent(panel81,true);
        tagsI[0].parent.SetParent(panel81,true);
        reading81=Werk61.Guide81(panel81);
        hood81=Werk61.Hood81();hood81.gameObject.SetActive(false);
    }
    void Reset81(){
        if(unlockedH)parts61.fare=parts61.report=true;
        if(releasedH)parts61.stamped=true;
        focus81=false;
    }
    void Fit81(){
        var s=parts61;
        bool store=view61==View61.Store;
        hood81.gameObject.SetActive(false);
        if(store){
            Seat61(tag78,display61,s.match?tagSeat81:tagStart81,Q.Euler(0,180,0));
            tag78.gameObject.SetActive(s.tag&&(offered92==View61.Tag||s.match));
        }
        if(display61!=ticket81){
            if(s.stamped||view61==View61.Transport&&HasTicket81)Seat61(ticket81,panel81,s.stamped?reading81.localPosition:ticketStart81,Q.identity);
            else Seat61(ticket81,bins19[2],new V(.111f,-.098f,-.186f),Q.Euler(90,0,180));
            ticket81.gameObject.SetActive(s.stamped||view61==View61.Transport&&HasTicket81&&offered92==View61.Fare||!s.fare);
        }
        if(display61!=bill81){
            Seat61(bill81,bins19[2],new V(-.101f,-.098f,-.174f),Q.Euler(90,0,180));
            bill81.gameObject.SetActive(!s.report);
        }
        Move81(0);
    }
    void Move81(float dt){
        var s=parts61;
        if(view61==View61.Store){
            float pushed=Amount61(Grab61.Match,s.match);
            tag78.localPosition=V.Lerp(tagStart81,tagSeat81,pushed);
            float ext=Amount61(Grab61.Draw,s.tray);
            display61.localPosition=home61+pose61*V.forward*(.327f*ext*scale61.z);
            if(focus81){
                if(grab61==Grab61.Spin)focus81=false;
                else{
                    angle61=Q.RotateTowards(angle61,Q.Euler(72,180,0),dt*95);
                    Pose61();
                }
            }
        }
        if(view61!=View61.Transport)return;
        if(HasTicket81)ticket81.localPosition=V.Lerp(ticketStart81,reading81.localPosition,Amount61(Grab61.Scan,false));
        PoseTransport26(dt);
    }
    Grab61 Pick81(P mouse){
        bool Near(Transform t,V p,float radius)=>P.Distance(mouse,Local61(t,p))<=radius;
        var s=parts61;
        if(view61==View61.Store){
            if(s.tray){
                if(!s.fare&&Near(ticket81,V.zero,88))return Grab61.Fare;
                if(!s.report&&Near(bill81,V.zero,88))return Grab61.Report;
            }
            if(offered92==View61.Tag&&!s.match&&Near(tag78,V.zero,72))return Grab61.Match;
            if(!s.tray&&Near(display61,trayHandle81,90))return Grab61.Draw;
        }else if(!releasedH){
            if(offered92==View61.Fare&&HasTicket81&&Near(ticket81,V.zero,75))return Grab61.Scan;
            if(Near(tripH,V.forward*.07f,94))return Grab61.Trip;
            for(int i=0;i<4;i++){
                var at=Local61(tagsI[i],V.zero)-mouse;
                if(Mathf.Abs(at.x)>44||Mathf.Abs(at.y)>86)continue;
                blade81=i;return Grab61.Flip;
            }
        }
        return Grab61.None;
    }
    void Front81(){
        focus81=false;
        if(view61==View61.Store)parts61.match=parts61.tray=false;
        if(view61==View61.Transport)PoseTransport26(1);
    }
    void Collect81(bool fare){
        var s=parts61;
        if(fare)s.fare=true;else s.report=true;
        Sfx61(fare?"Marke":"Blatt");
        if(s.fare&&s.report){
            unlockedH=true;Exit61();
            activeBin19=2;handover19=.37f;
            Sound(12,bins19[2].position);
        }else Fit81();
        RequestStand();
    }
    void ResetMachine81(){
        if(view61==View61.Store){parts61.match=parts61.tray=false;focus81=false;}
        if(view61!=View61.Transport||releasedH)return;
        parts61.stamped=false;carriers=0;SeatTransport26();
    }
    void Trip81(){
        if(carriers!=13){Sfx61("Anschlag");Note61("Das Lastwerk fällt zurück.");return;}
        Reconcile();PoseTransport26(1);Exit61();RequestStand();
    }
}