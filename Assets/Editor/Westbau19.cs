using UnityEngine;
using System.Linq;
using V=UnityEngine.Vector3;
using U=UnityEngine.Object;

public static partial class Production19 {
 static void FitDoor(Fluegel leaf,V jamb,float side,string[] words,bool plank,bool shut){
  var frame=Model(null,"Tuerstock",jamb);frame.localScale=P(side,1,1);
  var t=leaf.transform;
  t.position=jamb+P(.176f*side,0,-.729f);
  t.rotation=Quaternion.identity;
  foreach(var old in t.GetComponentsInChildren<Collider>())old.enabled=false;
  Trim(t,(r,p)=>true);
  Model(t,plank?"Bohlentuer":"Stahltuer",V.zero);
  leaf.handle=Model(t,"Druecker",P(0,1.12f,1.235f));
  Hit(t,"Türblatt",P(0,1.12f,.73f),P(.171f,2.214f,1.448f));
  Hit(t,"Türblatt",P(0,1.12f,1.167f),P(.363f,.062f,.241f));
  for(int s=-1;s<=1;s+=2){
    Sign(t,words[s==side?1:0],P(s*.086f,1.15f,.678f),s>0?-90:90,.083f,.54f);
    Mark(frame,"Abdruck",P(.09f*s,.0023f,.775f),.472f,.36f);
    Mark(frame,"Abdruck",P(.09f*s,.0023f,-.775f),.472f,.36f);
  }
  Mark(null,"Abrieb",jamb+P(.475f*side,.003f,.18f),1.659f,.501f,side*46);
  leaf.startsClosed=shut;leaf.Restore(!shut);
 }
 static void RefitLeaves(){
  foreach(var r in inherited.Where(r=>r&&r.enabled&&r.name=="Zarge"&&Mathf.Abs(r.bounds.center.x)<2.21f)){
   Hide(r);
   if(r.bounds.center.z<7&&r.bounds.center.x<0||r.bounds.center.z>8&&r.bounds.center.z<14&&r.bounds.center.x>0||r.bounds.center.z>16&&r.bounds.center.x>0){
    var a=r.bounds.center;
    if(a.x<0&&a.z<7)Model(null,"Tuerstock",P(-2,0,5)).localScale=P(-1,1,1);
    else if(a.x>0&&a.z>16)Model(null,"Tuerstock",P(2,0,19));
   }
  }
  foreach(var leaf in U.FindObjectsByType<Fluegel>()){
   var pos=leaf.transform.position;
   string name=pos.x>0?"Gerätelager":pos.z<15?"Krankenstube":"Mannschaft";
   FitDoor(leaf,P(pos.x,0,pos.z+.73f),Mathf.Sign(pos.x),new[]{name,"Hauptgang"},false,false);
  }
 }
 static Fluegel WestDoor(string room,float z,string here,string there){
  var panel=Root(room);
  var old=panel.Cast<Transform>().First(t=>t.name=="CastWall"&&t.position.x< -6.86f);
  float low=old.position.z-2.8f,high=low+5.6f;
  old.gameObject.SetActive(false);
  var jamb=P(-7.1f,0,z);
  Box(null,"Grau",P(-7.1f,1.5f,(low+z-.81f)*.5f),P(.2f,3,z-.81f-low),"Trennwand");
  Box(null,"Grau",P(-7.1f,1.5f,(high+z+.81f)*.5f),P(.2f,3,high-z-.81f),"Trennwand");
  Box(null,"Grau",P(-7.1f,2.637f,z),P(.2f,.726f,1.62f),"Sturz");
  for(int i=-1;i<=1;i+=2)Hit(null,"Zargenfalz",jamb+P(0,1.119f,i*.791f),P(.265f,2.238f,.12f));
  var d=Node("Flügel "+here,null,jamb).gameObject.AddComponent<Fluegel>();
  FitDoor(d,jamb,-1,new[]{here,there},true,true);


  return d;
 }
 static void Wardrobe(){
  var room=Root("MANNSCHAFT");
  Trim(room,(r,p)=>p.x< -6.02f&&p.x> -6.95f&&p.y>.03f&&p.y<2.1f);
  foreach(var r in inherited.Where(r=>r&&r.enabled&&r.name.StartsWith("Spind")&&r.bounds.center.z>16&&r.bounds.center.x< -6.09f))Hide(r);
  foreach(var c in room.GetComponentsInChildren<Collider>())if(c.name=="Spind"||c.name=="Brief")c.enabled=false;
  for(int j=0;j<4;j++){
   var z=17.35f+j*.55f;
   var locker=Model(null,"Spindrahmen",P(-6.64f,0,z),90);
   var leaf=Model(locker,"Spindblatt",P(-.242f,1.042f,.289f));
   Sign(leaf,(4+j).ToString(),P(.242f,.292f,.028f),180,.083f,.143f,"352C1F");
   Mark(locker,"Abdruck",P(0,.002f,0),.884f,.967f);
   if(j<3){Hit(locker,"Blech",P(0,1,.019f),P(.537f,1.997f,.61f));continue;}
   // Leftmost from the head of the bed. The locker swings towards the room.
   Hit(locker,"Innenwand",P(0,1,-.244f),P(.536f,1.997f,.051f));
   for(int i=-1;i<=1;i+=2)Hit(locker,"Steg",P(i*.247f,1,0),P(.038f,1.987f,.544f));
   Hit(locker,"Stellfläche",P(0,.258f,0),P(.538f,.516f,.544f));
   Model(locker,"Kleiderbuegel",P(0,1.444f,.015f));
   var quilt=Model(locker,"PaulsDecke",P(.008f,.529f,.043f));
   Hit(quilt,"Naht",P(0,.071f,0),P(.438f,.152f,.356f));
   Model(locker,"Buendel",P(0,1.591f,.024f)).localScale=P(.835f,1,.714f);
   Model(locker,"Umschlag",P(0,1.774f,.062f),8).localScale=V.one*.866f;
   var sheet=Box(locker,"Papier",P(0,1.22f,-.207f),P(.312f,.189f,.006f),"Brief");
   Sign(locker,"Für Emilie",P(0,1.223f,-.201f),180,.042f,.254f,"4C2D17");
   Hit(locker,"Brief",P(0,1.173f,-.179f),P(.424f,.525f,.028f));
   game.lockerSeven19=leaf;
   Hit(leaf,"Feldpost",P(.241f,0,.026f),P(.485f,1.781f,.092f));
  }
 }
 static void Beds19(){
  foreach(var r in inherited.Where(r=>r&&r.enabled&&r.name=="Bett"&&r.bounds.center.x< -3&&r.bounds.center.z>9))Hide(r);
  for(int j=0;j<4;j++){
   var z=new[]{10.05f,14.01f,17.04f,21.02f}[j];
   bool bunk=j>1;
   var x=bunk?-4.46f:-4.42f;
   var foot=P(x,0,z);
   float side=j%2==0?1:-1;
   var root=Node("Liegestatt "+j,null,foot);
   Mark(root,"Dunkel",P(0,.002f,0),2.697f,1.527f);
   for(int i=-1;i<=1;i+=2){
    for(int k=-1;k<=1;k+=2){
     var leg=P(i*.975f,bunk?.976f:.487f,k*.423f);
     Hit(root,"Pfosten",leg,P(.065f,bunk?1.95f:.97f,.065f));
     Mark(root,"Abdruck",P(leg.x,.0025f,leg.z),.212f,.188f);
    }
    Hit(root,"Kopfteil",P(i*.975f,bunk?1.17f:.65f,0),P(.078f,bunk?1.513f:.595f,.859f));
   }
   for(int level=0;level<(bunk?2:1);level++){
    var rail=Model(root,"Eisenbett",P(0,.98f*level,0));
    Model(rail,"Strohsack",V.zero);
    if(j!=1)Model(rail,"Kissen",V.zero,j==3&&level==1?180:0);
    if(j!=2||level==1)Model(rail,"Bettdecke24"+((j+level)%2),V.zero,j==3&&level==1?180:0);
    Box(rail,"Porzellan",P(.649f,.429f,.443f*side),P(.129f,.068f,.011f));
    Sign(rail,(5+j+level*4).ToString(),P(.649f,.429f,.45f*side),side>0?180:0,.053f,.095f,"2B271D");
   }
   if(bunk){
    Model(root,"Stockleiter",P(.61f,0,.491f*side),side>0?0:180);
    Hit(root,"Leiter",P(.61f,.783f,.476f*side),P(.432f,1.564f,.086f));
   }
   if(j==2){
    Model(root,"Verschlussblech",P(-.164f,.352f,.441f));
    Hit(root,"Bettrost",P(-.164f,.47f,.495f),P(1.173f,.624f,.129f));
   }
  }
  // Old bedside desk and its hidden utility colliders.
  foreach(var r in inherited.Where(r=>r&&r.enabled)){
    var p=r.bounds.center;
    if(p.x< -5.95f&&p.x> -6.992f&&p.z>10.9f&&p.z<13.05f&&p.y>.07f&&p.y<1.01f)Hide(r);
  }
  var desk=Model(null,"Schreibpult",P(-6.512f,0,12),90);
  desk.localScale=P(.785f,1,.854f);
  var treatment=Root("KRANKENSTUBE");
  foreach(var c in treatment.GetComponentsInChildren<Collider>())if(c.name=="Wood")c.enabled=false;
  Hit(desk,"Verbandtisch",P(0,.478f,.01f),P(2.337f,.954f,1.127f));
  Model(desk,"Umschlag",P(.112f,.96f,.232f),-25);
  Model(desk,"Umschlag",P(.128f,.968f,.239f),9);
  Model(desk,"Federhalter",P(.214f,.99f,.297f),-38);
  Model(desk,"Gelenkleuchte",P(.914f,.959f,.014f),-39);
  Model(desk,"Emailletasse",P(.843f,.959f,.278f),-31);
  Model(desk,"Mullrollen24",P(-.297f,.959f,-.269f),180);
  Medicine24(desk,0,P(.325f,.959f,-.249f),171);
  game.mirror19=Model(null,"Suchspiegel",P(-6.202f,.978f,12.511f));
  game.mirror19.localRotation=Quaternion.Euler(-90,-104,0);
  game.silver19=Model(game.mirror19,"Spiegelglas",V.zero);
  game.mirrorHit19=Hit(null,"Spiegel",P(-6.396f,1.004f,12.527f),P(.499f,.171f,.31f));
  Mark(desk,"Abdruck",P(-.673f,.961f,.214f),.477f,.252f);
  Mark(desk,"Feucht",P(.843f,.961f,.278f),.24f,.235f);
 }
 static void BedStraps(){
  var path=art+"Materials/Reflexion.mat";
  var mat=UnityEditor.AssetDatabase.LoadAssetAtPath<Material>(path);
  if(!mat){
    mat=new Material(Asset<Shader>(art+"Silber.shader"));
    UnityEditor.AssetDatabase.CreateAsset(mat,path);
  }
  game.mirrorFinish19=mat;
  Surface("Nahtblau",10,"5481B1");
  var kit=Node("Unter den Sprungfedern",null,P(-4.624f,.418f,17.04f));
  for(int x=-1;x<=1;x++){
    for(int z=-1;z<=1;z++){
     var t=Node("Schlaufe",kit,P(x*.244f,0,z*.19f));
     bool relevant=x==1&&z==-1;
     Box(t,"Hartholz",P(0,-.002f,0),P(.19f,.011f,.151f));
     Box(t,"Stoff",P(0,-.011f,.003f),P(.145f,.008f,.124f));
     Box(t,z==-1||x==-1?"Nahtblau":"Feld",P(0,-.017f,-.03f),P(.149f,.012f,.023f));
     for(int k=-5;k<=5;k++){
       if(relevant&&k>=0&&k<=1)continue;
       Box(t,"Papier",P(k*.0101f,-.025f,-.03f),P(.0043f,.004f,.015f),null,12);
     }
     if(x==0&&z==-1||x==-1&&z==1||relevant){
       var key=Model(t,"Buntschluessel",P(.036f,-.029f,.012f),89);
       key.Rotate(90,0,0);
       if(relevant)game.bedKey19=key;
     }else{
       Box(t,"Eisen",P(0,-.02f,.011f),P(.085f,.014f,.017f));
       for(int k=-1;k<=1;k+=2)Box(t,"Stahl",P(.032f*k,-.028f,.011f),P(.012f,.006f,.012f));
     }
     for(int k=-1;k<=1;k+=2)Box(t,"Messing",P(.08f*k,-.01f,.019f),P(.011f,.009f,.012f));
    }
  }
  foreach(var t in kit.GetComponentsInChildren<Transform>())t.gameObject.layer=28;
  foreach(var t in U.FindObjectsByType<MeshRenderer>())if(t.name=="Eisenbett"&&V.Distance(t.transform.position,P(-4.46f,0,17.04f))<.32f)t.gameObject.layer=28;
 }
 static void West19(){
  RefitLeaves();Wardrobe();Beds19();BedStraps();
  game.washDoor19=WestDoor("MANNSCHAFT",20.453f,"Wäschekammer","Mannschaft");
  game.wardDoor19=WestDoor("KRANKENSTUBE",13.836f,"Waschraum","Krankenstube");
  var wing=Node("Wirtschaftstrakt",null,P(-9.92f,0,15.5f));
  Box(wing,"Estrich",P(0,-.107f,0),P(5.44f,.214f,12.8f),"Boden");
  Box(wing,"Decke",P(0,3.111f,0),P(5.44f,.222f,12.8f),"Decke");
  Box(wing,"Grau",P(-2.772f,1.5f,0),P(.226f,3,12.8f),"Westmauer");
  Box(wing,"Grau",P(2.828f,1.5f,0),P(.219f,3,1.4f),"Pfeiler");
  for(int s=-1;s<=1;s+=2){
    Box(wing,s>0?"Ocker":"Blau",P(0,1.5f,6.3f*s),P(5.46f,3,.2f),"Mauer");
    Box(wing,s>0?"Ocker":"Blau",P(s*1.751f,1.5f,0),P(1.97f,3,1.37f),"Mauer");
  }
  Box(wing,"Grau",P(0,2.67f,0),P(1.59f,.66f,1.37f),"Sturz");
  Mark(wing,"Leck",P(-2.656f,1.7f,4.87f),.991f,2.568f,-90,0);
  Mark(wing,"Abrieb",P(.04f,.002f,0),1.67f,3.24f);
  Sign(wing,"Waschraum",P(0,2.647f,.69f),180,.157f,1.197f);
  Sign(wing,"Wäschekammer",P(0,2.647f,-.69f),0,.157f,1.257f);
 }
}
