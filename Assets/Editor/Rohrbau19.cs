using System;
using System.Linq;
using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class Production19 {
 static void Strecke(Transform t,string name,V a,V b){
  var obj=Model(t,name,a);
  obj.localRotation=Quaternion.LookRotation(b-a);obj.localScale=P(1,1,V.Distance(a,b));
 }
 static Transform Directed(Transform root,string name,V pos,V axis){
  var t=Model(root,name,pos);t.localRotation=Quaternion.LookRotation(axis);return t;
 }
 static void Ironwork(){
  foreach(var r in inherited){
    if(!r||!r.enabled)continue;string g=r.transform.root.name;var p=r.transform.position;
    if(g=="Ventil"||g=="Handrad"||g=="Rohr"||g=="Bogen"||g=="Exhaust spindle"||g=="Return spindle"||
       g.StartsWith("Rohrdurchf")||g=="Interlock"&&r.name!="Graphite"||
       g=="Notlager"&&r.name.StartsWith("pipe_")||g=="Intake / failed pipe gasket"&&p.y>2.6f&&r.name!="Condensation")Hide(r);
  }
  foreach(var g in groups.Where(g=>g.name=="Interlock"||g.name=="Tools and return pipes"||g.name=="Intake / corridor"||g.name=="Notlager"))
    foreach(var c in g.GetComponentsInChildren<Collider>())if(c.name is "Exhaust" or "Return" or "Riser" or "Valve" or "Heizung")c.enabled=false;

  var room=Node("Rohrbrücke Nord",null,V.zero);
  game.levelWheel19=new Transform[3];game.levelNeedle19=new Transform[3];game.dialText19=new TextMesh[3];
  game.testWheels19=new Transform[11];
  for(int s=0;s<2;s++){
    float x=(s==0?-1:1)*1.47f;
    var t=Node(s==0?"V / 2  ·  West":"Z / 1  ·  Ost",room,P(x,2.77f,0));
    Strecke(t,"Rohrstueck"+s,P(0,0,.09f),P(0,0,22.193f));
    Model(t,"Mauerhuelse",P(0,0,.09f));
    Model(t,"Gussbogen"+s,P(0,-.23f,22.24f));
    foreach(float z in new[]{.88f,4.52f,8.32f,12.04f,15.87f,19.71f,21.82f})Model(t,"Flanschpaar",P(0,0,z));
    foreach(float z in new[]{.44f,2.96f,6.17f,9.54f,12.51f,16.79f,20.36f,22.03f})Model(t,"Abhaenger",P(0,0,z));
    float off=(s==0?1:-1)*.429f;
    Strecke(t,"Nebenleitung",P(off,.05f,.09f),P(off,.05f,22.9f));
    Model(t,"Dichtscheibe",P(off,.05f,.09f));Model(t,"Dichtscheibe",P(off,.05f,22.9f),180);
    for(int j=0;j<7;j++){
      Model(t,"Ueberwurf",P(off,.05f,1.3f+j*3.348f));
      Model(t,"RohrschelleKlein",P(off,.05f,.58f+j*3.572f));
    }
    game.testWheels19[s]=Vertical(room,P(x,0,22.47f),180,1.36f,2.493f,s==0?2:0,s==0?"West":"Ost",.43f,s,false);
  }
  var leak=Node("Tropfstelle",room,P(-1.47f,2.77f,8.32f));
  Model(leak,"Ueberwurf",P(0,-.126f,0)).localScale=P(.47f,.47f,.24f);
  Box(leak,"Messing",P(0,-.148f,0),P(.018f,.025f,.02f));
  Mark(room,"Feucht",P(-1.405f,.002f,8.421f),.914f,1.14f,19);
  Mark(room,"Leck",P(-1.897f,1.5f,8.32f),.974f,2.99f,90,0);
  Mark(room,"Rostrand",P(-1.47f,2.77f,.091f),.76f,.76f,0,0);
  game.testWheels19[2]=Vertical(room,P(1.71f,0,10.64f),-90,1.36f,3,1,"Heizung",.19f,1,true);
  for(int j=0;j<3;j++){
    var wheel=Vertical(room,P(3.12f+.54f*j,0,14.4f),180,1.36f,3,j,"Druck"+j,.3f,j%2,true);
    game.testWheels19[3+j]=game.levelWheel19[j]=wheel;
    var t=wheel.parent;
    Model(t,"Rohrmanometer",P(0,1.818f,0));
    game.levelNeedle19[j]=Model(t,"Druckzeiger",P(0,1.818f,.229f));
    Sign(t,"L",P(0,1.77f,.228f),180,.022f,.027f,"3A2519");
    Model(t,"Ventilnummer",P(0,2.07f,0));
    Sign(t,new[]{"Vorrat","Kolben","Rücklauf"}[j],P(0,2.07f,.115f),180,.044f,.273f,"2B271F");
    Model(t,"Ventilnummer",P(0,1.006f,0));
    game.dialText19[j]=Sign(t,new[]{"10  /  10 l","0  /  8 l","0  /  3 l"}[j],P(0,1.006f,.115f),180,.042f,.281f,"2B271F").GetComponent<TextMesh>();
    game.testWheels19[6+j]=Vertical(room,P(20.52f+.49f*j,-3,6.42f),0,2.25f,3,3-j,"Reserve"+j,.42f,1,true);
  }
  for(int i=0;i<2;i++){
    var wheel=Vertical(room,P(16.403f,-3,22.17f+i*3.11f),-90,1.36f,3,i==0?1:0,i==0?"Exhaust":"Return",0,1,true);
    var t=wheel.parent;
    Model(t,"Ventilnummer",P(0,1.877f,0));
    Sign(t,i==0?"Abluft":"Rückluft",P(0,1.877f,.115f),180,.05f,.265f,"35261B");
    if(i==1){
      var pivot=Node("Rückluftspindel",room,wheel.position);
      wheel.SetParent(pivot,true);game.valve=pivot;
    }
    game.testWheels19[i+9]=wheel;
  }
  PressureNotice();
 }
 static Transform Vertical(Transform parent,V basePoint,float yaw,float height,float len,int paint,string verb,float anchor,int pipe,bool ceiling){
  var t=Node("Steigleitung "+verb,parent,basePoint,yaw);
  var c=V.up*height;
  Strecke(t,"Rohrstueck"+pipe,V.zero,c-V.up*.214f);
  Strecke(t,"Rohrstueck"+pipe,c+V.up*.214f,V.up*len);
  Directed(t,"Mauerhuelse",V.zero,V.up);
  Mark(t,"Rostrand",P(0,.002f,0),.528f,.58f);
  if(ceiling){
    Directed(t,"Mauerhuelse",V.up*len,V.down);
    Mark(t,"Abdruck",P(0,len-.002f,0),.465f,.488f);
  }
  Model(t,"Schieberkoerper",c);
  if(anchor>0)foreach(float y in new[]{.38f,len-.45f}){
    if(Mathf.Abs(y-height)>=.33f) {
      Model(t,"Wandanker",V.up*y);
      if(anchor>.15f){
        Strecke(t,"Rohrstueck1",P(0,y,-.149f),P(0,y,-anchor+.015f));
        Box(t,"Eisen",P(0,y,-anchor+.011f),P(.258f,.207f,.022f));
        for(int s=-1;s<=1;s+=2)Box(t,"Stahl",P(s*.106f,y,-anchor+.025f),P(.02f,.025f,.011f));
      }
      Mark(t,"Rostrand",P(0,y,-anchor+.0015f),.474f,.41f,0,0);
    }
  }
  Hit(t,"Steigrohr",P(0,len*.5f,0),P(.194f,len-.004f,.207f));
  Hit(t,"Schieber",c+V.forward*.08f,P(.255f,.508f,.308f));
  var wheel=Model(t,"Gussrad"+paint,c+V.forward*.302f);
  Hit(wheel,verb,V.zero,P(.378f,.378f,.09f));
  return wheel;
 }
 static void PressureNotice(){
  var t=Node("Ausgleichsanweisung",null,P(5.41f,1.564f,14.662f),180);
  Box(t,"Nuss",V.zero,P(1.391f,1.238f,.072f),"Druckblatt");
  Box(t,"Papier",P(0,0,.04f),P(1.256f,1.119f,.009f));
  void Line(string msg,float y,float a,string rgb="332C23")=>Sign(t,msg,P(0,y,.046f),180,a,1.13f,rgb);
  Line("GEGENGEWICHT   /   E 2",.428f,.073f);
  Line("Vorrat 5 l    ·    Kolben 5 l",.28f,.055f);
  Line("Rücklauf vollständig leeren.",.193f,.055f);
  Line("Vorrat > Kolben",.016f,.047f);
  Line("Kolben > Rücklauf",-.062f,.047f);
  Line("Rücklauf > Vorrat",-.14f,.047f);
  Line("NUR BEI OFFENER TÜR 04 PRÜFEN",-.391f,.046f,"822B1E");
  Box(t,"Kasten",P(0,-.763f,-.003f),P(.565f,.251f,.077f));
  game.resetPump19=Model(t,"Zuggriff",P(0,-.813f,.083f));
  Box(t,"Messing",P(0,-.813f,.056f),P(.321f,.095f,.064f));
  Sign(t,"Rückstellen",P(0,-.693f,.04f),180,.049f,.507f);
  Hit(t,"Rueckstellen",P(0,-.773f,.092f),P(.579f,.261f,.155f));
 }
}
