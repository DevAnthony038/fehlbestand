using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using P=UnityEngine.Vector2;

static partial class Werk61 {
    public static void File100(Transform drawer)=>Plate(drawer,"Mappe",new V(0,.133f,.18f),new V(.310f,.004f,.252f),Ink,.001f);
    public static Transform Pin83(){
        var t=Part(null,"Wartungsstift");
        Rod(t,"Zapfen",new V(0,.036f,0),new V(0,-.081f,0),.008f,Steel);
        Disc(t,"Öse",new V(0,.057f,0),.029f,.011f,Brass,Q.identity,.016f);
        for(int i=0;i<3;i++)Disc(t,"Bund",new V(0,.021f-.006f*i,0),.013f,.005f,i==1?Red:Brass,Q.Euler(90,0,0));
        Plate(t,"Nase",new V(.006f,-.068f,0),new V(.025f,.012f,.009f),Brass,.002f);
        return t;
    }
    public static Transform Map83(bool depot,bool field){
        var t=Part(null,field?"Marschskizze":"Lageplan");
        Plate(t,"Plan",V.zero,new V(.198f,.15f,.0012f),Ink,.001f);
        for(int i=-3;i<=3;i++)
            Plate(t,"Falz",new V(i*.026f,0,-.00065f),new V(.00034f,.148f,.00009f),Felt,.00005f);
        void Stroke(float x,float y,float w,float h,int mat=Rag)=>Plate(t,"Druck",new V(x,y,-.0008f),new V(w,h,.0002f),mat,.00006f);
        void Outline(float x,float y,float w,float h){
            for(int i=-1;i<=1;i+=2){
                Stroke(x+i*w*.5f,y,.0016f,h);Stroke(x,y+i*h*.5f,w,.0016f);
            }
        }
        Outline(-.055f,-.005f,.04f,.064f);Outline(-.012f,.008f,.046f,.038f);
        Outline(.028f,-.005f,.032f,.064f);Outline(-.012f,-.025f,.046f,.024f);
        if(depot){
            Outline(.066f,-.005f,.041f,.064f);
            for(int i=0;i<4;i++)Stroke(.066f,.015f-.012f*i,.03f,.003f,Red);
        }else{
            // Broken register cross and offset lower arm recur on the scout's copy.
            Stroke(.077f,.055f,.025f,.002f,Red);Stroke(.077f,.061f,.002f,.013f,Red);
            Stroke(.081f,.047f,.002f,.009f,Red);
        }
        Disc(t,"Eintrag",new V(-.055f,.006f,-.00093f),.011f,.00023f,Red,Q.identity,.0095f);
        Stroke(-.055f,-.008f,.002f,.01f,Red);
        if(field)Plate(t,"Eselsohr",new V(-.087f,-.064f,-.00079f),new V(.011f,.011f,.0002f),Felt,.002f,Q.Euler(0,0,45));
        return t;
    }
}
public partial class Survey {
    Transform index83,drawer83,plan83,pin83;
    Transform[] rollers100;
    float look83,return100;
    void Roll100(){
        var q=Q.AngleAxis(-fileRack.position.x/.051f*Mathf.Rad2Deg,V.forward);
        foreach(var t in rollers100)t.localRotation=q;
    }
    static readonly V pull83=new(0,-.112f,-.120f);
    bool tilt83;
    Transform Plan83(bool depot,bool field){
        var t=Werk61.Map83(depot,field);
        var ink=new Color(.124f,.088f,.051f);
        Stamp78(t,"B 17   /   43",new V(-.017f,.052f,-.00128f),.0024f,ink);
        Stamp78(t,"13",new V(-.055f,.006f,-.0013f),.00125f,ink);
        Stamp78(t,field?"RECON   ·   APR 45":depot?"Materiallager   —   Ost":"Ausfertigung II",new V(.004f,-.055f,-.0013f),.00168f,depot?new Color(.38f,.1f,.047f):ink);
        return t;
    }
    void Install83(){
        var frame=fileRack.Find("Bezirk73-Wagen");
        rollers100=System.Array.FindAll(frame.GetComponentsInChildren<Transform>(),t=>t.name=="Bezirk73-Rolle");
        drawer83=frame.Find("Bezirk73-Fach13");
        index83=Werk61.Part(frame,"Auszug 13",drawer83.localPosition);
        drawer83.SetParent(index83,true);
        // A manila file on top of the folded records supports the rolled plan and pin.
        Werk61.File100(drawer83);
        plan83=Plan83(true,false);pin83=Werk61.Pin83();
    }
    void Reset83(){
        tilt83=false;return100=0;Roll100();
        if(filing)parts61.indexOpen=parts61.map=parts61.peg=true;
    }
    void Fit83(){
        Position100();
        if(display61!=plan83){
            Seat61(plan83,drawer83,new V(-.043f,.136f,.158f),Q.Euler(90,0,3));
            plan83.gameObject.SetActive(!parts61.map);
        }
        if(display61!=pin83){
            Seat61(pin83,drawer83,new V(.104f,.146f,.16f),Q.Euler(90,0,-5));
            pin83.gameObject.SetActive(!parts61.peg);
        }
    }
    void Position100(){
        float extent=filing?Ease24(return100,0,.43f):Amount61(Grab61.Index,parts61.indexOpen);
        drawer83.localPosition=V.back*(.336f*extent);
    }
    void Move83(float dt){
        bool bench=view61==View61.Index;
        Position100();
        if(!bench||grab61==Grab61.Spin)tilt83=false;
        if(tilt83){
            look83=Mathf.MoveTowards(look83,1,dt*1.89f);
            angle61=Q.Euler(Mathf.Lerp(-10,-70,Ease24(look83,0,1)),0,0);
            Pose61();
        }
    }
    Grab61 Pick83(P mouse){
        if(!parts61.indexOpen)return P.Distance(Local61(drawer83,pull83),mouse)<99?Grab61.Index:Grab61.None;
        if(!parts61.peg&&P.Distance(Project61(pin83.position),mouse)<62)return Grab61.Peg;
        if(!parts61.map&&P.Distance(Project61(plan83.position),mouse)<99)return Grab61.Map;
        return Grab61.None;
    }
    void Collect83(bool plan){
        if(plan)parts61.map=true;else parts61.peg=true;
        Note61(plan?"Lageplan eingesteckt.":"Wartungsstift eingesteckt.");
        Sfx61(plan?"Blatt":"Griff");Fit61();RequestStand();
        if(!parts61.map||!parts61.peg)return;
        // Only let the rack move after the real drawer has returned to its rails.
        return100=.43f;filing=true;Exit61();Foley26("Klinke",index83.position,.55f);
        Say("Hinter dem Fach läuft eine Schiene.");
    }
}