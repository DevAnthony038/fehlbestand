using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class Production19 {
 // The front rail and control locations stay fixed. Size the rear of the oak carcass to the actual wall plane.
 static void WallDesk25(Transform root,Transform room,float wall){
  float extra=wall-.5685f,depth=1.153f+extra;
  var desk=Model(root,"Schreibpult",P(0,0,-.5845f*extra/1.153f));
  desk.localScale=P(1,1,depth/1.153f);
  foreach(var c in room.GetComponentsInChildren<Collider>())if(c.name=="Tisch")c.enabled=false;
  Hit(root,"Tisch",P(0,.477f,.56f-(wall+.56f)*.5f),P(2.4f,.954f,wall+.56f));
 }
 static void TestStation(){
  var room=Root("Fernsprechstelle");
  Trim(room,(r,p)=>p.x>17.15f&&p.x<21.8f&&p.z>=15.72f&&p.z<16.948f&&p.y<-.46f&&p.y>-3.01f);
  var t=Node("Ortsprüfung  ·  U 1",null,P(19.55f,-3,16.31f),180);
  WallDesk25(t,room,.638f);
  Model(t,"Ortspruefer",P(0,1.565f,-.481f));
  game.flap19=Model(t,"Meldeklappe",P(0,2.057f,-.395f));
  Sign(game.flap19,"ORTSPRÜFUNG     /     AMT GESPERRT",P(0,-.16f,.026f),180,.048f,1.162f);
  game.phoneCard19=Node("Prüfkarte",t,P(0,1.895f,-.411f));
  Hit(game.phoneCard19,"Melder",V.zero,P(1.412f,.263f,.018f));
  Sign(game.phoneCard19,"Nur das Fach mit dem Fehlbestand ziehen.",P(0,.044f,.004f),180,.046f,1.28f,"391D11");
  Sign(game.phoneCard19,"Lagerbuch   /   Durchschrift     ·     gez. Reuter",P(0,-.05f,.004f),180,.034f,1.25f,"651F13");
  for(int j=0;j<3;j++){
    Sign(t,new[]{"Tor","Station","Kessel"}[j],P(.55f-j*.55f,1.354f,-.446f),180,.046f,.291f,"33271C");
  }
  Model(t,"Kurbelapparat",P(0,.959f,.267f));
  game.telephoneKey19=Model(t,"Pruefkurbel",P(-.232f,1.088f,.273f));
  Sign(t,"F  34",P(0,1.105f,.409f),180,.03f,.12f,"2B1D13");
  Model(game.plugH,"Messstecker",V.zero);
  game.plugH.rotation=Quaternion.identity;game.plugH.localScale=V.one;
  var plug=game.plugH.GetComponent<BoxCollider>();plug.size=P(.183f,.139f,.257f);
  for(int i=0;i<2;i++){
    var s=i==0?1:-1;
    var doc=Node(i==0?"Ausgabe":"Kohlepapier",t,P(s*1.57f,1.57f,-.603f));
    Box(doc,"Hartholz",V.zero,P(.709f,.924f,.07f));
    Box(doc,"Karton",P(0,0,.038f),P(.674f,.874f,.012f));
    Box(doc,"Papier",P(0,0,.049f),P(.619f,.811f,.006f));
    Box(doc,"Messing",P(0,.384f,.064f),P(.191f,.071f,.023f));
    Sign(doc,i==0?"Lagerbuch":"Durchschrift",P(0,.198f,.054f),180,.068f,.532f,"342819");
    Sign(doc,i==0?"18. IV. 1945":"19. IV. 1945",P(0,.077f,.054f),180,.041f,.383f,"813621");
    for(int k=0;k<3;k++){
     Sign(doc,(i==0?new[]{"Mull             14","Schienen       6","Decken        11"}:new[]{"Mull             17","Schienen       6","Decken          8"})[k],P(0,-.056f-k*.068f,.054f),180,.037f,.372f,"40311F");
     Box(doc,"Karton",P(0,-.093f-k*.068f,.053f),P(.427f,.003f,.001f));
    }
    Sign(doc,"U 1    /    Ablage",P(0,-.31f,.054f),180,.032f,.362f,"893C24");
  }
  Model(t,"Karteikasten",P(-.766f,.959f,-.045f)).localScale=P(.795f,.558f,.89f);
  Model(t,"Umschlag",P(-.78f,.959f,.264f),13);
  Model(t,"Buendel",P(.874f,.959f,.049f),-14);
  Model(t,"Gelenkleuchte",P(.978f,.959f,-.276f),11);
  Model(t,"Emailletasse",P(.948f,.959f,.361f),65);
  Model(t,"Stempelkissen",P(-.839f,.967f,.285f),19);
  Model(t,"Umschlag",P(-.381f,.001f,1.064f),42);
  Mark(t,"Dunkel",P(0,.002f,0),3.29f,1.92f);
  Mark(t,"Feucht",P(.946f,.96f,.347f),.269f,.225f);
  Mark(t,"Dunkel",P(0,.96f,.263f),.813f,.48f);
  Mark(t,"Dunkel",P(.55f,.96f,.22f),.164f,.324f);
  Mark(t,"Leck",P(2.013f,1.651f,-.637f),.556f,2.656f,0,0);
  Mark(t,"Dunkel",P(0,1.638f,-.636f),2.57f,1.64f,0,0);
 }
}
