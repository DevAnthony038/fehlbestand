using UnityEngine;
using System;
using V=UnityEngine.Vector3;

public partial class Survey:MonoBehaviour {
 public Font printFace; public Transform toggle;
 public Camera cam;
 public Texture2D revision,elevation,folio;
 public Transform locker,door,panel,catchBar;
 public Renderer wallPrint;public Material stencil;
 void RefreshType(Font f){if(f&&f==blackletter&&frakturInk)frakturInk.mainTexture=f.material.mainTexture;if(f!=printFace)return;stencil.mainTexture=f.material.mainTexture;}
 void OnDestroy(){if(!running){Time.timeScale=1;AudioListener.pause=false;} Font.textureRebuilt-=RefreshType;}
 CharacterController motor;
 Emulsion film;
 float yaw=-17,pitch=2,velocity,travel,clock,hold,sens=2,volume=.72f,ttl,stuck;
 int grain=2,phase;
 bool torch,photo,section,note,tested,reported;
 string page="Title",back,target="",caption="";
 Texture2D photoTex;
 float photoFocus25;
 V eye=>cam.transform.position;
 Fluegel[] leaves;
 Fluegel facing;
 void Start(){
  leaves=UnityEngine.Object.FindObjectsByType<Fluegel>(FindObjectsInactive.Exclude);
  Font.textureRebuilt+=RefreshType;RefreshType(printFace);if(blackletter)RefreshType(blackletter);
  motor=GetComponent<CharacterController>();film=cam.GetComponent<Emulsion>();
  Application.targetFrameRate=100;QualitySettings.vSyncCount=0;QualitySettings.antiAliasing=2;
  var variation=new MaterialPropertyBlock();
  foreach(var zone in gameObject.scene.GetRootGameObjects())foreach(var rend in zone.GetComponentsInChildren<MeshRenderer>()){
   var m=rend.sharedMaterial;
   if(m&&m.HasProperty("_Seed26")&&m.GetFloat("_Age26")>0){
    var start=rend.transform.position;
    variation.Clear();
    variation.SetFloat("_Seed26",Mathf.Floor(start.x+start.z*.2f));
    rend.SetPropertyBlock(variation);
    variation.Clear();
   }
   if(!m||m.shader.name!="Archive/Surface"||m.GetFloat("_Kind")!=2)continue;
   var pos=rend.transform.position;
   variation.SetVector("_Wear",new Vector4(Mathf.Repeat(pos.z*.373f+pos.x*.339f,1),Mathf.Repeat(pos.z*.811f+pos.y*.257f,1),0,0));
   rend.SetPropertyBlock(variation);
  }
  if(Array.IndexOf(Environment.GetCommandLineArgs(),"-surveyQA")<0)Prefs(false);
  Light19();FitLamp();InstallSelectors();PrepareEscape();InitAudio();Capture();ResetGame();Open("Title");BeginRun();hasSave19=Read19()!=null;OpenPreview26();
 }
 void Capture(){
  var rig=new GameObject("Wartungsaufnahme 1943");
  var c=rig.AddComponent<Camera>();c.enabled=false;c.fieldOfView=69;
  c.transform.SetPositionAndRotation(new V(-1.36f,1.56f,11.42f),Quaternion.Euler(4,80,0));
  const int w=2208,h=1380;
  var rt=RenderTexture.GetTemporary(w,h,24);var old=RenderTexture.active;
  try{
   // Use the very same detents as the test lever. No symbols or solution strip are painted over the photograph.
   locker.position=V.forward*2.08f;door.position=hatchRun;
   for(int j=0;j<3;j++)knobs[j].localRotation=Quaternion.Euler(90*pruefung25[j],0,0);
   c.targetTexture=rt;c.Render();RenderTexture.active=rt;
   photoTex=new Texture2D(w,h,TextureFormat.RGB24,true);photoTex.ReadPixels(new Rect(0,0,w,h),0,0);
   var pix=photoTex.GetPixels32();var rnd=new System.Random(87);
   for(int i=0;i<pix.Length;i++){
    var p=pix[i];int g=Mathf.Clamp((p.r+2*p.g+p.b)*34/100+18+rnd.Next(-8,8),14,239);
    pix[i]=new Color32((byte)(g+10),(byte)g,(byte)(g*.86f),255);
   }
   photoTex.SetPixels32(pix);photoTex.Apply(true,true);wallPrint.material.mainTexture=photoTex;
  }finally{
   locker.position=door.position=V.zero;
   for(int j=0;j<3;j++)knobs[j].localRotation=Quaternion.identity;
   RenderTexture.active=old;c.targetTexture=null;RenderTexture.ReleaseTemporary(rt);Destroy(rig);
  }
 }
 void ResetGame(){ResetProps26();Reset22();ResetFeet24();events19.Clear();needSave19=false;saveBadge19=0;lastAuto19=0;saveError19="";HandsHome();ResetH();ResetWater19();
  foreach(var leaf in leaves)leaf.Restore(false);
  ResetWest19();
  cam.transform.localPosition=V.up*1.59f;ReturnLamp();pending.Clear();stroke=0;Array.Clear(stops,0,3);TurnControls(1);caption="";visible=0;focusIndex=0;
  motor.enabled=false;transform.position=new V(-.56f,.012f,7.56f);motor.enabled=true;
  moving=null;hatchOpen=panelOpen=false;nextDrop=.291f;lastFall=-6;splashes=0;slide=0;yaw=-50;pitch=2;velocity=travel=clock=hold=ttl=stuck=0;phase=0;
  photo=section=note=tested=reported=torch=false;
  locker.position=door.position=panel.position=V.zero;
  catchBar.localRotation=Quaternion.identity;Look();Open("");
  ClearRecords();powerTime=-1;powerStage=0;SetSwitch(true);ResetEscape();
 }
 void Look(){transform.rotation=Quaternion.Euler(0,yaw,0);cam.transform.localRotation=Quaternion.Euler(pitch,0,0);}
 void Open(string s){
  if(s!="Photo")photoFocus25=0;
  if(page=="Settings"&&!running&&string.IsNullOrEmpty(folder))Prefs(true);
  if(s==""){target="";cam.fieldOfView=68;}
  if(page=="Photo"&&s==""&&photo&&!aligned)Say("Mit P kann ich die Aufnahme im Gang hochhalten.");
  Sprung25(s);page=s;hold=0;Focus19();
  if(s!="Verloren")Shader.SetGlobalFloat("_Loss26",0);
  if(page=="")ignoreClick19=Time.frameCount+1;else DrawHands19(0);
  if(InTitle){TitlePose19();if(score&&!score.isPlaying)score.Play();}else if(s!="Pause"&&s!="Settings"&&s!="")cam.fieldOfView=68;
  if(!running)AudioListener.pause=(s=="Pause"||s=="Settings"&&back=="Pause");
  if(running)Debug.Log("PAGE "+s+" stage "+phase);
 }
 int visible,focusIndex;
 bool typing=true,flicker=true;
 float letters;
 readonly System.Collections.Generic.HashSet<string> events19=new();
 void Say(string s,float t=4){
  if(string.IsNullOrEmpty(s)||!events19.Add(s))return;
  QueueWords19(s,t);
 }
 void QueueWords19(string s,float t){
  if(ttl>0){
   if(s==caption)return;
   foreach(var q in pending)if(q.text==s)return;
   if(pending.Count>=2)pending.Dequeue();
   pending.Enqueue((s,t));return;
  }
  visible=0;letters=0;
  caption=s;ttl=t+(typing?s.Length*.036f:0);
 }
 void TypeLog(float dt,bool skip){
  if(ttl<=0)return;
  if(skip||!typing){visible=caption.Length;return;}
  if(visible>=caption.Length)return;
  float rate=visible>0&&",.?".Contains(caption[visible-1].ToString())?7:29+6*Mathf.Sin(visible*4.2f);
  letters+=dt*rate;
  int i=Mathf.Min((int)letters,caption.Length);
  if(i>visible&&!char.IsWhiteSpace(caption[i-1]))Letter();
  visible=i;
 }
 void Choose(int n){
  if(n==0){
   if(hasSave19&&!running){newConfirm19=true;focusIndex=0;return;}
   ResetGame();
  }
  if(n==3){Load19();return;}
  if(n==4){newConfirm19=false;focusIndex=0;return;}
  if(n==5){newConfirm19=false;ResetGame();return;}
  if(n==1){back="Title";Open("Settings");}
  if(n==2)Quit();
 }

