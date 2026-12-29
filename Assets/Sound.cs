using UnityEngine;
public partial class Survey{
 readonly AudioClip[] clips=new AudioClip[23];
 AudioSource fan,fanEast61,score,ambient,menuHover27,menuConfirm27,rail61,motor61;
 readonly AudioSource[] bars61=new AudioSource[10];
 AudioClip buzz61;
 AudioMeter meter;
 float music=.68f,effects=.8f,air=.64f,keyLevel=.45f,mix=1;
 int keySeq,boots;float maxDip;
 AudioSource Bus(int j,bool loop){
  var src=gameObject.AddComponent<AudioSource>();src.loop=loop;src.playOnAwake=false;
  if(j>=0){src.clip=clips[j];src.volume=0;src.Play();}
  return src;
 }
 static float Tone(float t,float hz)=>Mathf.Sin(t*6.2831853f*hz);
 static float Fall(float t,float v)=>Mathf.Exp(-t*v);
 void InitAudio(){
  for(int j=0;j<21;j++)if(j!=4&&j!=8)clips[j]=Clip61("Take"+j);
  AudioClip Load(string id)=>Clip61("R18/"+id);
  clips[8]=Load("menu");clips[4]=Load("game");clips[21]=Load("reject");clips[22]=Load("release");
  clips[15]=Load("relay");clips[7]=Load("door");clips[12]=Load("lever");
  for(int i=0;i<6;i++)clips[i<3?9+i:15+i]=Load("type"+(i+1));
  buzz61=Load("buzz");
  ambient=Bus(-1,true);ambient.clip=clips[4];
  score=Bus(8,true);
  for(int i=0;i<bars61.Length;i++)bars61[i]=Bus(-1,false);
  menuHover27=Bus(-1,false);menuConfirm27=Bus(-1,false);
  menuHover27.ignoreListenerPause=menuConfirm27.ignoreListenerPause=true;
  meter=cam.gameObject.AddComponent<AudioMeter>();LampBus25();FoleyBank26();
  AudioSource Vent(Vector3 p,float speed){
   var s=WorldSource61("Luftkanal",clips[0]);
   s.transform.position=p;s.minDistance=2;s.maxDistance=19;s.pitch=speed;s.Play();
   return s;
  }
  fan=Vent(new Vector3(0,2.55f,11.8f),1);
  fanEast61=Vent(new Vector3(19.2f,-.5f,21.5f),.914f);
  rail61=WorldSource61("Laufschiene",Clip61("R61/Schiene"));
  motor61=WorldSource61("Hubmotor",Clip61("R61/Motor"));
 }
 bool InTitle=>page=="Title"||page=="Settings"&&back=="Title";
 void Mix(float dt){
  if(AudioListener.pause)return;
  mix=Mathf.MoveTowards(mix,InTitle&&!Loading105?1:0,dt*(InTitle&&Loading105?1.9f:.72f));
  if(!InTitle&&wake>=5&&!ambient.isPlaying){ambient.Play();Debug.Log("R18 score playing="+ambient.isPlaying);}
  float quiet=Mathf.SmoothStep(0,1,Mathf.InverseLerp(-.86f,.38f,Mathf.Cos(clock*.047f)));
  float gain=InTitle||wake<5||powerTime>=0&&powerTime<6?0:page!=""||ttl>0?.052f:.091f+.179f*quiet;
  ambient.volume=Mathf.MoveTowards(ambient.volume,gain*music,dt*(ambient.volume>gain*music?1:.06f));
  score.volume=InTitle||wake>=5?.34f*music*mix:0;
  fan.volume=fanEast61.volume=wake<5||powerTime<0||dimmed?0:air*effects*(1-mix);
  if(mix<=0&&score.isPlaying)score.Stop();
  if((InTitle||!ascending)&&motor61.isPlaying)motor61.Stop();
  TrackAudio61();
 }
 float prevRail61,prevFile61,prevGate61;
 void TrackAudio61(){
  // Obstructions freeze the animation clock. Stop the rollers on that same frame.
  bool cabinet=moving&&slide>prevRail61;
  bool files=filing&&fileTime<1&&fileTime>prevFile61;
  bool gate=venting&&gateTime>.18f&&gateTime<1&&gateTime>prevGate61;
  prevRail61=slide;prevFile61=fileTime;prevGate61=gateTime;
  if(InTitle||(!cabinet&&!files&&!gate)){
   if(rail61.isPlaying)rail61.Stop();
   return;
  }
  var p=cabinet?(moving==panel?new Vector3(6.5f,1,19):doorSpot)+moving.position:
   files?fileRack.GetChild(0).position:shutter.GetChild(0).position;
  float u=cabinet?slide:files?fileTime:Mathf.InverseLerp(.18f,1,gateTime);
  float speed=Mathf.Sin(Mathf.PI*u);
  rail61.transform.position=p;
  rail61.pitch=(cabinet&&moving==locker||files?.76f:.88f)+.36f*speed;
  rail61.volume=effects*(.22f+.39f*speed);
  if(!rail61.isPlaying)rail61.Play();
 }
 void CarryAudio61(float before,float now){
  bool Cross(float t)=>before<t&&now>=t;
  if(Cross(.014f)||Cross(.892f))Foley26("Schieber",gateEdge25[(now<.5f?0:1)^(descending25?1:0)].position,.58f);
  if(Cross(.113f)||Cross(.997f))Foley26("Anschlag",gateEdge25[(now<.5f?0:1)^(descending25?1:0)].position,.48f);
  var p=car.position+new Vector3(20.85f,-.76f,27.28f);
  motor61.transform.position=p;
  if(Cross(.121f)){
   Foley26("MotorAn",p,.59f);
   motor61.Play();
  }
  if(now>=.121f&&now<.881f){
   float speed=Mathf.Sin(Mathf.PI*Mathf.InverseLerp(.121f,.881f,now));
   motor61.volume=effects*(.18f+.36f*speed);
   motor61.pitch=.82f+.19f*speed;
  }
  if(Cross(.881f)){
   motor61.Stop();
   Foley26("Bremse",p,.59f);
  }
 }
 void AdvanceDoor61(Fluegel leaf,float dt){
  if(!leaf.Busy)return;
  var a=leaf.transform.localRotation;
  var h=leaf.handle;
  float latch=Quaternion.Angle(h.localRotation,Quaternion.identity);
  leaf.Advance(dt,transform.position);
  if(latch<22&&Quaternion.Angle(h.localRotation,Quaternion.identity)>=22)Foley26("Klinke",h.position,.53f);
  if(Quaternion.Angle(a,leaf.transform.localRotation)>.05f&&
      (leaf.open?Quaternion.Angle(a,leaf.transform.localRotation)>=Mathf.Abs(Mathf.DeltaAngle(leaf.reversed26?180:0,leaf.transform.localEulerAngles.y))-.01f:
       Mathf.Abs(Mathf.DeltaAngle(leaf.reversed26?180:0,a.eulerAngles.y))>95.99f))
   Foley26("Scharnier",leaf.transform.position+Vector3.up,.49f);
  if(!leaf.Busy)Foley26("Anschlag",h.position,leaf.open?.33f:.61f);
 }
 string Floor61(Vector3 p){
  if(Physics.Raycast(p+Vector3.up*.21f,Vector3.down,out var hit,.43f,~0,QueryTriggerInteraction.Ignore)&&
     car&&hit.transform.IsChildOf(car))return "metal";
  if(Mathf.Abs(p.x-20.85f)<.917f&&Mathf.Abs(p.z-27.63f)<1.208f&&Mathf.Abs(p.y-car.position.y+3)<.24f)return "metal";
  return Mathf.Abs(p.z-8.32f)<.85f&&p.x<-.75f&&p.x> -2?"wet":"concrete";
 }
 double relayTime25=-1;
 Vector3 relaySpot25;
 void Sound(int j,Vector3 p){
  if(j==15){
   double now=Time.unscaledTimeAsDouble;
   if(now-relayTime25<.07&&(p-relaySpot25).sqrMagnitude<.04f)return;
   relaySpot25=p;relayTime25=now;
  }
  if(j==1)boots++;
  var clip=j==1?Next26(Floor61(p)):j==14?Next26("drip"):j==27?buzz61:j>=23?Next26("approach"):clips[j];
  float pitch=Random.Range(.953f,1.033f)*(j==1?1+.047f*dash26-.067f*duck19:1);
  float level=j==14?.47f:j==4?1:j==1?Mathf.Lerp(.59f,.269f,duck19)+.071f*dash26:.72f;
  var src=Effect61(clip,p,level,pitch,j==1?.85f:1,j==14?7:16);
  if(running&&j!=1&&j!=5&&j!=6&&(j!=14||splashes<4))Debug.Log("Audio "+j+" playing="+src.isPlaying);
 }
 void MenuKey27(bool confirm){
  float gain=keyLevel*effects;
  if(gain<=0||!menuHover27||!menuConfirm27)return;
  menuHover27.Stop();
  var s=confirm?menuConfirm27:menuHover27;
  s.clip=Next26(confirm?"Taste":"Hover");
  s.volume=gain*(confirm?.92f:.53f);
  s.pitch=Random.Range(.98f,1.018f);s.Play();
 }
 void Letter(float delay=0){
  if(keyLevel<=0||effects<=0)return;
  var s=bars61[keySeq++%bars61.Length];
  s.clip=clips[(keySeq%2==0?9:18)+Random.Range(0,3)];
  s.pitch=Random.Range(.981f,1.026f);
  s.volume=keyLevel*effects*.53f;
  if(delay<=0)s.Play();else s.PlayDelayed(delay);
 }
}
