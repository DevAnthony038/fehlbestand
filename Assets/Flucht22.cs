using UnityEngine;
using V=UnityEngine.Vector3;
public partial class Survey {
 public Transform slide22,guard22,false22,exit22;
 int records22,count22;
 bool stair22;
 void Reset22(){
  records22=count22=0;stair22=false;
  if(!exit22)return;
  guard22.gameObject.SetActive(false);
  Fit24(false);
 }
 string Ask22(){
  if(target.StartsWith("Lade24"))return Unlatched24(target[6]-'0')?"Schubfach schließen":"Schubfach aufziehen";
  switch(target){
   case "Schaltwerk121":return "Schaltkasten der Hofstiege";
   case "Liste22":return "Abgangsliste lesen";
   case "Kassette85":case "Auszug22":return Unlatched24(4)?Dossier85?"Schubfach schließen":"Plankassette untersuchen":"Planarchiv aufziehen";
   case "Plan22":return "Grundriss vergleichen";
   case "TorB22":return "Notausgang prüfen";
  }
  return "";
 }
 bool Use22(){
  if(Ask22()=="")return false;
  if(target.StartsWith("Lade24")){ToggleDrawer24(target[6]-'0');return true;}
  switch(target){
   case "Liste22":records22|=1;StartList24();break;
   case "Kassette85":case "Auszug22":
    if(drawerBusy24)break;
    if(!Unlatched24(4)||Dossier85)ToggleDrawer24(4);
    else Inspect61(View61.Archive);
    break;
   case "Plan22":
    if(!Dossier85)Say("Am Brett sind zwei Klemmen frei. Die Pläne liegen im Archivfach darunter.");
    else Inspect61(View61.Compare);
    break;
   default:
    if(stair22){QueueWords19("Der Notausgang zur Hofstiege ist frei.",2);break;}
    if(records22!=7){Say("Die Unterlagen der Luftwache fehlen mir noch.");break;}
    if(!Save19()){Say("Den Kontrollpunkt konnte ich nicht sichern. Noch einmal versuchen.",3);break;}
    Inspect61(View61.Release);break;
  }
  return true;
 }
 bool Choice22(float dt,bool press,bool enter,bool escape){
  if(ReadChoice26(escape,press,enter))return true;
  if(page=="Verloren"){Epilogue86(dt,enter||press);return true;}
  return false;
 }
 void Dial22(int n){slideKnob26=.188f*n;rejected24=false;count22=(count22+n+20)%20;Foley26("Marke",eye,.51f,true);}
 bool Paper22(){
  if(page=="Zahl22"){
   CounterDial24();return true;
  }
  if(page=="Wache22"||BookTurning24||page=="Auszug22"&&drawerBusy24)return true;
  if(page=="Verloren"){
   Defeat26();
   return true;
  }
  if(!page.EndsWith("22"))return false;
  ReadRegister24();
  return true;
 }
}
