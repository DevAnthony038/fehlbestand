using UnityEngine;
public partial class Survey {
 public Transform drop,ripple;
 float lastFall=-6,nextDrop=1.1f;
 int splashes;
 void Drip(){
  const float seconds=.696f;
  float t=clock-nextDrop;
  if(t>=seconds){
   lastFall=clock;nextDrop=clock+Random.Range(.61f,2.35f);splashes++;
   Sound(14,ripple.position);
   if(running&&splashes<4)Debug.Log("Bucket impact "+splashes+" t="+clock);
   t=-1;
  }
  drop.localScale=new Vector3(.012f,t<0?.014f:.009f+t*.022f,.012f);
  drop.position=new Vector3(-1.47f,2.565f-4.905f*Mathf.Pow(Mathf.Max(0,t),2),8.32f);
  float q=clock-lastFall;
  ripple.localScale=Vector3.one*(q<.43f?.018f+q*.244f:0);
 }
}
