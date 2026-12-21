using System.Linq;
using UnityEngine;
using U=UnityEngine.Object;
using V=UnityEngine.Vector3;

public static partial class Production19 {
 static Transform Druckschrift19(Transform t,string text,V p,float size,float width,string hex="32261C",float yaw=0){
    var a=Sign(t,text,p,yaw,size,width,hex);
    var m=a.GetComponent<TextMesh>();
    m.font=game.blackletter;m.fontSize=108;m.characterSize*=.77f;
    var r=a.GetComponent<MeshRenderer>();r.sharedMaterial=game.frakturInk;
    m.characterSize*=Mathf.Min(1,width/Mathf.Max(.001f,Mathf.Max(r.bounds.size.x,r.bounds.size.z)));
    return a;
 }
 static void Zentrale19(){
   var old=game.toggle.root;
   Trim(old,(r,p)=>p.x>1.60f&&p.x<1.90f&&p.z>3.52f&&p.z<4.1f&&p.y>1.04f&&p.y<2.11f);
   foreach(var c in old.GetComponentsInChildren<Collider>())if(c.name=="Toggle"||c.name=="Fuseboard")c.enabled=false;
   foreach(var r in inherited.Where(r=>r&&r.enabled&&r.name=="Schalter"&&r.bounds.center.z<4.1f))Hide(r);
   var unit=Model(null,"Schalttafel",P(1.9f,1.19f,3.81f),90);
   game.toggle=Model(unit,"Drehknauf",P(0,0,-.13f));
   Hit(unit,"Toggle",P(0,0,-.094f),P(.215f,.185f,.195f));
   Hit(unit,"Fuseboard",P(0,.199f,-.074f),P(.268f,.193f,.148f));
   Sign(unit,"0",P(-.076f,.009f,-.104f),0,.022f,.029f);
   Sign(unit,"I",P(.076f,.009f,-.104f),0,.022f,.029f);
   Sign(unit,"Licht",P(0,-.102f,-.036f),0,.018f,.087f);
 }
 static void Magazin04(){
   foreach(var r in inherited.Where(r=>r&&r.enabled)){
     var p=r.bounds.center;
     if((p.z>9.39f&&p.z<10.06f&&p.x>3.66f&&p.x<5.57f&&p.y>.025f&&p.y<2.3f)||
        (r.name=="Werkzeugbrett"&&p.x>6&&p.z>13&&p.z<15))Hide(r);
   }
   foreach(var c in U.FindObjectsByType<Collider>()){
      V p=c.bounds.center;
      if(c.transform.root.name=="Archive rack"&&Mathf.Abs(p.x-4.62f)<.05f&&Mathf.Abs(p.z-9.72f)<.05f)c.enabled=false;
   }
   var rack=Model(null,"Teilegestell",P(4.62f,0,9.3f),180);
   Hit(rack,"Regal",P(0,1.083f,-.318f),P(1.87f,2.166f,.61f));
   var tags=new[]{"Flansche","Muffen","Ventile","Federn","Scheiben","Splinte","Dichtung","Schrauben"};
   for(int i=0;i<8;i++){
      var bin=Model(rack,"Teilekiste",P(-.648f+(i%4)*.432f,i<4?.246f:.718f,-.337f+(i%3)*.016f),i%3==0?-2:0);
      Druckschrift19(bin,tags[i],P(0,.114f,-.244f),.022f,.144f);
   }
   for(int i=0;i<4;i++)Model(rack,"Rohrstapel",P(-.68f+i*.291f,1.184f,-.317f));
   for(int i=0;i<3;i++){
     var tin=Model(rack,"Oelkanne",P(.409f+i*.19f,1.184f,-.419f+i*.038f));
     Sign(tin,"Öl",P(0,.124f,-.0858f),0,.028f,.044f,"432B1E");
   }
   for(int i=0;i<2;i++){
     var bin=Model(rack,"Teilekiste",P(-.63f+.46f*i,1.648f,-.319f));
     Druckschrift19(bin,i==0?"Kupfer":"Messing",P(0,.115f,-.244f),.023f,.125f);
   }
   var tools=Model(null,"Werkzeugwand",P(7,1.554f,10.151f),90);
   Hit(tools,"Werkzeug",P(0,0,-.049f),P(.89f,.65f,.098f));
   var room=Root("04 / Service");
   Trim(room,(r,p)=>p.x>6.81f&&p.z>10.88f&&p.z<11.72f&&p.y>1&&p.y<2.1f);
   var note=Model(null,"Abgangsrahmen",P(7,1.56f,11.28f),90);
   Sign(note,"SCHUTZRAUM    17      ·      ABT.  IV",P(0,.309f,-.032f),0,.025f,.465f,"4A3B2D");
   Druckschrift19(note,"Abgang",P(0,.193f,-.032f),.102f,.446f);
   Druckschrift19(note,"Kellergeschoß",P(0,.024f,-.032f),.069f,.506f);
   Sign(note,"über die Verteilung   ·   06",P(0,-.065f,-.032f),0,.036f,.453f,"443322");
   Sign(note,"18.  IV.  1945",P(0,-.187f,-.032f),0,.057f,.384f,"462E21");
   Sign(note,"GESPERRT     /     GEZ.  MERTEN",P(0,-.312f,-.032f),0,.031f,.488f,"872E21");
   // Separate the sight line and picking plane from the old recessed plaque.
   foreach(var c in room.GetComponentsInChildren<Collider>())if(c.name=="Note")c.enabled=false;
   Hit(note,"Note",P(0,0,-.027f),P(.727f,.904f,.054f));
   Schnitt19(room);
 }
 static void Schnitt19(Transform room){
    Trim(room,(r,p)=>r.name=="MountedSection");
    var t=Node("Schnitt B",null,P(6.883f,1.56f,12.85f),90);
    Box(t,"Papier",P(0,0,.001f),P(1.305f,.8352f,.003f));
    const float k=.001305f;
    Survey.Schnittplan((x,y,w,h,red)=>Box(t,red?"Rot":"Schwarz",P((x+w*.5f-500)*k,(320-y-h*.5f)*k,-.0015f),P(w*k,h*k,.001f)),
      (s,x,y,pts,width,red,fr)=>{
       V p=P((x-500)*k,(320-y)*k,-.002f);
       if(fr)Druckschrift19(t,s,p,pts*k,width*k);
       else Sign(t,s,p,0,pts*k,width*k,red?"7B3024":"32281E");
      });
 }
 static void Blatt04(){
    Trim(game.door,(r,p)=>p.y<2.27f);
    Model(game.door,"Wartungsblatt",P(2.4f,1.15f,12));
    foreach(var c in game.door.GetComponentsInChildren<Collider>())if(c.GetComponent<Grip>())c.enabled=false;
    for(int i=-1;i<=1;i+=2){
       float yaw=i<0?90:-90;
       var grip=Model(game.door,"Laufgriff",P(2.4f+i*.07f,1.17f,11.51f),yaw);
       Hit(grip,"Hatch",P(0,0,-.043f),P(.051f,.347f,.086f));
       Druckschrift19(game.door,i<0?"04    Wartung":"04    Gang",P(2.4f+i*.099f,1.68f,12),.09f,.593f,"E1D5B1",yaw);
    }
    foreach(var c in game.locker.GetComponentsInChildren<Collider>()){
      var p=c.bounds.center;
      if(c.name!="Locker"||p.x>1.09f)continue;
      var r=c.GetComponent<Renderer>();if(r)Hide(r);
      Model(game.locker,"Spindgriff",P(1.09f,p.y,p.z),90);
      c.transform.position=P(1.056f,p.y,p.z);c.transform.localScale=P(.069f,.218f,.052f);
    }
 }
 static void Werkstatt19(){Zentrale19();Magazin04();Blatt04();}
}