 string Hint(){if(shelfH&&phase>=6&&!releasedH)return !assigned?"Meldestelle am Treppenfuß. Wer fehlt auf dem Laufzettel?":!bookOpen19?"Am Ende des Laufzettels steht, in welchem Band der Schlüssel liegt.":!lineLatched?"Hinter dem Regal die Leitung zum Dienstort der fehlenden Kraft prüfen.":"Die beiden Bestände vergleichen. Was wurde ausgegeben?";
  if(ride==1)return stair22?"Durch die geöffnete Schleuse und über die Hofstiege ins Freie.":(records22&1)==0?"Links in der Sammelstelle liegt das Abgangsbuch.":(records22&2)==0?"Für das mittlere Fach der Leitung zählt jede Person, auch das Kind.":(records22&4)==0?"Den Nachtrag mit der Lichtpause auf dem Schreibtisch vergleichen.":"Die Lage der Türen ist auf der Pause vertauscht. Zwei Stifte kennzeichnen die Hofstiege.";
  if(copy&&reveal==0)return "Am Verteiler Zuluft auf 3 und Reserve auf 2 stellen. Dann den Prüfbügel ziehen.";
  if(copy)return contacts==3?"In die Lastenbühne treten und FAHRT drücken.":"Erst die Kupplung einrücken, dann den Motor einschalten und die Bremse lösen.";
  if(collected)return Further();
  if(phase==0&&!photo&&!tested)return "In der Wache 01 hängt ein Foto über dem Schreibtisch.";
  if(phase==0)return "Auf dem Foto ist die Wartungstür offen. Wie stehen die drei Messingzeiger? Danach den Hebel ziehen.";
  if(phase<=2||phase==4&&!hatchOpen)return "Die Stahltür hinter dem Spind mit E öffnen.";
  if(phase<5&&!section&&!note)return "In der Werkstatt 04 den Schnitt und die Räumungsmeldung lesen.";
  if(phase<5&&gridStep26<4)return "In 06 die Prüfkarte gegenüber der Schaltwand lesen. Die vier Stromkreise in der richtigen Folge zuschalten.";
  if(phase<5)return "In der Verteilung 06 der roten Leitung zu E-2 folgen. Den Messingriegel rechts drehen.";
  if(!panelOpen)return "E-2 mit dem Messingriegel wieder zur Seite schieben.";
  return "Hinter E-2 absteigen. In der Registratur liegt das rote Bestandsbuch.";
 }
 string Prompt(){var service=ServicePrompt26();if(service!="")return service;if(Ask22()!="")return Ask22();if(WestPrompt19()!="")return WestPrompt19();if(PressurePrompt()!="")return PressurePrompt();if(PromptH()!="")return PromptH();
  switch(target){
   case "Lampenfach":return LockerBusy26?"":lockerOpen26?"Lampenfach schließen":"Lampenfach öffnen";
   case "Filterwand":return "Zuluft prüfen";
   case "Toggle":return powerTime<0?"Strom einschalten":"";
   case "Supply":case "Spare":return reveal>0?"":target=="Supply"?"Zuluft weiterstellen":"Reserve weiterstellen";
   case "Blind":return reveal>0?"":"Prüfbügel ziehen";
   case "Lift0":case "Lift1":case "Lift2":return contacts==3?"":new[]{"Bremse lösen","Motor anlassen","Kupplung einrücken"}[target[4]-48]; case "Ascent":return ride>0||ascending?"":"Lastenbühne starten";
   case "Index":return "Karteischublade prüfen";
   case "File":return filing?"Fach 13":"Fach 13 ziehen";
   case "Field":return "Montagezettel lesen";
   case "Brief":return "Brief aus Spind 7 lesen";
   case "Stores":return "Ausgabeschein lesen";
   case "Tag":return "Behandlungsschein lesen";
   case "Gate":return "Gestrichene Nummer ansehen";
   case "Return":case "Exhaust":return "Handrad drehen";
   case "Carbon":return "Durchschlag lesen";
   case "Vent":return "Am Gitter lauschen";
   case "Record":return "Wachbuch lesen";
   case "Plant":return "Prüfkarte lesen";
   case "Plan":return "Planfassung C ansehen";
   case "Photo":return "Foto betrachten";
   case "Note":return "Räumungsmeldung lesen";
   case "Section":return "Schnitt B lesen";
   case "Dial0":case "Dial1":case "Dial2":return phase==0?"Steller drehen":"";
   case "Prueflampe":return "Prüflampe nehmen";
   case "Test":return phase==0?"Prüfhebel ziehen":"";
   case "Türblatt":return !facing||facing.Busy?"":facing.open?"Tür schließen":"Tür öffnen";
   case "Locker":return "";
   case "Hatch":return moving?"":hatchOpen?"Wartungstür schließen":"Wartungstür öffnen";
   case "Cover":return moving?"":panelOpen?"E-2 schließen":phase==6?"E-2 erneut öffnen":"E-2 prüfen";
   case "Catch":return moving?"":panelOpen?"E-2 schließen":"Messingriegel drehen";
   case "Seal":return "Sperrzettel lesen";
   case "Fixed":return "Halterung prüfen";
   case "Ledger":return "Letzten Eintrag lesen";
   
  }
  return "";
 }
 void Use(){if(UseService26())return;if(Use22())return;if(UseWest19())return;if(PressurePrompt()!=""){Transfer19();return;}if(UseH())return;
  switch(target){
   case "Lampenfach":if(!LockerBusy26){lockerOpen26=!lockerOpen26;Foley26("Marke",lockerDoor26.position);}break;
   case "Filterwand":Say("Hinter den Lamellen läuft ein Gebläse. Die Luft kommt von oben.");break;
   case "Supply":case "Spare":case "Blind":OperateRegler();break;
   case "Lift0":case "Lift1":case "Lift2":LiftContact(target[4]-48);break; case "Ascent":StartCar();break;
   case "Index":Say("Zugenagelt. Nur der mittlere Griff ist blank gerieben.");break;
   case "File":
    if(!collected)Say("Eine Klammer unter dem Griff. Sie hat die Breite eines Buchrückens.");
    else if(!filing){filing=true;Sound(3,fileRack.GetChild(0).position);Say("Der Buchrücken passt in die Klammer. Der ganze Schrank bewegt sich.");}break;
   case "Brief":case "Stores":case "Field":case "Tag":case "Carbon":Open(target);break;
   case "Gate":Say("Raum 13 ist durchgestrichen. Ein Drahtseil führt zu den Handrädern.");break;
   case "Exhaust":Sound(15,eye);Say("Abluft. Die Spindel ist verschweißt.");break;
   case "Return":if(!venting){venting=true;Sound(12,valve.position);Say("Das Seil spannt sich. Der Rücklauf zieht den Schieber auf.");}break;
   case "Vent":Say("R 17. Die Prüfwerte müssen auf dem Durchschlag stehen.");break;
   case "Toggle":if(powerTime<0){powerTime=0;SetSwitch(false);switchTime26=.378f;toggle.localRotation=Quaternion.Euler(0,0,toggle.name=="Drehknauf"?42:34);Foley26("Griff",toggle.position,.648f);}break;
   case "Photo":photo=true;Open(target);break;
   case "Section":section=true;Open(target);break;
   case "Note":note=true;Open(target);break;
   case "Record":case "Plant":case "Plan":Open(target);break;
   case "Ledger":OpenBook26(false);break;
   case "Seal":Sound(2,eye+cam.transform.forward);Open(sealTag);break;
   case "Fixed":Say("Zwei Reihen Nieten. Hier bewegt sich nichts.");break;
   case "Cover":if(phase==6){BeginMove(panel);break;}Say("E-2. Unten ist ein Spalt. Rechts sitzt ein Messingriegel.");break;
   
   case "Dial0":case "Dial1":case "Dial2":case "Test":TryRail();break;
   case "Prueflampe":CollectLamp();break;
   case "Türblatt":if(facing&&facing.Use(transform.position))Sound(7,facing.handle.position);break;
   case "Hatch":if(phase>=2)BeginMove(door);break;
   case "Catch":if(phase==4&&hatchOpen&&(!section||!note)){Say("Zwei Gegenmarken am Riegel. Ich brauche den Schnitt und die Räumungsmeldung aus 04.");break;}
    if(phase==4&&hatchOpen&&levelWheel19!=null&&levelWheel19.Length==3&&!balanced19){Say("Der Zug ist noch unter Last. In 04 steht die Anweisung für das Gegengewicht.");break;}
    if(phase==4&&hatchOpen&&gridStep26<4){QueueWords19("Der Riegel bekommt keinen Strom. Die Prüfkarte hängt an der Wand gegenüber den vier Schaltern.",4);break;}
    if(phase==6||phase==4&&hatchOpen)BeginMove(panel);
    else Say("Das Seil sitzt fest. Auf der Sperre steht 04. Was ist mit der Wartungstür?");break;
  }
 }
 static readonly V doorSpot=new V(2.4f,1,12);
 Transform moving;
 bool hatchOpen,panelOpen,closing;
 static readonly V hatchRun=V.forward*1.68f,panelRun=V.back*1.658f;
 V Stroke(Transform t)=>t==locker?V.forward*2.08f:t==door?hatchRun:panelRun;
 bool Obstructed(Transform t){
  V p=transform.position;
  if(t==locker)return p.x>.68f&&p.z>12.85f&&p.z<15.34f;
  float x=t==door?2.4f:6.48f;
  float z=t==door?p.z-12:19-p.z;
  return Mathf.Abs(p.x-x)<(t==panel?.91f:.54f)&&z> -1.21f&&z<2.96f;
 }
 void BeginMove(Transform t){
  if(moving)return;
  closing=t==door?hatchOpen:t==panel&&panelOpen;
  moving=t;slide=0;
  if(t==locker)phase=1;
  else if(t==door&&phase==2)phase=3;
  else if(t==panel&&phase==4)phase=5;
  V pos=t==panel?new V(6.5f,1,19):doorSpot;
  Sound(t==locker?3:2,pos);
  if(t!=locker)Sound(7,pos);
  Say(t==locker?"Die Rollen schaben über den Boden.":closing?"Der Stahl schiebt sich zurück.":t==door?"In der Wand ist ein Gegengewicht gefallen.":"Das ganze Feld zieht sich zurück.");
 }
 void Mechanism(float dt){
  if(!moving)return;
  if(Obstructed(moving)){
   Say(moving==locker?"Ich muss von den Schienen herunter.":"Ich stehe der Tür im Weg.",1);
   return;
  }
  slide=Mathf.Min(1,slide+dt/(moving==locker?2.45f:1.75f));
  float u=Mathf.SmoothStep(0,1,slide);
  float d=closing?1-slide:slide;
  moving.position=moving==panel?V.right*.38f*Mathf.SmoothStep(0,1,d/.29f)+panelRun*Mathf.SmoothStep(0,1,(d-.29f)/.71f):Stroke(moving)*(closing?1-u:u);
  if(moving==panel)catchBar.localRotation=Quaternion.Euler(90*(closing?1-u:u),0,0);
  if(running)InspectMotion(moving);
  if(slide>=1){
   if(moving==door)hatchOpen=!closing;
   if(moving==panel)panelOpen=!closing;
   if((phase&1)!=0)phase++;
   slide=0;stuck=0;Sound(2,moving==panel?new V(6.5f,1,19):doorSpot);moving=null;
  }
 }
 void OnApplicationFocus(bool focus){if(!focus&&!running&&page=="")Open("Pause");if(focus){ignoreClick19=Time.frameCount+1;Focus19();}}
 string sealTag;
 float slide;
 void Update(){
  if(preview26){UpdatePreview26();return;}
  float dt=Mathf.Min(.05f,Paused26&&!running?Time.unscaledDeltaTime:Time.deltaTime);
  Mix(dt);
  if(Paused26){
   if(running)Replay(dt);else Control(dt,Vector2.zero,Vector2.zero,false,false,Input.GetKeyDown(KeyCode.Escape),Input.GetKeyDown(KeyCode.Return));
   return;
  }
  float wink=LampPulse25(dt);
  Shader.SetGlobalFloat("_TitelFlackern",wink);
  float pulse=Mathf.Max(0,1-Mathf.Abs((clock+2.6f*Mathf.Sin(clock*.186f))%27-12.5f)*1.65f);
  float dip=flicker?.122f*pulse*pulse:0;maxDip=Mathf.Max(maxDip,dip);Shader.SetGlobalFloat("_Dim",powerStage==6?.097f+dip:dip);Shader.SetGlobalFloat("_PowerStage",powerStage);
  film.amount=grain==2?.048f:grain==1?.022f:0;
  Shader.SetGlobalVector("_UVLamp",uvOn?cam.transform.forward:V.zero);AudioListener.volume=volume;Shader.SetGlobalVector("_Beam",torch?cam.transform.forward:V.zero);
  if(running){Replay(dt);return;}
  Auto19(dt);
  Control(dt,new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical")),new Vector2(Input.GetAxisRaw("Mouse X"),Input.GetAxisRaw("Mouse Y"))*sens,Input.GetKeyDown(KeyCode.E),Input.GetKey(KeyCode.E),Input.GetKeyDown(KeyCode.Escape),Input.GetKeyDown(KeyCode.Return));
 }
 void Control(float dt,Vector2 move,Vector2 look,bool press,bool held,bool escape=false,bool enter=false){
  MoveUpper24(dt);
  if(!Paused26){WorkHands26(dt);MoveProps26(dt);if(page=="")MoveService26(dt);}
  if(Choice22(dt,press,enter,escape))return;
  if(search19&&page==""){Search19(dt,move,press,escape);return;}
  if(escape){
   if(page=="Title"&&newConfirm19){Choose(4);return;}
   if(page==""&&!running)Save19();
   Open(page=="Title"||page=="End"?page:page=="Settings"?back:page==""?"Pause":"");return;
  }
  if(page!=""){
   if(page=="Photo"&&!running){
    bool near=Input.GetMouseButton(1)||Input.GetKey(KeyCode.Space);
    photoFocus25=Mathf.MoveTowards(photoFocus25,near?1:0,reduced19?1:dt*3.86f);
   }
   if(page=="Title"){
    if(!running){
     if(Input.GetKeyDown(KeyCode.DownArrow)||Input.GetKeyDown(KeyCode.Tab))focusIndex=(focusIndex+1)%FrontCount19;
     if(Input.GetKeyDown(KeyCode.UpArrow))focusIndex=(focusIndex+FrontCount19-1)%FrontCount19;
    }
    if(enter)Choose(MenuAction19(focusIndex));
   }
   else if((page=="Pause"||page=="Settings")&&!running)MenuKeys25(enter);
   else if(page=="End"&&enter)ResetGame();
   else if(page!="Pause"&&page!="Settings"&&page!="Title"&&page!="End"&&(press||enter||(!running&&Input.GetKeyDown(KeyCode.M)))){if(page=="Carbon")copy=true;Open("");}
   return;
  }
  if(Wake(dt,!running&&Input.GetKeyDown(KeyCode.Space)))return;
  if(MoveLift(dt))return;
  if(stair22&&gate24<1)return;
  if(stair22&&transform.position.y>6.6f&&transform.position.z>45.22f){
   yaw=-7;pitch=4;Look();Open("End");return;
  }
  if(!running&&Input.GetKeyDown(KeyCode.M)){Open("Plan");return;}
  if(!running&&Input.GetKeyDown(KeyCode.P)&&photo){comparing=!comparing;return;}
  if(!running){
   bool usingItem=press||held;
   float wheel25=Input.mouseScrollDelta.y;
   if(Mathf.Abs(wheel25)>.001f)Cycle25(wheel25>0?1:-1,usingItem);
   else if(Input.GetKeyDown(KeyCode.Alpha0))SelectLamp25(0,usingItem);
   else if(Input.GetKeyDown(KeyCode.Alpha1))SelectLamp25(1,usingItem);
   else if(Input.GetKeyDown(KeyCode.Alpha2))SelectLamp25(2,usingItem);
   else if(Input.GetKeyDown(KeyCode.F))SwitchLamp19(2,usingItem);
   else if(Input.GetKeyDown(KeyCode.L))SwitchLamp19(1,usingItem);
   else if(Input.GetMouseButtonDown(0))SwitchLamp19(0,press||held);
  }
  if(!running&&Input.GetKeyDown(KeyCode.R)&&AtPump19()){ResetPump19();return;}
  if(!running&&Input.GetKeyDown(KeyCode.H)&&AtPump19()&&!balanced19){
   QueueWords19(!hatchOpen?"Die Pumpe läuft nur bei offener Tür 04.":level19[1]==8?"Die drei überschüssigen Liter passen in den Rücklauf.":level19[1]==5?"Die fünf Liter im Kolben bleiben. Der Rücklauf gehört in den Vorrat.":"Acht Liter abzüglich eines vollen Rücklaufs ergeben fünf.",5);return;
  }
  if(!running&&Input.GetKeyDown(KeyCode.H))QueueWords19(ride==1?Hint():++hintLevel==1?(copy?(reveal==0?"Für die Zuluft die gesperrten Zweige abziehen. Für die Reserve nur die gesperrten zählen.":"Die Reihenfolge auf dem Durchschlag mit den drei Schaltern vergleichen."):collected?"Wo wurde der letzte Eintrag fortgesetzt?":"Ein Foto in der Wache zeigt mehr als der Flurplan."):Hint(),8);
  Tick(dt,move,look,press,held);
 }
 void Tick(float dt,Vector2 move,Vector2 look,bool press,bool held){
  PatrolTick(dt);if(blackout>0)return;SlideH(dt);MoveWater19(dt);WestTick19(dt);TypeLog(dt,!running&&Input.GetKeyDown(KeyCode.Space));
  clock+=dt;lampBadge25=Mathf.Max(0,lampBadge25-dt);Drip();ContinueWatch(dt);PowerSequence(dt);ttl-=dt;TurnControls(dt);
  if(ttl<=0&&pending.Count>0){var q=pending.Dequeue();QueueWords19(q.text,q.duration);}
  stuck+=dt;
  if(Stepping26){
   foreach(var leaf in leaves)leaf.Advance(dt,transform.position);
   Mechanism(dt);StepClear26(dt);return;
  }
  if(drawerBusy24||activeBin19>=0)move=Vector2.zero;
  yaw+=look.x;pitch=Mathf.Clamp(pitch-look.y,-82,82);Look();
  Crawl19(dt);
  bool run=(running?sprintKey26:Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift))&&duck19==0&&move.y>.51f;
  dash26=duck19>0?0:Mathf.MoveTowards(dash26,run?1:0,dt*(run?2.97f:5.25f));
  V dir=transform.TransformDirection(new V(move.x,0,move.y).normalized);
  velocity=motor.isGrounded?-3:Mathf.Max(-10,velocity-18*dt);
  V old=transform.position;motor.Move((dir*StepSpeed26+V.up*velocity)*dt);
  Step24(dt,transform.position-old);
  Sway26();
  if(transform.position.x>9)reported=true;
  if(clock>=49&&clock-dt<49&&!reported)Sound(7,new V(1.41f,2.77f,10.64f));
  foreach(var leaf in leaves)leaf.Advance(dt,transform.position);
  Mechanism(dt);
  target=Physics.Raycast(eye,cam.transform.forward,out var hit,3.15f)?hit.collider.name:"";
  facing=target=="Türblatt"?hit.collider.GetComponentInParent<Fluegel>():null;
  if(target.StartsWith("Lift")&&reveal<1)target="";
  if(target=="Hatch"&&phase<2)target="";
  if(target=="Seal")sealTag=hit.point.z<8?"Stores":hit.point.z<15?"Filter":"Pump";
  if(press&&comparing){RegisterPhoto();return;}
  if(press&&ClearForUse26(hit)){RequestStand();AimReach26(hit);Use();}
 }
 float powerTime;
 int powerStage;
 readonly float[] powerAt={.46f,1.04f,1.67f,2.52f,3.34f,3.85f};
 void PowerSequence(float dt){
  if(powerTime<0)return;
  powerTime+=dt;if(powerStage>=powerAt.Length)return;
  if(powerTime<powerAt[powerStage])return;
  int i=powerStage++;
  if(i<3)Sound(27,new V(0,2.65f,8+6*i));
  else if(i<5)Sound(23+i-3,new V(5.5f-(i-3)*1.3f,.14f,19));
  else Sound(27,new V(0,2.65f,14));
  if(running)Debug.Log("Power stage "+powerStage);
 }
 bool dimmed;
 void SetSwitch(bool off){
  dimmed=off;toggle.localRotation=Quaternion.Euler(0,0,toggle.name=="Drehknauf"?(off?42:-42):(off?34:-34));Shader.SetGlobalFloat("_Switch",off?1:0);
 }
 void Prefs(bool save){
  float Value(string key,float v){
   if(save){PlayerPrefs.SetFloat(key,v);return v;}
   return PlayerPrefs.GetFloat(key,v);
  }
  sens=Value("look",sens);music=Value("music",music);effects=Value("fx",effects);volume=Value("master",volume);
  air=Value("air",air);keyLevel=Value("click",keyLevel);grain=(int)Value("grain",grain);
  typing=Value("letters",typing?1:0)>0;flicker=Value("dip",flicker?1:0)>0;
  reduced19=Value("bewegung19",reduced19?1:0)>0;
  if(save)PlayerPrefs.Save();
 }
 void Quit(){
  if(string.IsNullOrEmpty(folder))Prefs(true);
 #if UNITY_EDITOR
 UnityEditor.EditorApplication.isPlaying=false;
 #else
 Application.Quit();
 #endif
 }
}
