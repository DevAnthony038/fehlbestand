using UnityEngine;
using V=UnityEngine.Vector3;
public static partial class Production19 {
 static void Flucht22(){
  var root=Node("Umladung / Schutzraum",null,P(20.85f,5.02f,30));
  Transform B(string mat,float x,float y,float z,float w,float h,float d,string hit="Mauer22")
   =>Box(root,mat,P(x,y,z),P(w,h,d),hit);
  foreach(var r in inherited){
   if(!r||!r.enabled)continue;
   var a=r.bounds.center;
   if(a.z>38.8f&&a.z<39.1f&&a.y>6.3f&&a.y<6.5f&&Mathf.Abs(a.x-20.85f)<.1f)Hide(r);
   if(a.y>5&&a.y<6.4f&&a.z>29&&a.z<41&&Mathf.Abs(a.x-20.85f)<8&&(r.name=="Iron"||r.name=="Wood"))Hide(r);
  }
  // Folded returns keep the pocket dark without narrowing its travel.
  foreach(float z in new[]{18.16f,19.84f})
   foreach(float x in new[]{6.353f,6.606f})
    Box(null,"Eisen",P(x,1.25f,z),P(.012f,2.50f,.124f));
  B("Estrich",0,.002f,5.46f,11,.012f,10.92f,null);
  B("Decke",0,2.9f,5.4f,11,.22f,11);

  for(int i=0;i<2;i++){
   int s=i*2-1;float z=i==0?3:7,x=s*3.85f;
   string mat=i==0?"Kalk":"Blau";
   B(mat,s*1.55f,1.4f,(z-1)/2,.24f,2.8f,z-1);
   B(mat,s*1.55f,1.4f,(z+12)/2,.24f,2.8f,10-z);
   B(mat,s*1.55f,2.56f,z,.24f,.48f,2);
   B(mat,s*5.5f,1.4f,5.5f,.22f,2.8f,11);
   foreach(float end in new[]{0f,11f,z-2.35f,z+2.35f})B(mat,s*3.5f,1.4f,end,4,2.8f,.2f);
   B("Kasten",s*1.415f,2.53f,z,.04f,.32f,1.85f,null);
   Sign(root,i==0?"Sammelstelle":"Luftschutzleitung",P(s*1.385f,2.53f,z),s*90,.109f,1.66f);
   B("Eisen",s*1.55f,1.39f,-.5f,.24f,2.78f,1);
   Counter24(root,i,x,z);
   Model(root,"Schutzkorb23",P(x,2.793f,z));

  }
  Gates24(root);Morning24(root);
  foreach(float z in new[]{2f,8.9f})Model(root,"Schutzkorb23",P(0,2.793f,z)); 
  B("Grau",0,2.58f,10.8f,3,.55f,.24f);
  B("Grau",-.75f,1.35f,12.8f,1.5f,2.7f,.2f);
  for(int j=0;j<12;j++){
   float h=(j+1)*.15f;
   B("Estrich",.74f,h/2-.03f,11.18f+j*.33f,1.52f,h+.06f,.33f);
   B("Eisen",.74f,h+.002f,11.04f+j*.33f,1.52f,.008f,.052f,null);
  }
  foreach(float x in new[]{-.12f,1.61f})B("Grau",x,1.64f,13,.22f,3.6f,4.32f);
  B(null,.74f,1.71f,16,1.58f,.18f,2);
  B("Grau",-1.55f,1.4f,11.8f,.24f,2.8f,2.1f);
  B("Decke",-.75f,2.73f,11.8f,1.52f,.16f,2.1f);
  B("Estrich",-.75f,0,11.92f,1.5f,.05f,2);
  Model(root,"Schutzkorb23",P(-.73f,2.653f,12.15f));
  game.guard22=UnityEngine.Object.Instantiate(game.patrol,root,false);
  game.guard22.localPosition=P(-.73f,.025f,11.6f);game.guard22.localRotation=Quaternion.identity;
  game.guard22.gameObject.SetActive(false);

 }
}
