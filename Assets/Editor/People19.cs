using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class Production19 {
 static void People(){
  var hero=game.cam.transform;
  foreach(var t in new[]{game.glove,game.support,game.otherHand,game.torchBody})if(t)t.gameObject.SetActive(false);
  var hand=Surface("Handwerk",0,"FFFFFF",wear:.72f);hand.SetFloat("_Hand",1);
  game.glove=Model(hero,"Griff25",V.zero,0,null,"Handwerk");
  game.otherHand=Model(game.transform,"BodenhandL",P(-.207f,.002f,.27f),-15,null,"Handwerk");
  game.support=Model(game.transform,"BodenhandR",P(.212f,.002f,.26f),11,null,"Handwerk");
  game.torchBody=Model(hero,"Stablicht",V.zero,0,null,"Handwerk");
  game.uvTool19=Model(null,"Filterlampe",P(6.418f,1.103f,3.86f),0,"Prueflampe","Handwerk");
  game.uvTool19.localRotation=Quaternion.Euler(-90,0,0);
  game.uvTool19.gameObject.AddComponent<BoxCollider>().size=P(.159f,.159f,.303f);
  foreach(var t in new[]{game.glove,game.support,game.otherHand,game.torchBody})t.gameObject.SetActive(false);
  var kit=Node("Arbeitszeug24",game.transform,V.zero);
  game.jacket24=Model(kit,"Arbeitsrock24",P(0,.859f,-.112f),0,null,"Handwerk");
  Model(game.jacket24,"Brusttaschen25",V.zero,0,null,"Handwerk");
  for(int j=0;j<2;j++){
    float x=(j==0?-1:1)*.111f;
    string side=j==0?" links":" rechts";
    var h=j==0?"L":"R";
    game.sleeve25[j]=Model(kit,"Aermel25"+h,P(x*1.83f,1.24f,-.218f),0,null,"Handwerk");
    game.cuff25[j]=Model(kit,"Manschette25"+h,P(x*2.18f,.936f,-.195f),0,null,"Handwerk");
    game.rest25[j]=Model(kit,"Ruhehand25"+h,P(x*2.23f,.69f,-.035f),0,null,"Handwerk");
    game.thighs24[j]=Model(kit,"Arbeitshose24",P(x,.859f,-.112f),0,"Hose"+side,"Handwerk");
    game.shins24[j]=Model(kit,"Hosenbein24",P(x,.451f,-.06f),0,"Bein"+side,"Handwerk");
    game.boots24[j]=Model(kit,"Schnuerschuh24",P(x,.106f,-.068f),0,"Schuh"+side,"Handwerk");
  }
  Kit24(kit);
  if(game.patrol)game.patrol.gameObject.SetActive(false);
  var t0=game.patrol=Node("Nachtwache24",null,V.zero);
  Model(t0,"Dienstrock24",V.zero);
  game.watchHead=Model(t0,"Schirm24",P(0,1.53f,-.022f));
  game.limbs=new Transform[10];
  for(int j=0;j<2;j++){
    float s=j==0?-1:1;
    string side=j==0?"L":"R";
    var a=game.limbs[j]=Model(t0,"Bein24"+side,P(.104f*s,.912f,0));
    var b=game.limbs[j+2]=Model(a,"Schaft24"+side,P(0,-.419f,0));
    game.limbs[j+4]=Model(b,"Stiefel24"+side,P(0,-.38f,0));
    var d=game.limbs[j+6]=Model(t0,"Oberarm24"+side,P(.208f*s,1.418f,0));
    game.limbs[j+8]=Model(d,"Unterarm24"+side,P(.027f*s,-.307f,.02f));
  }
  Mark(t0,"Abdruck",P(0,.006f,0),.82f,.655f);
  Kit24(t0);t0.gameObject.SetActive(false);
 }
}
