using UnityEngine;
public partial class Survey{
 public Transform fileRack,shutter,valve;
 bool collected,filing,venting;
 float fileTime,gateTime;
 void ClearRecords(){
  collected=filing=venting=false;fileTime=gateTime=0;
  fileRack.position=shutter.position=Vector3.zero;valve.rotation=Quaternion.identity;
 }
 void TakeLedger(){
  Open("");
  if(collected)return;
  collected=true;
  Say("Fach 13. Die mittlere Schublade an der Nordwand.",5);
  stuck=0;
 }
 void MoveRecords(float dt){
  if(!collected&&!filing)return;
  Vector3 p=transform.position;
  if(filing&&fileTime<1){
   if(return100>0){
    return100=Mathf.Max(0,return100-dt);Position100();
    if(return100==0)Foley26("Lade",drawer83.position,.56f);
    return;
   }
   if(p.z>19.83f&&p.z<21&&p.x<15.9f){Say("Ich muss dem Schrank Platz machen.",1);return;}
   fileTime=Mathf.Min(1,fileTime+dt/2.45f);
   fileRack.position=Vector3.left*1.57f*Mathf.SmoothStep(0,1,fileTime);
   Roll100();if(running)CheckTrack(fileRack,fileTime);
   if(fileTime==1)Sound(13,fileRack.GetChild(0).position);
  }
  if(venting&&gateTime<1){
   if(p.x>16.26f&&p.x<17.16f&&p.z<24.9f){Say("Ich stehe zu nah am Schieber.",1);return;}
   gateTime=Mathf.Min(1,gateTime+dt/2);
   valve.rotation=Quaternion.Euler(135*Mathf.SmoothStep(0,1,gateTime*3),0,0);
   shutter.position=Vector3.back*1.71f*Mathf.SmoothStep(0,1,(gateTime-.18f)/.82f);
   if(running)CheckTrack(shutter,gateTime);
   if(gateTime==1)Sound(13,shutter.GetChild(0).position);
  }
 }
 string Further(){
  if(!filing)return "Im Bestandsbuch steht Fach 13. Mit Blick zum Tisch liegt die mittlere Schublade links von mir.";
  if(!venting)return "Auf dem Montagezettel steht, welches Handrad den Schieber hebt. Ich suche die Rückluft.";
  return "Der Durchschlag liegt auf dem Tisch hinter den beiden Lufträdern.";
 }
}
