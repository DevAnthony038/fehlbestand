using UnityEngine;

public partial class Survey {
    AudioSource lampNoise25;
    float sinceSpark25=10,untilSpark25=5.1f;
    int spark25;
    static float Dip25(float t){
        if(t<0||t>.41f)return 0;
        float Pulse(float a,float span)=>Mathf.Exp(-Mathf.Pow((t-a)/span,2));
        return .192f*Pulse(.058f,.044f)+.069f*Pulse(.143f,.019f)+.117f*Pulse(.278f,.049f);
    }
    void LampBus25(){
        const int rate=44100;
        var samples=new float[(int)(rate*.453f)];
        var rand=new System.Random(1403);
        float previous=0;
        for(int i=0;i<samples.Length;i++){
            float t=(float)i/rate,n=(float)rand.NextDouble()-.5f;
            float line=Tone(t,100)+.445f*Tone(t,200)+.165f*Tone(t,400);
            float contact=(n-previous)*(.78f+.27f*Tone(t,49));
            previous=n;
            samples[i]=Mathf.Min(1,t*730)*Dip25(t)*(line*.37f+contact*.64f);
        }
        var bulb=AudioClip.Create("Fassung 220 V",samples.Length,1,rate,false);
        bulb.SetData(samples,0);
        lampNoise25=Bus(-1,false);lampNoise25.clip=bulb;
        lampNoise25.spatialBlend=0;lampNoise25.playOnAwake=false;
    }
    float LampPulse25(float dt){
        if(!lampNoise25)return 0;
        if(!flicker||reduced19){
            if(lampNoise25.isPlaying)lampNoise25.Stop();
            sinceSpark25=1;return 0;
        }
        if(page=="Pause"||page=="Settings"&&back=="Pause")return 0;
        bool atDesk=InTitle||(page==""&&powerTime>=0&&wake>5-.001f&&Mathf.Abs(transform.position.x+5.68f)<3.47f&&
            (Mathf.Abs(transform.position.z-5)<2.78f||Mathf.Abs(transform.position.z-12)<2.78f));
        sinceSpark25+=dt;
        if(atDesk&&((untilSpark25-=dt)<=0)){
            sinceSpark25=0;spark25=(spark25+1)%4;
            untilSpark25=spark25==0?14.1f:spark25==1?11.2f:spark25==2?7.3f:17.1f;
            lampNoise25.volume=.417f*effects;lampNoise25.Play();
            if(running)Debug.Log("FB25 lamp click synchronized "+page+" "+lampNoise25.isPlaying);
        }
        return atDesk?Dip25(sinceSpark25):0;
    }
}
