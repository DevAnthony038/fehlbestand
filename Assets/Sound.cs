using UnityEngine;
public partial class Survey{
 readonly AudioClip[] clips=new AudioClip[23];
 AudioSource fan,score,keys,ambient,menuHover27,menuConfirm27;
 AudioMeter meter;
 float music=.68f,effects=.8f,air=.64f,keyLevel=.45f,mix=1;
 float tickDelay;
 int prevStep,keySeq,boots;float maxDip;
 AudioSource Bus(int j,bool loop){
  var src=gameObject.AddComponent<AudioSource>();src.loop=loop;src.playOnAwake=false;
  if(j>=0){src.clip=clips[j];src.volume=0;src.Play();}
  return src;
 }
 static float Tone(float t,float hz)=>Mathf.Sin(t*6.2831853f*hz);
 static float Fall(float t,float v)=>Mathf.Exp(-t*v);
 void InitAudio(){
  for(int j=0;j<21;j++)if(j!=4&&j!=8){
   clips[j]=Resources.Load<AudioClip>("Take"+j);
   if(!clips[j])Debug.LogError("Missing clip "+j);
  }
  AudioClip Load(string id)=>Resources.Load<AudioClip>("R18/"+id);
  clips[8]=Load("menu");clips[4]=Load("game");clips[21]=Load("reject");clips[22]=Load("release");
  clips[15]=Load("relay");clips[7]=Load("door");clips[12]=Load("lever");
  for(int i=0;i<6;i++)clips[i<3?9+i:15+i]=Load("type"+(i+1));
  ambient=Bus(-1,true);ambient.clip=clips[4];
  score=Bus(8,true);fan=Bus(0,true);keys=Bus(-1,false);
  menuHover27=Bus(-1,false);menuConfirm27=Bus(-1,false);
  menuHover27.ignoreListenerPause=menuConfirm27.ignoreListenerPause=true;
  meter=cam.gameObject.AddComponent<AudioMeter>();LampBus25();FoleyBank26();
 }
 bool InTitle=>page=="Title"||page=="Settings"&&back=="Title";
 void Mix(float dt){
  if(AudioListener.pause)return;
  mix=Mathf.MoveTowards(mix,InTitle?1:0,dt*.72f);
  if(!InTitle&&wake>=5&&!ambient.isPlaying){ambient.Play();Debug.Log("R18 score playing="+ambient.isPlaying);}
  float quiet=Mathf.SmoothStep(0,1,Mathf.InverseLerp(-.86f,.38f,Mathf.Cos(clock*.047f)));
  float gain=InTitle||wake<5||powerTime>=0&&powerTime<6?0:page!=""||ttl>0?.052f:.091f+.179f*quiet;
  ambient.volume=Mathf.MoveTowards(ambient.volume,gain*music,dt*(ambient.volume>gain*music?1:.06f));
  score.volume=InTitle||wake>=5?.30f*music*mix:0;fan.volume=wake<5||powerTime<0?0:air*effects*(1-mix);keys.volume=keyLevel*effects;
  if(mix<=0&&score.isPlaying)score.Stop();
  tickDelay-=dt;
 }
 bool VWet(Vector3 p)=>Mathf.Abs(p.z-8.32f)<.85f&&p.x<-.75f;
 double relayTime25=-1;
 Vector3 relaySpot25;
 void Sound(int j,Vector3 p){
  // A fast wheel can change several detents during one physical relay click.
  if(j==15){
   double now=Time.unscaledTimeAsDouble;
   if(now-relayTime25<.07&&(p-relaySpot25).sqrMagnitude<.04f)return;
   relaySpot25=p;relayTime25=now;
  }
  string sample=null;
  if(j==1){boots++;prevStep=(prevStep+Random.Range(1,6))%6;sample=(p.x>19&&p.z>25&&p.z<30?"metal":"concrete")+(1+prevStep);}
  if(j==14)sample="drip"+(1+splashes%4);
  if(j==27)sample="buzz";else if(j>=23)sample="approach"+(j-22);
  if(j==7&&moving==panel)j=12;
  if(j==2&&Random.value>.5f)j=13;
  var src=new GameObject("Hardware").AddComponent<AudioSource>();
  src.transform.position=p;src.spatialBlend=j==14||j>=23?1:.86f;src.minDistance=j==14?.74f:1.6f;src.maxDistance=j==14?8:16;
  src.clip=sample==null?clips[j]:Resources.Load<AudioClip>("R18/"+sample);src.pitch=Random.Range(.94f,1.045f)*(j==1?1+.047f*dash26-.067f*duck19:1);
  src.volume=effects*(j==14?.49f:j==4?1:j==1?Mathf.Lerp(.575f,.269f,duck19)+.071f*dash26:.76f);
  src.Play();Destroy(src.gameObject,src.clip.length*1.1f+.1f);
  if(running&&j!=1&&j!=5&&j!=6&&(j!=14||splashes<4))Debug.Log("Audio "+j+" playing="+src.isPlaying);
 }
 void MenuKey27(bool confirm){
  float gain=keyLevel*effects;
  if(gain<=0||!menuHover27||!menuConfirm27)return;
  if(confirm){
   menuHover27.Stop();menuConfirm27.Stop();menuConfirm27.pitch=.91f;
   menuConfirm27.PlayOneShot(clips[18],gain*.94f);
   StartCoroutine(MenuReturn27(gain));
  }else{
   menuHover27.Stop();menuHover27.pitch=1.09f;
   menuHover27.PlayOneShot(clips[9],gain*.58f);
  }
 }
 System.Collections.IEnumerator MenuReturn27(float gain){
  yield return new WaitForSecondsRealtime(.059f);
  if(menuConfirm27)menuConfirm27.PlayOneShot(clips[20],gain*.65f);
 }
 void Letter(){
  if(keyLevel<=0||tickDelay>0)return;
  keySeq++;keys.pitch=Random.Range(.92f,1.038f);keys.PlayOneShot(clips[(keySeq%2==0?9:18)+Random.Range(0,3)]);tickDelay=Random.Range(.055f,.104f);
 }
}
