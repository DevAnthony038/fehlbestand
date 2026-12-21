using UnityEngine;
public class AudioMeter:MonoBehaviour{
 public volatile float peak,inputPeak;
 public float[] capture;public volatile int used;
 public void Save(string path){
  if(capture==null)return;
  using(var w=new System.IO.BinaryWriter(System.IO.File.Create(path))){
   int n=used,r=AudioSettings.outputSampleRate;
   w.Write(0x46464952);w.Write(36+n*2);w.Write(0x45564157);w.Write(0x20746d66);w.Write(16);w.Write((short)1);w.Write((short)1);
   w.Write(r);w.Write(r*2);w.Write((short)2);w.Write((short)16);w.Write(0x61746164);w.Write(n*2);
   for(int i=0;i<n;i++)w.Write((short)(Mathf.Clamp(capture[i],-1,1)*32767));
  }
 }

 void OnAudioFilterRead(float[] samples,int channels){
  // A soft knee on the master output keeps overlapping mechanical transients below 0 dBFS.
  // Both channels keep the same gain. No allocation, locks or Unity calls on the mixer thread.
  float m=peak,raw=inputPeak;
  for(int i=0;i<samples.Length;i+=channels){
   float v=0;
   for(int c=0;c<channels;c++)v=System.Math.Max(v,System.Math.Abs(samples[i+c]));
   raw=System.Math.Max(raw,v);
   if(v>.825f){
    float above=v-.825f;
    float limited=.825f+above*.15f/(above+.15f);
    float gain=limited/v;
    for(int c=0;c<channels;c++)samples[i+c]*=gain;
    v=limited;
   }
   m=System.Math.Max(m,v);
  }
  inputPeak=raw;peak=m;
  if(capture!=null){
   int n=used;
   for(int i=0;i<samples.Length&&n<capture.Length;i+=channels)capture[n++]=samples[i];
   used=n;
  }
 }
}
