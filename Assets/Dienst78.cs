using UnityEngine;
using V=UnityEngine.Vector3;
using P=UnityEngine.Vector2;
using Q=UnityEngine.Quaternion;

public partial class Survey {
    const int TestLoad78=15;
    Transform issue78,tag78,lever78,board78,socket78,tray95,label95,catch95,pull95;
    readonly V leverStart78=new(.016f,-.46f,-.187f),leverRest95=new(0,.085f,.086f),latch95=new(-.184f,.069f,-.022f);
    float tilt95;
    int activeKnife78;
    bool GridReady78=>parts61.loaded&&parts61.serviceFit&&parts61.circuits==TestLoad78;
    bool HasLever78=>found24&&!parts61.serviceFit;
    TextMesh Stamp78(Transform parent,string label,V at,float size,Color colour,Q turn=default){
        var ink=Werk61.Part(parent,"Stempel",at,turn).gameObject.AddComponent<TextMesh>();
        ink.font=printFace;ink.fontSize=96;ink.characterSize=size;ink.anchor=TextAnchor.MiddleCenter;
        ink.alignment=TextAlignment.Center;ink.color=colour;ink.text=label;
        ink.GetComponent<Renderer>().sharedMaterial=stencil;
        return ink;
    }
    void Install78(){
        var dark=new Color(.104f,.068f,.032f);
        tag78=Werk61.Tag78();
        Stamp78(tag78,"07  /  L",new V(.008f,.008f,-.0032f),.00253f,dark);
        Stamp78(tag78,"AUSGABE",new V(.008f,-.013f,-.0032f),.00137f,dark);
        Stamp78(tag78,"Decken  ·  07/L",new V(.007f,0,.003f),.00134f,dark,Q.Euler(0,180,0));
        var shelf=GameObject.Find("Waeschekammer24/Leinenregal24").transform;
        foreach(Transform piece in shelf){
            if(piece.name=="Leinenpaket24"&&V.Distance(piece.GetComponent<Renderer>().bounds.center,new V(-10.017f,.718f,21.348f))<.02f)
                piece.gameObject.SetActive(false);
        }
        issue78=GameObject.Find("Ausgabe 07-L").transform;
        tray95=issue78.Find("Ausgabe75-Lade");
        label95=tray95.Find("Ausgabe75-Schild");
        catch95=tray95.Find("Ausgabe75-Klinke");
        pull95=Werk61.Part(tray95,"Bügelmitte",new V(0,-.074f,-.065f));
        var hit=shelf.Find("Leinen37").GetComponent<BoxCollider>();
        hit.size=new V(.549f,.315f,.094f);
        hit.transform.position=issue78.position+V.back*.045f;
        Stamp78(label95,"07 / L",V.back*.0172f,.0034f,dark);
        board78=Werk61.Part(null,"Verteiler 06",.5f*(knives26[1].position+knives26[2].position)+V.up*.14f,Q.Euler(0,180,0));
        foreach(var unit in knives26)unit.parent.SetParent(board78,true);
        socket78=Werk61.Part(board78,"Lüftung · Lager",board78.InverseTransformPoint(knives26[1].position));
        var source=knives26[1];
        lever78=Werk61.Cast(null,"Schalthebel",V.zero,source.GetComponent<MeshFilter>().sharedMesh,source.GetComponent<MeshRenderer>().sharedMaterial);
        for(int i=0;i<4;i++){
            var p=board78.InverseTransformPoint(knives26[i].position);
            Stamp78(board78,new[]{"I","III","II","IV"}[i],p+new V(0,.344f,-.086f),.0082f,ivory);
        }
        foreach(var label in GameObject.Find("Schaltraum25/Sicherheit").GetComponentsInChildren<TextMesh>(true))
            if(label.text.Contains("Licht"))label.text="Erst Licht, dann Pumpen.\nVor dem Aufzug die Lüftung.\n\n18. IV.   Reuter";
    }
    static readonly int[] order95={0,2,1,3};
    int Next95(){
        foreach(int i in order95)if(!Energised26(i))return i;
        return -1;
    }
    string Switch95(){
        var s=parts61;
        int bit=1<<activeKnife78;
        if((s.circuits&bit)!=0){
            foreach(int i in order95){
                if(i==activeKnife78)break;
                bit|=1<<i;
            }
            s.circuits=bit&~(1<<activeKnife78);
            return "Last";
        }
        if(Next95()!=activeKnife78){
            Note61("Der Kontakt fällt wieder ab.",1.65f);
            return "Anschlag";
        }
        s.circuits|=bit;
        if(s.circuits!=TestLoad78)return "Last";
        s.loaded=true;
        Note61("Drüben fällt ein Riegel.",1.8f);
        return "Relais";
    }
    void Reset78(){
        var s=parts61;
        if(found24)s.tag=true;
        if(phase>=6||legacyLoad78||s.loaded){
            found24=s.tag=s.serviceFit=s.loaded=true;
            s.circuits=TestLoad78;
        }else{
            // Older, unordered boards can retain the longest already-valid prefix.
            int prefix=0;
            foreach(int i in order95){
                if(!Energised26(i)||i==1&&!s.serviceFit)break;
                prefix|=1<<i;
            }
            s.circuits=prefix;
            if(prefix==TestLoad78)s.loaded=true;
        }
        if(s.ticketIn){s.labelMoved95=s.loose95=true;s.ticketIn=false;}
        if(found24)s.labelMoved95=s.loose95=s.open95=true;
        tilt95=s.open95?1:0;
        legacyLoad78=false;
        PoseService26(1);
    }
    void Fit78(){
        var s=parts61;
        if(display61!=tag78){
            Seat61(tag78,stamp24,new V(.19f,.011f,0),Q.Euler(90,0,180));
            tag78.gameObject.SetActive(!s.tag&&hem24==2);
        }
        knives26[1].GetComponent<MeshRenderer>().enabled=s.serviceFit;
        if(display61!=lever78){
            if(view61==View61.Panel&&HasLever78)
                Seat61(lever78,board78,leverStart78,Q.Euler(0,180,0));
            else Seat61(lever78,tray95,leverRest95,Q.Euler(129.95164f,180,0));
            lever78.gameObject.SetActive(!found24||HasLever78&&view61==View61.Panel&&offered92==View61.Service);
        }
        Move78(0);
    }
    void Move78(float dt){
        var s=parts61;
        label95.localPosition=new V(-.158f+.158f*Amount61(Grab61.Label95,s.labelMoved95),.049f,-.033f);
        catch95.localPosition=latch95+V.down*(.047f*Amount61(Grab61.Catch95,s.loose95));
        tray95.localPosition=V.back*(.334f*Amount61(Grab61.Tray95,s.open95));
        if(view61==View61.Issue){
            tilt95=Mathf.MoveTowards(tilt95,s.open95?1:0,dt*2.1f);
            angle61=Q.Euler(Mathf.Lerp(-11,-64,tilt95),5*(1-tilt95),0);
            Pose61();
            if(!found24)lever78.localPosition=leverRest95+(V.up*.188f+V.back*.046f)*Amount61(Grab61.TakeLever,false);
        }
        if(view61==View61.Panel){
            if(HasLever78)lever78.localPosition=V.Lerp(leverStart78,socket78.localPosition,Amount61(Grab61.FitLever,false));
            PoseService26(dt);
        }
    }
    V Grip78=>Contact78;
    V Contact78=>new(0,-.154f,.129f);
    Grab61 Pick78(P p){
        bool Near(Transform t,V point,float r)=>P.Distance(p,Local61(t,point))<r;
        var s=parts61;
        if(view61==View61.Issue){
            if(s.open95)return !found24&&tilt95>.94f&&(Near(lever78,Grip78,112)||Near(lever78,V.zero,110))?Grab61.TakeLever:Grab61.None;
            if(!s.labelMoved95&&Near(label95,V.zero,95))return Grab61.Label95;
            if(s.labelMoved95&&!s.loose95&&Near(catch95,V.zero,52))return Grab61.Catch95;
            return Near(pull95,V.zero,102)?Grab61.Tray95:Grab61.None;
        }
        if(view61!=View61.Panel||GridReady78||V.Dot(board78.forward,cam.transform.forward)<.3f)return Grab61.None;
        if(offered92==View61.Service&&HasLever78&&(Near(lever78,Grip78,56)||Near(lever78,V.zero,49)))return Grab61.FitLever;
        for(int i=0;i<4;i++){
            if(i==1&&!s.serviceFit)continue;
            if(!Near(knives26[i],Contact78,60))continue;
            activeKnife78=i;return Grab61.Knife;
        }
        return Grab61.None;
    }
    float FitLever78(P p){
        var line=Local61(board78,socket78.localPosition+new V(0,-.165f,-.139f))-Local61(board78,leverStart78+new V(0,-.165f,-.139f));
        return P.Dot(p-mouseStart61,line)/Mathf.Max(1,line.sqrMagnitude);
    }
    void ResetPanel78(){
        var s=parts61;
        if(view61==View61.Issue&&!found24){s.labelMoved95=s.loose95=s.open95=false;tilt95=0;}
        if(view61!=View61.Panel||s.loaded)return;
        s.serviceFit=false;s.circuits=0;PoseService26(1);
    }
}
