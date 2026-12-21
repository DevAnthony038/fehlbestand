using UnityEngine;
public static partial class Construct {
 static void Volume(float x,float y,float z,string id,string cloth){
  B("Paper",x,y,z,.449f,.09f,.603f,true,id);
  foreach(int i in new[]{-1,1})B(cloth,x,y+.053f*i,z,.472f,.016f,.64f);
  for(int j=0;j<7;j++)B(j%3==0?"Canvas":"Paper",x-.225f,y-.039f+j*.013f,z,.004f,.003f,.597f);
  B(cloth,x,y,z+.304f,.47f,.113f,.048f);
  Tube(cloth,P(x-.232f,y,z+.319f),P(x+.232f,y,z+.319f),.107f);
  foreach(float offset in new[]{-.18f,-.15f,.15f,.18f})Tube("Bronze",P(x+offset,y,z+.319f),P(x+offset+.009f,y,z+.319f),.11f);
 }
 static void Annex(){
  Group("Registratur / 1944");
  B("Floor",17.25f,-3.11f,23.64f,9.5f,.22f,5.55f,true);
  B("Plank",17.25f,.1f,23.64f,9.5f,.2f,5.55f,true);
  B("Plank",17.25f,-1.5f,26.35f,9.5f,3,.2f,true);
  B("Slag",19.55f,-1.5f,20.92f,4.9f,3,.2f,true);
  B("Slag",12.51f,-1.5f,23.65f,.2f,3,5.45f,true);
  B("Slag",21.92f,-1.5f,23.65f,.2f,3,5.45f,true);
  B("Slag",14.8f,-.32f,20.92f,1.52f,.64f,.2f,true);
  B("Plank",17,-1.5f,21.94f,.21f,3,2.1f,true);
  B("Plank",17,-1.5f,25.44f,.21f,3,1.86f,true);
  B("Plank",17,-.35f,23.75f,.21f,.7f,1.52f,true);
  Lamp(14.86f,-.31f,23.74f);Lamp(19.65f,-.31f,23.74f,true);
  B("Iron",14.8f,-.47f,20.47f,4.07f,.13f,.19f);
  B("Bronze",14.8f,-.24f,20.77f,1.93f,.29f,.08f);
  Label("A B L A G E",14.8f,-.24f,20.72f,0,.117f);
  B("Slag",14.178f,-1.81f,20.92f,.286f,2.38f,.2f,true);
  game.fileRack=Group("Movable index");
  B("Wood",14.96f,-1.78f,20.56f,1.33f,2.37f,.37f,true,"Index");
  for(int j=0;j<5;j++)for(int k=0;k<3;k++){
   float x=14.96f+(k-1)*.43f,y=-.875f-.45f*j;
   int n=j*3+k+6;
   B("Wood",x,y,20.347f,.409f,.423f,.063f,true,n==13?"File":"Index");
   B("Iron",x,y-.194f,20.313f,.405f,.017f,.012f);
   B("Bronze",x,y,20.304f,.24f,.137f,.034f);
   B("Paper",x,y,20.283f,.21f,.104f,.01f);
   Label(n.ToString("00"),x,y,20.274f,0,.066f,"342819");
   Tube(n==13?"Brass":"Iron",P(x-.088f,y-.127f,20.243f),P(x+.088f,y-.127f,20.243f),.027f);
   foreach(int i in new[]{-1,1})Tube("Iron",P(x+i*.078f,y-.127f,20.243f),P(x+i*.078f,y-.127f,20.32f),.018f);
  }
  Group("Registration tables");Desk(13.13f,23.66f);root.position=Vector3.down*3;
  Group("Carbon copies");
  Volume(13.18f,-2.059f,23.07f,"Tag","Green");
  B("Ochre",13.2f,-1.99f,23.07f,.37f,.012f,.167f);
  void PrintFlat(string words,float x,float y,float z,float scale){
   Label(words,x,y,z,-90,scale,"392F23");
   root.GetChild(root.childCount-1).Rotate(90,0,0,Space.Self);
  }
  PrintFlat("13   /   III. 44",13.2f,-1.982f,23.07f,.031f);
  B("Paper",13.21f,-2.11f,23.87f,.52f,.029f,.67f,true,"Field");
  PrintFlat("14. XI. 1991     /     Abschrift\n\nMerten verlangt den neuen Plan.\nDie Nachtwache bleibt im Buch.\n\nNur die Rückluft öffnet den Gang.\nDie Abluft ist verschweißt.",13.21f,-2.092f,23.87f,.021f);
  Tube("Graphite",P(13.45f,-2.105f,23.54f),P(13.48f,-2.105f,23.76f),.015f);
  Tube("Brass",P(13.48f,-2.105f,23.76f),P(13.483f,-2.105f,23.785f),.014f);
  B("Wood",12.7f,-1.44f,23.7f,.08f,.82f,1.54f,true,"Field");
  B("Paper",12.75f,-1.44f,23.7f,.026f,.68f,1.38f);
  Label("Registratur\n\nLuftwache    /    13",12.77f,-1.44f,23.7f,-90,.112f,"342819",1.24f);
  for(int a=0;a<2;a++){Group("Night shift records");Shelf(.01f,0,15);root.Rotate(0,-90,0);root.position=P(13.74f+a*1.95f,-3,25.83f);}
  Group("Interlock");
  Wheel(16.32f,22.17f,"Exhaust","Abluft");
  Wheel(16.32f,25.28f,"Return","Rückluft");
  B("Graphite",16.7f,-.55f,23.17f,.11f,.125f,3.8f);
  game.shutter=Group("Service partition");
  B("Green",16.72f,-1.86f,23.75f,.104f,2.205f,1.59f,true,"Gate");
  for(int j=0;j<15;j++)B("Iron",16.658f,-2.86f+.142f*j,23.75f,.041f,.027f,1.56f);
  B("Paper",16.634f,-1.39f,23.75f,.02f,.35f,.83f);
  Label("Raum   13",16.616f,-1.39f,23.75f,90,.105f,"312A24");
  B("Rust",16.606f,-1.39f,23.75f,.01f,.021f,.79f).Rotate(12,0,0);
  Group("Air exchange");
  for(int j=0;j<3;j++){
   float x=18.07f+1.38f*j;
   B("Iron",x,-2.84f,21.81f,1.18f,.31f,1.2f,true);
   B(j==1?"Green":"Graphite",x,-1.69f,21.81f,.94f,2.04f,.94f,true,"Tank",true);
   for(int k=0;k<5;k++)B("Bronze",x,-2.61f+k*.456f,21.81f,.97f,.073f,.97f,false,"",true);
   Tube("Iron",P(x,-.76f,21.81f),P(x,-.32f,21.81f),.32f);
   Tube("Iron",P(x,-.32f,21.81f),P(x,-.32f,26.26f),.31f);
   Tube("Bronze",P(x,-1.31f,22.245f),P(x,-1.31f,22.331f),.28f);
   for(int a=-6;a<=6;a++){
    float q=.34f*a;
    B("Ink",x+.095f*Mathf.Sin(q),-1.31f+.095f*Mathf.Cos(q),22.342f,.006f,.024f,.003f).Rotate(0,0,-a*19.48f);
   }
   Tube("Paper",P(x,-1.31f,22.25f),P(x,-1.31f,22.34f),.23f);
   B("Ink",x,-1.31f,22.345f,.018f,.16f,.011f).Rotate(0,0,j*47-28);
  }
  B("Wood",18.84f,-2.61f,25.27f,2.3f,.11f,.86f,true);
  B("Canvas",18.84f,-2.5f,25.27f,2.22f,.13f,.82f,true);
  B("Paper",18.04f,-2.39f,25.27f,.43f,.11f,.63f);
  for(int j=0;j<4;j++)B("Canvas",19.55f,-2.4f+j*.059f,25.27f,.51f,.056f,.67f);
  foreach(int i in new[]{-1,1})foreach(int j in new[]{-1,1})B("Iron",18.84f+i*1.02f,-2.81f,25.27f+.32f*j,.064f,.38f,.064f,true);
  foreach(int i in new[]{-1,1}){
   Tube("Iron",P(18.84f+i*1.12f,-2.96f,24.87f),P(18.84f+i*1.12f,-2.16f,24.87f),.037f);
   Tube("Iron",P(18.84f+i*1.12f,-2.16f,24.87f),P(18.84f+i*1.12f,-2.16f,25.67f),.037f);
   Tube("Iron",P(18.84f+i*1.12f,-2.16f,25.67f),P(18.84f+i*1.12f,-2.96f,25.67f),.037f);
  }
  for(int j=0;j<4;j++)B("Ochre",19.55f,-2.4f+j*.059f,24.934f,.48f,.009f,.006f);
  Group("Air register");Desk(21.3f,23.76f);root.position=Vector3.down*3;
  Group("Day sheet");
  Volume(21.12f,-2.057f,23.75f,"Carbon","Graphite");
  B("Paper",21.12f,-1.989f,23.75f,.36f,.007f,.5f);
  Label("Nachtschicht\n\n13     /     05:42\n\nUnterschrift",21.12f,-1.981f,23.75f,90,.024f,"302822");
  root.GetChild(root.childCount-1).Rotate(90,0,0,Space.Self);
  B("Wood",21.74f,-1.4f,23.75f,.1f,.68f,1.4f,true,"Carbon");
  Label("Luftwache\nNachtschicht",21.675f,-1.4f,23.75f,90,.131f);
  B("Iron",19.22f,-1.56f,26.11f,2.16f,1.61f,.22f,true,"Vent");
  for(int i=0;i<22;i++)B("Zinc",19.22f,-2.29f+i*.069f,25.96f,2.05f,.029f,.11f).Rotate(22,0,0);
 }
 static void Wheel(float x,float z,string id,string name){
  Tube("Iron",P(x+.19f,-3,z),P(x+.19f,0,z),.167f);
  Tube("Brass",P(x,-1.64f,z),P(x+.16f,-1.64f,z),.113f);
  B("Ink",x,-1.64f,z,.06f,.61f,.61f,true,id).GetComponent<Renderer>().enabled=false;
  B("Bronze",x,-1.11f,z,.065f,.25f,.86f);
  Label(name,x-.041f,-1.11f,z,90,.119f);
  var old=root;var w=Group(id+" spindle");
  if(id=="Return")game.valve=w;
  Vector3 Rim(float a)=>P(0,.27f*Mathf.Cos(a),.27f*Mathf.Sin(a));
  for(int i=0;i<24;i++){
   Tube("Rust",Rim(i*Mathf.PI/12),Rim((i+1)*Mathf.PI/12),.036f);
   if(i%6==0)Tube("Iron",Vector3.zero,Rim(i*Mathf.PI/12),.026f);
  }
  w.position=P(x,-1.64f,z);root=old;
 }
}
