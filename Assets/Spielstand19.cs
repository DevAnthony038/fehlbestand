using UnityEngine;
using System;
using System.IO;
using System.Linq;
using V=UnityEngine.Vector3;

public partial class Survey{
 [Serializable] sealed partial class Stand19{
  public int version=23;
  public bool upper,serviceOpen,lightOff28;
  public int upperRecords,headCount;
  public V position;
  public float yaw,pitch,duck;
  public bool[] doors;
  public int phase,stage,power,jack,trage,contact,left,right,source;
  public bool hatch,access,photo,section,note,tested,reported,aligned,located,acquired,uv,uvChoice19,light,balanced,assigned,buch,plug,line,card,drawer,schrank,slip,carbon,released,crossed,ledger,files,venting,copy,open;
  public int[] dials,water;
  public float[] angles;
  public string[] seen;
 }
 string SaveRoot19=>!string.IsNullOrEmpty(folder)?folder:Application.persistentDataPath;
 string StandFile=>Path.Combine(SaveRoot19,"Mechanik61.json");
 bool hasSave19,needSave19;
 float saveDelay19,lastAuto19,saveBadge19;
 string saveError19="";
 int savedCount19;
 partial void StandExtension(Stand19 s,bool restore);
 partial void IsMoving19(ref bool busy);
 Fluegel[] AllDoors()=>leaves.OrderBy(x=>Mathf.Round(x.Station26*100)).ThenBy(x=>x.transform.position.x).ToArray();
 bool Settled19(){
  bool busy=cut98>0||Stepping26||TransportBusy26||LockerBusy26||moving||transfer19>0||barStroke>0||wake<5||ride>0&&ride<1||blackout>0||patrolTime>0||pass19>0||stroke>0||ring19>0||ascending||switchTime26>0||!dimmed&&powerTime>=0&&powerStage<6||
    pin19>=0||ShelfInMotion19||pulled19>=0||activeBin19>=0||ChestMoving19||filing&&fileTime<1||venting&&gateTime<1||reveal>0&&reveal<1||contacts==3&&opening<1||
    leaves.Any(d=>d.Busy)||duck19>.01f&&duck19<.99f;
  IsMoving19(ref busy);
  return !busy;
 }
 Stand19 Record19(){
  var s=new Stand19{
    lampDoor=lockerOpen26,drawers=openMask24,upper=ride==1,upperRecords=records22,headCount=count22,serviceOpen=stair22,
    position=transform.position,yaw=yaw,pitch=pitch,duck=duck19,doors=AllDoors().Select(x=>x.open).ToArray(),
    phase=phase,stage=powerStage,power=powerTime<0?0:1,lightOff28=dimmed,hatch=hatchOpen,access=panelOpen,
    photo=photo,section=section,note=note,tested=tested,reported=reported,aligned=aligned,located=located,
    acquired=acquired,uv=uvOn&&!mirrorEquipped19,uvChoice19=selectedUV19,light=torch&&!mirrorEquipped19,balanced=balanced19,source=input19,
    dials=stops,water=level19,angles=wheelAngle,assigned=assigned,buch=bookOpen19,plug=hasPlug,jack=jackH,line=lineLatched,card=cardRead19,
    drawer=unlockedH,schrank=drawerOpen19,slip=slipRead,carbon=carbonRead,trage=carriers,released=releasedH,crossed=crossed,
    ledger=collected,files=filing,venting=venting,copy=copy,contact=contacts,supply98=lines98,left=leftStop,right=rightStop,open=reveal==1,
    seen=events19.OrderBy(k=>k,StringComparer.Ordinal).ToArray()
  };
  s.mechanisms=parts61;StandExtension(s,false);return s;
 }
 bool ValidFloor23(Stand19 s){
  var p=s.position;
  if(!float.IsFinite(s.yaw)||!float.IsFinite(s.pitch)||!(s.duck>=0&&s.duck<=1))return false;
  bool lower=p.sqrMagnitude<2300&&p.y>=-3.23f&&p.y<2;
  if(!s.upper&&!s.serviceOpen&&s.upperRecords==0&&s.headCount==0)return lower;
  if(!exit22||s.version!=23||s.phase!=6||s.contact!=3||!s.open||!s.released||!s.copy)return false;
  if(s.upperRecords!=0&&s.upperRecords!=1&&s.upperRecords!=3&&s.upperRecords!=7)return false;
  if(s.headCount<0||s.headCount>19||s.upperRecords>=3&&s.headCount!=12||s.serviceOpen&&s.upperRecords!=7)return false;
  // Only a stationary car, the finished landing and the open stair are safe to restore.
  bool landing=p.y>=4.94f&&p.y<=5.12f&&p.x>15.43f&&p.x<26.28f&&p.z>=26&&p.z<40.95f;
  bool stair=s.serviceOpen&&p.x>20.84f&&p.x<22.42f&&p.z>=40.4f&&p.z<45.6f&&p.y>=4.94f&&p.y<6.96f;
  bool yard=s.serviceOpen&&p.x>20.46f&&p.x<22.72f&&p.z>=45.5f&&p.z<48.65f&&p.y>=6.76f&&p.y<6.96f;
  return s.upper?landing||stair||yard:lower;
 }
 Stand19 Read19(){
  foreach(var file in new[]{StandFile,StandFile+".bak"}){
   if(!File.Exists(file))continue;
   try{
    if(new FileInfo(file).Length>524288)continue;
    var state=JsonUtility.FromJson<Stand19>(File.ReadAllText(file));
    if(state!=null&&state.version==23&&state.mechanisms!=null&&state.mechanisms.Valid(state.acquired,state.phase)&&state.doors!=null&&(state.doors.Length==leaves.Length||state.doors.Length==5&&leaves.Length==7)&&
       state.dials!=null&&state.dials.Length==3&&state.water!=null&&state.water.Length==3&&state.angles!=null&&state.angles.Length==3&&
       ValidFloor23(state)&&
       state.phase>=0&&state.phase<=6&&state.phase%2==0&&state.jack>=-1&&state.jack<3&&
       state.source>=-1&&state.source<3&&state.contact>=0&&state.contact<=3&&state.water.Sum()==10)return state;
   }catch(Exception e){Debug.LogWarning("Spielstand unlesbar. "+e.Message);}
  }
  return null;
 }
 bool Save19(bool manual=false){
   if(Loading105||sealed86||!Settled19()||!motor||!motor.enabled||page=="Title"||page=="End"||page=="Wache22"||page=="Verloren")return false;
   try{
    string path=StandFile;
    Directory.CreateDirectory(Path.GetDirectoryName(path));
    var state=Record19();
    if(!ValidFloor23(state)||!parts61.Valid(acquired,phase))return false;
    File.WriteAllText(path+".neu",JsonUtility.ToJson(state,true));
    if(File.Exists(path))File.Replace(path+".neu",path,path+".bak",true);
    else File.Move(path+".neu",path);
    hasSave19=true;needSave19=false;saveDelay19=0;lastAuto19=clock;saveError19="";
    saveBadge19=manual?2.45f:1.55f;
    if(running)Debug.Log("FB19 checkpoint saved "+(++savedCount19)+" "+transform.position+" phase="+phase);
    return true;
   }catch(Exception e){saveError19="Speichern fehlgeschlagen.";Debug.LogWarning(saveError19+" "+e.Message);needSave19=false;lastAuto19=clock;return false;}
 }
 void RequestStand(){needSave19=true;saveDelay19=.83f;}
 void Auto19(float dt){
   saveBadge19=Mathf.MoveTowards(saveBadge19,0,dt);
   if(running||page!=""||wake<5||ascending)return;
   if(!needSave19&&clock-lastAuto19>56)RequestStand();
   if(!needSave19)return;
   saveDelay19-=dt;
   if(saveDelay19<=0&&!comparing&&motor.isGrounded)Save19();
 }
 void OnApplicationQuit(){
  if(!running&&page!="Title"&&!InTitle&&page!="End"&&clock>5.02f&&!ascending)Save19();
 }
 void Load19(){
  var s=Read19();
  if(s==null){saveError19="Kein lesbarer Spielstand.";hasSave19=false;return;}
  ResetGame();
  wake=5;clock=7;lastAuto19=7;nextDrop=clock+.68f;needSave19=false;saveBadge19=0;
  motor.enabled=false;transform.position=s.position;yaw=s.yaw;pitch=s.pitch;duck19=s.duck;
  motor.height=Mathf.Lerp(1.77f,.954f,duck19);motor.center=V.up*(.5f*motor.height+.01f);
  cam.transform.localPosition=V.up*Mathf.Lerp(1.59f,.73f,duck19);Look();
  var doors=AllDoors();
  if(s.doors.Length!=doors.Length){
   // Newly fitted leaves were open doorways before this revision.
   foreach(var f in doors.Where(f=>f.name=="Wache / Tür"||f.name=="Verteilung / Tür"))f.Restore(true);
   doors=doors.Where(f=>f.name!="Wache / Tür"&&f.name!="Verteilung / Tür").ToArray();
  }
  for(int j=0;j<doors.Length;j++)doors[j].Restore(s.doors[j]);
  SetLocker26(s.lampDoor);
  phase=s.phase;powerCue28=powerStage=s.stage;powerTime=s.power==0?-1:powerStage==0?0:powerAt[powerStage-1];SetSwitch(s.power==0||s.lightOff28);StartPowerLight27();
  hatchOpen=s.hatch;panelOpen=s.access;
  locker.position=phase>=2?V.forward*2.08f:V.zero;
  door.position=hatchOpen?hatchRun:V.zero;
  panel.position=panelOpen?V.right*.38f+panelRun:V.zero;catchBar.localRotation=Quaternion.Euler(panelOpen?90:0,0,0);
  photo=s.photo;section=s.section;note=s.note;tested=s.tested;reported=s.reported;aligned=s.aligned;located=s.located;
  if(s.acquired){
    acquired=true;uvLamp.localScale=uvScale61;uvLamp.GetComponent<BoxCollider>().enabled=false;uvLamp.SetParent(cam.transform,false);uvLamp.gameObject.SetActive(false);
    uvOn=s.uv;selectedUV19=s.uvChoice19||uvOn;
  }
  torch=s.light;
  balanced19=s.balanced;input19=-1;
  for(int j=0;j<3;j++){stops[j]=s.dials[j];level19[j]=s.water[j];shown19[j]=s.water[j];wheelAngle[j]=s.angles[j];}
  TurnControls(2);MoveWater19(2);
  assigned=s.assigned;PullPost(1,assigned?1:0);hasPlug=s.plug;jackH=s.jack;lineLatched=s.line;cardRead19=s.card;
  bookOpen19=s.buch||s.mechanisms.track||s.line;SeatBooks19();
  plugH.GetComponent<BoxCollider>().enabled=!hasPlug;
  plugH.gameObject.SetActive(!hasPlug||jackH>=0);
  if(jackH>=0)plugH.position=new V(19+.55f*jackH,-1.47f,16.666f);
  MovePhone19(2);
  unlockedH=s.drawer;drawerOpen19=s.schrank||unlockedH;SeatBins19();
  slipRead=s.slip;carbonRead=s.carbon;carriers=s.trage;releasedH=s.released;crossed=s.crossed;
  SeatTransport26();
  collected=s.ledger;if(ledger26)ledger26.gameObject.SetActive(!collected);filing=s.files;venting=s.venting;copy=s.copy;
  fileTime=filing?1:0;gateTime=venting?1:0;
  fileRack.position=V.left*1.57f*fileTime;shutter.position=V.back*1.71f*gateTime;
  valve.rotation=Quaternion.Euler(135*gateTime,0,0);
  Restore98(s.supply98,s.contact);leftStop=s.left;rightStop=s.right;opening=contacts==3?1:0;
  blind.position=blindHome-V.up*.39f*reveal;liftScreen.position=screenHome+V.left*1.74f*opening;
  ContactPoses();MoveLift(1);
  if(s.seen!=null)foreach(string k in s.seen)events19.Add(k);
  StandExtension(s,true);Reset61(s.mechanisms);
  if(s.upper||s.contact==3){
    if(s.upper){ride=1;PoseLift25(1);SetUpperSky23(8);}
    records22=s.upperRecords;count22=s.headCount;stair22=s.serviceOpen;
    openMask24=s.drawers&63;
    Fit24(true);Reset85();Animate61(0);
    Debug.Log("FB23 restored landing "+transform.position+" records="+records22+" stair="+stair22);
  }
  Physics.SyncTransforms();motor.enabled=true;Physics.SyncTransforms();
  if(running)Debug.Log("FB19 checkpoint loaded "+transform.position+" phase="+phase+" hatch="+hatchOpen+" pocket="+panelOpen+" shelf="+bookOpen19+" drawer="+drawerOpen19+" archive="+filing);
 }
}
