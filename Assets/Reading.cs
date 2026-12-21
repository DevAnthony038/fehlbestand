using UnityEngine;
public partial class Survey {
 GUIStyle style;
 Color ink=new Color(.14f,.135f,.105f),ivory=new Color(.91f,.875f,.76f),accent=new Color(.74f,.57f,.34f),shade=new Color(.025f,.033f,.03f,.91f);
 void Box(float x,float y,float w,float h,Color c){GUI.color=c;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=Color.white;}
 void Text(string s,float x,float y,int size,Color c,bool bold=false,bool center=false,float bounds=0){
  style.fontSize=size;style.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;style.normal.textColor=c;style.alignment=center?TextAnchor.UpperCenter:TextAnchor.UpperLeft;
  float width=bounds>0?bounds:center?930:page=="Title"?690-x:page=="Pause"?607-x:page=="End"?975-x:page=="Settings"?1130-x:page==""?1250-x:1066-x;
  var content=new GUIContent(s);
  style.wordWrap=false;
  while(style.fontSize>Mathf.Max(16,size-3)&&style.CalcSize(content).x>width-4)style.fontSize--;
  style.wordWrap=true;
  float height=style.CalcHeight(content,width)+3;
  GUI.Label(new Rect(center?x-width*.5f:x,y,width,height),content,style);
  style.wordWrap=false;
 }
 bool Button(string s,int x,int y,int w=310){
  Rect r=new Rect(x,y,w,46);bool hot=r.Contains(Event.current.mousePosition);
  Text(s,x,y,27,hot?(Input.GetMouseButton(0)?accent:Color.white):ivory,hot,false,w-10);
  return GUI.Button(r,"",GUIStyle.none);
 }
 void Curtain(){Wash25(false,.916f);}
 Vector2 lastMouse;
 void OnGUI(){
  try{ReadFrame19();}finally{if(style!=null&&!clean&&!preview26)Pointer19();}
 }
 void ReadFrame19(){
  if(style==null)style=new GUIStyle(GUI.skin.label){font=printFace,padding=new RectOffset()};
  float k=Mathf.Min(Screen.width/1280f,Screen.height/720f);
  GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-k*1280)/2,(Screen.height-k*720)/2,0),Quaternion.identity,new Vector3(k,k,1));
  if(preview26){DrawPreview26();return;}
  if(page==""&&dusk19>.01f)
   Box(-3000,-3000,8000,8000,new Color(0,0,0,dusk19*(flicker?1:.27f)));
  if(blackout>0&&page==""){Box(-3000,-3000,8000,8000,Color.black);return;}if(clean)return;
  if(BookHud26()||TouchPage26)return;
  if(page=="Saum24"){HemCard24();return;}
  if(Paper22())return;
  if(page=="Title"){Front();return;}
  if(page=="Pause"){Pause19();return;}
  if(page=="Settings"){Options();return;}
  if(page==""){
   if(wake<5){float lid=Eyelid();
    for(int x=-1280;x<2560;x+=8){
     float gap=500*(1-lid)*Mathf.Sqrt(Mathf.Clamp01(1-Mathf.Pow((x-640)/1060f,2)));
     Box(x,-1000,9,1361-gap,Color.black);Box(x,359+gap,9,1400-gap,Color.black);
    }return;}
   if(search19){MirrorOverlay19();return;}
   if(comparing){GUI.color=new Color(1,1,1,.46f);GUI.DrawTexture(new Rect(0,0,1280,720),photoTex,ScaleMode.ScaleAndCrop);GUI.color=Color.white;Text("E    Fugen vergleichen        P    Foto senken",640,655,21,Color.white,false,true);}
   if(saveBadge19>0)Text("Gesichert",1183,51,17,new Color(.87f,.82f,.7f,Mathf.Min(.86f,saveBadge19*2)),false,true,146);
   if(lampBadge25>0)InkLamp19();
   AimDot19();
   if(ttl>0){
    style.fontSize=29;style.fontStyle=FontStyle.Normal;style.wordWrap=true;style.alignment=TextAnchor.UpperCenter;
    float h=style.CalcHeight(new GUIContent(caption),956)+8;
    var line=new GUIContent(caption.Substring(0,visible));
    Rect rr=new Rect(162,666-h,956,h+12);
    style.normal.textColor=new Color(0,0,0,.63f);rr.y+=1.6f;GUI.Label(rr,line,style);
    rr.y-=1.6f;style.normal.textColor=Color.white;GUI.Label(rr,line,style);
    style.wordWrap=false;
   }
   return;
  }
  if(page=="End"){
   Curtain();
   Letterhead19("Im Freien",104,132,67,485,ivory);
   Box(107,201,393,1.3f,new Color(.787f,.669f,.456f,.619f));
   Text("Der Morgen riecht nach nasser Kohle.\nAm Drahtzaun steht die Pforte offen.",107,241,24,ivory,false,false,477);
   Text(found24?"Ein kleiner Schuh. Der andere lag bei der Wäsche.\nOb Emilie es bis hierher geschafft hat?":"Vor der Treppe liegt ein einzelner Kinderschuh.\nVon Emilie ist nichts zu sehen.",107,331,23,ivory,false,false,494);
   Text("Unter meinem Mantel knistert das Buch.\nZwölf Namen. Diesmal fehlt keiner.",107,419,24,ivory,false,false,473);
   if(Button("Neu beginnen",107,561,209))ResetGame();
   if(Button("Beenden",331,561,152))Quit();
   return;
  }
  Box(-3000,-3000,7200,7200,new Color(.01f,.018f,.015f,.68f));
  if(SheetH()||PressureSheet())return;bool map=page=="Plan"||page=="Section";
  GUI.DrawTexture(new Rect(140,32,1000,640),page=="Plan"?revision:folio);
  if(page=="Section")Schnittblatt19();
  if(!map){
   Box(210,119,853,2,ink);
   Text(page=="Brief"?"07    /    FELDPOST":page=="Field"?"13    /    FELDNOTIZ":page=="Tag"?"13    /    NACHTWACHE":page=="Carbon"?"13    /    DURCHSCHLAG":"17   /   "+(page=="Stores"||page=="Filter"||page=="Pump"?page=="Stores"?"AUSGABESCHEIN":"SPERRZETTEL":page=="Record"?"WACHBUCH    /    01":page=="Plant"?"PRÜFKARTE    /    06":page=="Photo"?"WARTUNG    /    14. JUNI 1943":page=="Note"?"ÜBERGABE    /    18. APRIL 1945":"BELEGUNG    /    U1"),217,79,24,ink,true);
  }
  if(map){
   if(page=="Plan"&&aligned){
    Box(160,533,960,122,shade);
    Text(annotation==""?"Welche Raumnummer fehlt auf der Ostseite?":annotation,640,546,20,ivory,false,true);
    for(int i=1;i<=3;i++)if(Button("0"+(2*i),365+180*i-150,592,110))MarkPlan(2*i);
   }
   Text("E    /    Schließen",640,678,18,ivory,true,true);
  }else if(page=="Stores"||page=="Filter"||page=="Pump"){
   Text(page=="Stores"?"02    /    Gerätelager":page=="Filter"?"03    /    Krankenstube":"05    /    Mannschaft",220,167,34,ink,true);
   Text(page=="Stores"?
    "14. April 1945     Ausgabe an die Krankenstube\n\n12 Wolldecken, gestempelt. Eine Kinderdecke ohne Nummer,\nblau eingefasst. Privatbesitz der E. Winter.\n\nÜbernommen am 14. IV. um 8 Uhr.\n\nSchwester Johanna Reuter":
    page=="Filter"?
    "19. April 1945     Druckprobe\n\nIm zweiten Rücklauf zieht es noch. Habe einen Papierstreifen\nvor das Gitter gehalten. Er hob sich in kurzen Abständen.\n\nDie Leitung aus dem Untergeschoss ist also noch offen.":
    "19. April 1945     Nachtrag\n\nDie Pumpe wurde gestern ausgebaut. Klopfen ist nach wie vor\nzu hören. Der Schacht mündet unter der alten Treppe.\nIm neuen Plan fehlt sie.",220,245,22,ink);
   Text("PLOMBE UNVERSEHRT",221,559,19,new Color(.325f,.248f,.158f),true);
  }else if(page=="Field"||page=="Tag"||page=="Carbon"){
   Text(page=="Tag"?"Behandlungsschein     /     20. April 1945":page=="Field"?"Montagezettel     /     21. April 1945":"Zweite Liste     /     Durchschlag",222,164,32,ink,true);
   Text(page=="Tag"?"Winter, Emilie     /     Raum 13     /     Bett 7\n\nFuß neu verbunden, Fieber gesunken. Kann mit Stütze gehen.\nDie Decke liegt im Spind bei den Briefen.\n\nNicht noch einmal auf die Sammelstelle schicken!\nSie haben dort ihren Namen gestrichen.    J. R.":
    page=="Field"?"Die Abluft ist seit dem Umbau verschweißt.\nDas Seil des Schiebers läuft auf der Spindel RÜCKLUFT.\n\nDie zweite Liste habe ich am Luftverteiler gelassen.\n\nDer Wachposten hört jeden Schlag an der Leitung.\nDie Kurbel nicht mit Gewalt ansetzen.":
    "21. April 1945     04.05 Uhr     Versorgungsschacht\nWinter, Emilie   /   zur Lastenbühne begleitet.\nDie blaue Decke mitgegeben.   J. R.\n\nPrüfung R 17     /     Vermerk des Maschinisten\nZULUFT     Fünf Zweige, zwei gesperrt. Nur offene einstellen.\nRESERVE     Je gesperrtem Zweig eine Stellung. Bügel ziehen.\n\nErst Kupplung einrücken, dann Motor anlassen, Bremse lösen.",222,234,22,ink);
  }else if(page=="Brief"){
   Text("Für Emilie     /     9. April 1945",222,170,32,ink,true);
   Text("Liebe Milli,\n\nich habe Dir die kleine Decke geschickt. An der blauen Kante\nfehlen zwei Stiche. Genau dort hat Paul seinen ersten Zahn\nausprobiert. Lass die Stelle bitte so.\n\nFalls Du wieder laufen kannst, komm zum alten Stellwerk.\nIch warte jeden Morgen beim ersten Licht.\n\nDeine Lotte\n\n[Am Rand]   Gleiche Naht am Rost von Bett 7. Nur im Spiegel zu sehen.   J.",222,217,21,ink);
  }else if(page=="Record"){
   Text("Wachablösung     /     Nacht zum 21. April 1945",222,170,32,ink,true);
   Text("18.00     Schlüsselbund und Dienstbuch übernommen.\n\n22.00     SS-Unterscharführer Merten zur Bewachung von\n             Raum 13 abgestellt. Ablösung nur auf Befehl.\n\n02.00     Die Schwester verlangt zum dritten Mal den Schlüssel.\n             Sie hat die Namen einzeln abgeschrieben.\n\n03.30     Keine Ablösung erschienen.",222,247,22,ink);
  }else if(page=="Plant"){
   Text("Schaltfolge bei Notbetrieb     /     06",222,173,32,ink,true);
   Text("Tür 04 offen halten. Das Gegengewicht muss entlastet sein.\n\nZuerst Licht auf die Treppe geben. Bevor die Lüftung anläuft,\ndas Wasser aus dem Schacht pumpen. Der Aufzug kommt zuletzt.\n\nBei Überlast fallen alle vier Schalter zurück.\nErst wenn alle Zeiger ausschlagen, den Riegel an V / 2 ziehen.",222,249,23,ink);
  }else if(page=="Photo"){
   // Enlarge the original print in place, keeping the three actual handles together.
   float close=Mathf.SmoothStep(0,1,photoFocus25),span=1-.713f*close;
   GUI.DrawTextureWithTexCoords(new Rect(275,137,730,456),photoTex,new Rect(.009f*close,.372f*close,span,span));
   Text("OSTWAND     /     PRÜFSTELLUNG     /     9 – 8 – 7",640,600,17,ink,true,true);
  }else if(page=="Note"){
   Text("Räumungsmeldung     /     18. April 1945",223,168,32,ink,true);
   Text("Das Untergeschoss wurde um 16 Uhr vollständig geräumt.\nZurückgebliebene Personen: keine.\n\nSchrank über den Zugang 04 schieben. Altes Schild belassen.\nTreppenlauf aus der Reinzeichnung entfernen.\n\nVerteilerfeld unter der roten Leitung mit Drehverschluss\nsichern. Übrige Felder vernieten.",223,248,23,ink);
   Text("gez. K. MERTEN     /     Ausfertigung C",223,558,21,new Color(.325f,.248f,.158f),true);
  }else{
   Text("Bestandsbuch     /     Untergeschoss",222,166,34,ink,true);
   Text("18. April 1945     Zwölf Betten, zwölf Decken, Raum leer.\n                          Abgang bestätigt.     K. Merten",222,241,24,ink);
   Text("20. April 1945     Verbandszeug an Bett 7 ausgegeben.\n                          Ausgabe auf gesondertem Blatt geführt.\n                          Durchschrift in Fach 13.     J. R.",222,393,23,ink);
   Text("Nordwand   /   Fach 13 mit der Rückenklammer ziehen.",222,544,23,new Color(.325f,.248f,.158f),true);
  }
  if(!map)Text(page=="Carbon"?"E    Durchschlag mitnehmen       Esc    Liegen lassen":page=="Photo"?"E    Schließen       Rechte Maustaste    Näher ansehen       P    Im Gang hochhalten":page=="Ledger"?"E    Bestandsbuch mitnehmen":"E    /    Schließen",640,678,18,ivory,true,true);
 }
}
