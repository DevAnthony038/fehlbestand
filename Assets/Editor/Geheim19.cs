using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class Production19 {
 static void ReleaseShelf(){
  var shelf=game.shelfH;
  game.bookPins19=new Transform[3];
  const float y=-3+.126f+.385f*3;
  for(int j=0;j<3;j++){
   var z=14.15f+.516f*(j-1);
   var frame=Node("Schließband "+(j+1),shelf,P(16.293f,y,z),-90);
   var pin=Node("Buchgelenk",frame,V.zero);
   game.bookPins19[j]=pin;
   var spine=Model(pin,"Zugband",P(0,0,-.106f));
   spine.localScale=P(1.41f,.916f,.861f);
   var act=Hit(pin,"Band"+j,P(0,.141f,.029f),P(.171f,.293f,.098f));
   Sign(pin,new[]{"I","II","III"}[j],P(0,.182f,.0015f),180,.023f,.047f,"381A10");
   var stamp=new[]{"Wachbuch","Belegung","Fundsachen"}[j];
   Box(frame,"Messing",P(0,-.022f,.028f),P(.349f,.043f,.007f));
   Box(frame,"Karton",P(0,-.022f,.0325f),P(.332f,.036f,.002f));
   Sign(frame,stamp,P(0,-.021f,.034f),180,.027f,.293f,"381F16");
   for(int i=-2;i<=2;i++){
    if(i==0)continue;
    var file=Model(frame,"Mappe"+((j+2+i)%4),P(Mathf.Sign(i)*(.132f+.078f*(Mathf.Abs(i)-1)),0,-.166f+i*.006f));
    file.localScale=P(.955f,1-.072f*((j+i+3)%3),1);
   }
   Box(frame,"Schwarz",P(0,.056f,-.328f),P(.082f,.112f,.135f));
   Box(frame,"Messing",P(0,.009f,-.048f),P(.103f,.018f,.108f));
  }
  var side=Node("Innenzug Meldebuch",null,P(17.102f,-1.62f,13.191f),90);
  Box(side,"Schwarz",V.zero,P(.218f,.312f,.038f));
  Box(side,"Messing",P(0,.09f,.022f),P(.183f,.074f,.01f));
  Sign(side,"REGAL",P(0,.09f,.029f),180,.034f,.164f,"3A281C");
  Model(side,"Zuggriff",P(0,-.057f,.02f));
  Hit(side,"Regalzug",P(0,0,.058f),P(.26f,.36f,.142f));
 }
 static void Chest19(){
  var chest=game.drawerH;
  Trim(chest,(r,p)=>r.name!="Plank");
  var housing=Model(chest,"Ausgabeschrank",P(19.26f,-3,11.94f));
  Sign(housing,"M A T E R I A L A U S G A B E",P(0,2.439f,-.004f),180,.048f,.703f);
  game.bins19=new Transform[3];
  for(int j=0;j<3;j++){
   var x=(j-1)*.55f;
   var bin=Model(housing,"Auszug",P(x,.841f,.496f));
   game.bins19[j]=bin;
   var hit=chest.Find("Fach"+j);
   hit.SetParent(bin,true);
   Sign(bin,new[]{"Mull","Schienen","Decken"}[j],P(0,.046f,.0295f),180,.046f,.21f,"3A2412");
   for(int k=0;k<2;k++)Sign(housing,new[]{"Watte","Eisbeutel","Schürzen","Tücher","Seife","Bürsten"}[j+3*k],P(x,.31f+k*.287f,.526f),180,.036f,.212f,"261B10");
   var paper=Model(bin,"Umschlag",P(.028f,-.106f,-.246f),181+j*7);
   paper.localScale=V.one*.69f;
  }
  var slab=chest.Find("Kommode");
  slab.position=P(19.26f,-2.445f,11.94f);slab.localScale=P(1.759f,1.094f,1.003f);
  Hit(housing,"Oberteil",P(0,1.806f,-.237f),P(1.743f,1.382f,.465f));
  Model(chest,"Gleitlager",P(19.26f,-2.987f,11.71f)).localScale=P(.922f,1,1);
  Model(null,"Wandschiene",P(20.122f,-3,11.35f)).localScale=P(.92f,1,1);
  Mark(null,"Abrieb",P(20.093f,-2.998f,12.423f),3.49f,.543f);
  Mark(chest,"Dunkel",P(19.26f,-2.998f,11.984f),2.29f,1.293f);
  Mark(housing,"Feucht",P(.625f,1.104f,.218f),.222f,.257f);
  Mark(housing,"Dunkel",P(-.316f,1.104f,.276f),.761f,.356f);
  var order=Order19(housing,P(-.36f,1.104f,.267f),171);
  Hit(order,"Vermerk",P(0,.034f,0),P(.297f,.069f,.391f));
  Model(housing,"Buntschluessel",P(-.038f,1.121f,.236f),24).Rotate(90,0,0);
  Model(housing,"Umschlag",P(.24f,1.104f,.263f),171);
  Model(housing,"Stempelkissen",P(.497f,1.104f,.053f),138);
  var cord=Node("Innenzug Ausgabe",null,P(18.367f,-1.62f,11.145f),180);
  Box(cord,"Kasten",V.zero,P(.218f,.312f,.038f));
  Box(cord,"Messing",P(0,.09f,.022f),P(.197f,.074f,.01f));
  Sign(cord,"SCHRANK",P(0,.09f,.029f),180,.034f,.184f,"3A281C");
  Model(cord,"Zuggriff",P(0,-.057f,.02f));Hit(cord,"Kistenzug",P(0,0,.063f),P(.26f,.36f,.134f));
 }
 static partial void Additional(){
  ReleaseShelf();Chest19();West19();Werkstatt19();
 }
}
