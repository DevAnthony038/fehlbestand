using UnityEngine;
using V=UnityEngine.Vector3;
public partial class Survey{
 public Transform shelfH,drawerH,tripH,plugH;
 public Transform[] posts19;
 int pulled19=-1;
 float spring19;
 void PullPost(int i,float value){
  if(posts19==null||i>=posts19.Length||i<0||!posts19[i])return;
  posts19[i].localPosition=new V((i-1)*.54f,1.057f,.438f+value*.066f);
 }
 bool hasPlug;
 Vector3 plugHome=new Vector3(19,-2.005f,16.09f);
 bool assigned,lineLatched,unlockedH,releasedH;
 int jackH=-1;
 public Transform telephoneKey19,flap19,phoneCard19;
 float ring19;
 bool cardRead19;
 void ResetH(){
  if(!shelfH)return;ResetPatrol();
  for(int i=0;i<3;i++)PullPost(i,0);pulled19=-1;spring19=0;
  assigned=lineLatched=unlockedH=releasedH=false;jackH=-1;
  bookOpen19=false;SeatBooks19();drawerOpen19=false;SeatBins19();SeatTransport26();hasPlug=false;plugH.position=plugHome;plugH.gameObject.SetActive(true);var hit=plugH.GetComponent<BoxCollider>();if(hit)hit.enabled=true;else{hasPlug=true;plugH.gameObject.SetActive(false);}
  ring19=0;cardRead19=false;MovePhone19(2);
 }
 void MovePhone19(float dt){
  ring19=Mathf.MoveTowards(ring19,0,dt);
  if(telephoneKey19)telephoneKey19.localRotation=Quaternion.Euler(360*Mathf.SmoothStep(0,1,1-ring19/.61f),0,0);
  if(flap19)flap19.localRotation=Quaternion.RotateTowards(flap19.localRotation,Quaternion.Euler(lineLatched?-132:0,0,0),dt*233);
  if(phoneCard19)phoneCard19.gameObject.SetActive(lineLatched);
 }
 void SlideH(float dt){
  MovePhone19(dt);TransportTick26(dt);
  if(pulled19>=0){
   spring19+=dt;
   var k=Mathf.Clamp01(spring19*8);
   if(!assigned)k=Mathf.Min(k,Mathf.Clamp01((.44f-spring19)*6));
   PullPost(pulled19,Mathf.SmoothStep(0,1,k));
   if(spring19>=.44f)pulled19=-1;
  }
  BookMotion19(dt);
  ChestMotion19(dt);
 }
 string PromptH(){
  if(BookPrompt19()!="")return BookPrompt19();
  if(target.StartsWith("Trage")&&!releasedH)return "Transportmarke wenden";
  switch(target){case "Schein":return "Krankenschein lesen";
   case "Vermerk":case "Dienst":case "Auftrag":case "Bestand":case "Abzug":return "Blatt lesen";
   case "Stecker":return hasPlug?"":"Stecker nehmen";
   case "Ruf":return lineLatched?"Kontakt eingerastet":"Prüfkurbel drehen";
   case "Melder":return lineLatched?"Prüfkarte lesen":"";
   case "Freigabe":return releasedH?"Aufzug freigegeben":"Hebel ziehen";
  }
  if(target.StartsWith("Posten")&&!assigned)return "Posten zuteilen";
  if(target.StartsWith("Leitung")&&!lineLatched)return "Stecker setzen";
  if(BinPrompt19()!="")return BinPrompt19();
  return "";
 }
 bool UseH(){
  if(PullBook19())return true;
  if(PromptH()=="")return false;
  if(target=="Ruf"&&(ring19>0||lineLatched))return true;
  if(target=="Freigabe"){
   if(releasedH||leverTime26>0)return true;
   leverTime26=.68f;Foley26("Last",tripH.position,.61f);
  }else if(!target.StartsWith("Trage"))Sound(7,eye+cam.transform.forward);
  if(target=="Abzug")carbonRead=true;
  if(target=="Schein")slipRead=true;
  if(target.StartsWith("Trage")){
   if(leverTime26>0)return true;
   int i=target[5]-48;carriers^=1<<i;transportTime26=.4f;
   Foley26("Marke",tagsI[i].position,.58f);
   return true;
  }
  if(target=="Stecker"){hasPlug=true;plugH.GetComponent<BoxCollider>().enabled=false;plugH.gameObject.SetActive(false);Say("Fernsprechstecker aufgenommen.");}
  else if(target.StartsWith("Posten")){
   PullPost(pulled19,0);pulled19=target[6]-48;spring19=0;
   assigned=target=="Posten1";
   if(assigned){Sound(7,new V(16,-2,14));Say("Hinter den Büchern hat etwas nachgegeben.");}else Say("Doppelt belegt. Der Riegel springt zurück.");
  }else if(target.StartsWith("Leitung")){
   if(!hasPlug){Say("Die Buchse ist leer. Wo liegt der Stecker?");return true;}
   jackH=target[7]-48;plugH.gameObject.SetActive(true);plugH.position=new V(19+.55f*jackH,-1.47f,16.666f);
  }else if(target=="Ruf"){
   if(lineLatched||ring19>0)return true;
   ring19=.61f;
   if(jackH!=1)Say(jackH<0?"Keine Leitung angeschlossen.":"Der Kontakt bleibt offen. Wo war die Ablösung eingeteilt?");
   else{
     lineLatched=true;
     Sound(15,new V(19.55f,-1.47f,16.71f));
     Say("Ein Relais klickt. Oben ist eine Karte zum Vorschein gekommen.");
     if(running)Debug.Log("FB19 local relay latched, no speech source");
   }
  }else if(target=="Melder"){
   cardRead19=true;Open(target);
  }else if(BinPrompt19()!=""){
   PullBin19();
  }else if(target=="Freigabe"){
   if(!unlockedH||!lineLatched||!assigned){Say("Der Sperrkontakt ist offen.");return true;}
   if(!releasedH&&patrol){Reconcile();}
   else if(!releasedH){releasedH=true;Say("Aufzug freigegeben. Zurück zur Registratur.");}
  }else Open(target);
  if(running)Debug.Log("U1 "+target+" assigned="+assigned+" connected="+lineLatched+" card="+cardRead19+" archive="+unlockedH+" released="+releasedH);
  return true;
 }
 bool SheetH(){
  string title,body;
  switch(page){
   case "Vermerk":title="Verschlußsache    /    Beschlagnahmte Unterlagen";body="18. April 1945      17.45 Uhr\n\nNach Dienstschluß sind alle Abgänge unter Null zu führen.\nDurchschläge und Übergabescheine einziehen.\nDie Sonderfahrt bleibt außer Ansatz.\n\nSS-Unterscharführer Merten\n\n[Am Rand, mit Bleistift]   Ich habe die zweite Lage behalten.    R.";break;
   case "Schein":title="Krankenschein   /   Station U 1";body="Amtsmeldung ab 18 Uhr: Kein Abgang.\n\nA   18.20    Klein      zum Aufzug\nB   19.05    Lenz       zurück auf Station\nC   21.30    Maas      zum Aufzug\nD   00.40    Ebert      zum Aufzug\n\nJe Trage eine Decke. Abgleich mit Durchschrift.";break;
   case "Melder":title="Prüfkarte    /    Ausgabe bei Leitungsstörung";body="Fernleitung unterbrochen. Ortsprüfung über Kurbel.\nDie Amtsleitung bleibt bis auf Weiteres gesperrt.\n\nFreigabe am Materialschrank\nLagerbuch und letzte Durchschrift vergleichen.\nNur das Fach mit dem Fehlbestand ziehen.\n\n18. April 1945      gez. Reuter";break;
   case "Dienst":title="Dienstplan   /   Nacht zum 19. April";body="Küche                  Kesselhaus             M. Dietz\nLazarett               Station U 1             E. Roth\nWache                 Tor Nord                 F. Rehm\n\nPrüfstecker an den Dienstort der fehlenden Kraft setzen.";break;
   case "Auftrag":title="Laufzettel   /   Ablösung";body="22.10 Uhr      Dietz übernimmt den Kessel.\n22.15 Uhr      Rehm am Nordtor eingetroffen.\n22.20 Uhr      [ Eintrag gestrichen ]\n\nFehlenden Posten am Verteiler nachtragen.\n\nRoth, der Schlüssel liegt bei den abgegebenen Sachen.\nWie früher. Den Ring am Buchrücken vorziehen.   E.";break;
   case "Bestand":title="Lagerbuch    /    18. April, 18 Uhr";body="Mull                        14 Rollen\nSchienen                  6 Paar\nDecken                   11 Stück\n\nUntergeschoss geräumt. Keine Ausgabe mehr.";break;
   case "Abzug":title="Durchschrift    /    19. April, 1 Uhr";body="Mull                        17 Rollen\nSchienen                  6 Paar\nDecken                     8 Stück\n\nDrei für die Tragen. Roth wartet unten.    E.";break;
   default:return false;
  }
  GUI.DrawTexture(new Rect(140,32,1000,640),folio);Text(title,216,105,31,ink,true);Box(216,160,830,2,ink);Text(body,216,208,25,ink);Text("U 1     /     MELDESTELLE",216,525,20,new Color(.5f,.12f,.08f),true);Text("E    Schließen",823,570,18,ink);return true;
 }
}

