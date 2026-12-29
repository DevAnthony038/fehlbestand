using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;

static partial class Werk61 {
    public static Transform Spind76(){
        var t=Part(null,"Kastenschloss · Wäschedienst");
        Plate(t,"Gehäuse",new V(0,0,.007f),new V(1.42f,.796f,.078f),Black,.064f);
        Plate(t,"Lack",new V(0,0,-.025f),new V(1.386f,.771f,.04f),Green,.052f);
        foreach(int side in new[]{-1,1}){
            Screw(t,side*.623f,-.31f,-.048f,.031f);Screw(t,side*.623f,.31f,-.048f,.031f);
            Plate(t,"Falz",new V(.023f,-.074f+side*.102f,-.066f),new V(1.147f,.028f,.055f),Steel,.007f);
        }
        Plate(t,"Bahn",new V(-.13f,-.074f,-.048f),new V(.91f,.18f,.012f),Black,.009f);
        Score(t,new V(-.442f,-.075f,-.056f),.205f);
        var lockPart=Part(t,"Zylinder",new V(.354f,-.074f,-.064f));
        Disc(t,"Fassung",new V(.354f,-.074f,-.061f),.143f,.031f,Brass);
        Disc(lockPart,"Kern",new V(0,0,-.014f),.106f,.022f,Gold);
        Plate(lockPart,"Schlüsselloch",new V(.004f,0,-.026f),new V(.134f,.036f,.003f),Black,.006f);
        var key=Part(lockPart,"Bart");
        Rod(key,"Schaft",V.zero,V.back*.155f,.022f,Steel);
        Disc(key,"Reide",new V(.059f,0,-.158f),.087f,.026f,Brass,default,.052f);
        Plate(key,"Steg",new V(.024f,0,-.157f),new V(.078f,.043f,.032f),Brass,.008f);
        var bolt=Part(t,"Schubriegel");
        Plate(bolt,"Stahl",V.zero,new V(.761f,.154f,.052f),Steel,.01f);
        Plate(bolt,"Schlagkante",new V(.357f,0,-.024f),new V(.045f,.139f,.015f),Black,.005f);
        Plate(bolt,"Griff",new V(-.108f,0,-.05f),new V(.243f,.145f,.071f),Brass,.023f);
        for(int k=-4;k<=4;k++)Rod(bolt,"Riffel",new V(-.108f+k*.021f,-.054f,-.087f),new V(-.108f+k*.021f,.054f,-.087f),.0048f,Gold);
        Score(bolt,new V(.191f,-.042f,-.028f),.148f);
        // A short transverse tongue travels clear of the left end of the bolt.
        Plate(t,"Führung",new V(-.302f,.203f,-.056f),new V(.168f,.316f,.036f),Black,.031f);
        Score(t,new V(-.31f,.268f,-.077f),.163f,true);
        var latch=Part(t,"Sperrklinke");
        Plate(latch,"Zunge",new V(0,-.132f,0),new V(.093f,.338f,.045f),Brass,.016f);
        Disc(latch,"Knopf",V.back*.03f,.085f,.085f,Red);
        Disc(latch,"Kern",V.back*.077f,.052f,.015f,Brass);
        Screw(latch,0,0,-.09f,.029f);
        Plate(t,"Gegenhalter",new V(.557f,-.072f,-.099f),new V(.119f,.282f,.115f),Green,.014f);
        Screw(t,.557f,-.166f,-.159f);Screw(t,.557f,.022f,-.159f);
        return t;
    }
    public static void Haken76(){
        var root=Part(null,"Kurbelhalter · 07",new V(-6.85f,.928f,19),Q.Euler(0,-90,0));
        Plate(root,"Träger",V.zero,new V(.175f,.128f,.024f),Green,.014f);
        foreach(int x in new[]{-1,1})Screw(root,x*.062f,0,-.013f,.009f);
        Rod(root,"Dorn",V.zero,V.back*.166f,.019f,Steel);
        Disc(root,"Anschlag",V.back*.14f,.048f,.016f,Brass);
    }
    public static Transform Flansch76(){
        var body=Part(null,"Walzenlager");
        Disc(body,"Guss",V.forward*.088f,.284f,.142f,Green);
        Disc(body,"Messingring",V.zero,.227f,.049f,Brass,default,.142f);
        Disc(body,"Nabe",V.back*.008f,.132f,.079f,Black);
        Plate(body,"Mitnehmer",V.back*.094f,new V(.102f,.102f,.17f),Steel,.004f);
        for(int k=0;k<6;k++){
            float a=k*Mathf.PI/3;Screw(body,.185f*Mathf.Cos(a),.185f*Mathf.Sin(a),-.026f,.022f);
        }
        return body;
    }
}