using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Survey {
 public Transform[] bins19;
 int activeBin19=-1;
 float handover19;
 bool drawerOpen19;
 const float ArchRun19=1.724f;
 bool ChestMoving19=>Mathf.Abs(drawerH.position.x-(drawerOpen19?ArchRun19:0))>.0005f;
 void SeatBins19(){
  activeBin19=-1;handover19=0;
  SetupClueUV38();
  if(bins19!=null)for(int j=0;j<bins19.Length;j++)bins19[j].localPosition=new V((j-1)*.55f,.841f,.496f);
  drawerH.position=V.right*(drawerOpen19?ArchRun19:0);
 }
 string BinPrompt19(){
   if(activeBin19!=-1||ChestMoving19||patrolTime>0)return "";
   if(target=="Kistenzug")return drawerOpen19?"Durchgang schließen":"Schrank zurückschieben";
   if(!target.StartsWith("Fach")||target.Length!=5)return "";
   if(drawerOpen19)return target=="Fach2"?"Durchgang schließen":"";
   return "Fach "+binNumbers38[target[4]-48]+" ziehen";
 }
 void PullBin19(){
  var p=transform.position;
  if(p.x>18.018f&&p.x<22.15f&&p.z>=11.02f&&p.z<13.25f){
   Say("Der Schrank braucht Platz.");return;
  }
  if(target=="Kistenzug"){
   if(unlockedH){drawerOpen19=!drawerOpen19;Sound(12,new V(19.2f,-1.34f,11.56f));}
   return;
  }
  activeBin19=target[4]-48;handover19=-.126f;
  Foley26("Lade",bins19[activeBin19].position,.58f);
  if(!lineLatched)Say("Die elektrische Sperre hält. Am Fernsprecher ist eine Prüfkurbel.");
  else if(activeBin19!=2)Say("Das Fach rastet wieder ein.");
  if(running)Debug.Log("FB19 bin "+activeBin19+" line="+lineLatched+" archive="+unlockedH);
 }
 void ChestMotion19(float dt){
  if(activeBin19>=0){
    handover19+=dt;
    float t=handover19;
    bool ok=lineLatched&&activeBin19==2;
    float extension=Mathf.SmoothStep(0,1,Mathf.Clamp01(t/.36f))*Mathf.SmoothStep(1,0,Mathf.Clamp01((t-.52f)/.38f));
    bins19[activeBin19].localPosition=new V((activeBin19-1)*.55f,.841f,.496f+(ok?.298f:lineLatched?.149f:.032f)*extension);
    if(t>=.91f){
      activeBin19=-1;Sound(7,new V(19.18f,-2.16f,12.4f));
      if(ok){
       unlockedH=true;drawerOpen19=!drawerOpen19;
       Sound(12,new V(19.2f,-1.34f,11.56f));RequestStand();
      }
    }
  }
  if(!ChestMoving19)return;
  var p=transform.position;
  var old=drawerH.position.x;
  if(p.z>11&&p.z<12.97f){
    var d=p.x-(19.26f+old);
    if(drawerOpen19?d>0&&d<1.375f:d<0&&d>-1.375f)return;
  }
  float speed=.32f+.92f*Mathf.Clamp01(Mathf.Min(old,ArchRun19-old)*4.2f);
  float newX=Mathf.MoveTowards(old,drawerOpen19?ArchRun19:0,speed*dt);
  drawerH.position=V.right*newX;
  if(running&&old!=newX)CheckTrack(drawerH,newX/ArchRun19);
  if(!ChestMoving19){Sound(7,new V(19.2f+newX,-2.88f,11.56f));RequestStand();}
 }
}
