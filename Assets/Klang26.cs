using UnityEngine;
using System.Collections.Generic;

public partial class Survey {
    readonly Dictionary<string,AudioClip[]> sounds26=new();
    readonly Dictionary<string,int> prev26=new();
    AudioSource[] close26;
    int voice26;
    float click26;
    int clickFrame26=-1;
    Transform soundRoot61;

    static AudioClip Clip61(string path){
        var clip=Resources.Load<AudioClip>(path);
        if(!clip)Debug.LogError("Missing sound "+path);
        return clip;
    }
    void FoleyBank26(){
        void Bank(string folder,string name,int n,int start=0){
            var clips=new AudioClip[n];
            for(int i=0;i<n;i++)clips[i]=Clip61(folder+"/"+name+(start+i));
            sounds26.Add(name,clips);
            prev26[name]=Random.Range(0,n);
        }
        foreach(string name in new[]{"LichtEin","LichtAus","FilterEin","FilterAus"})Bank("R26",name,4);
        foreach(string name in new[]{"Blatt","Lade","Last","Hahn","Griff","Marke"})Bank("R26",name,3);
        foreach(string name in new[]{"Schieber","Raste","Schluessel","Uhr","Zahn","Drehung","Deckel","Schalter","Relais",
            "Rollen","Anschlag","BuchAuf","BuchZu","Stoff","Lichtbogen","FunkAn","FunkAus","Hover","Taste",
            "Klinke","Scharnier","MotorAn","Bremse"})Bank("R61",name,3);
        Bank("R18","concrete",6,1);
        Bank("R18","metal",6,1);
        Bank("R61","wet",6,1);
        Bank("R18","drip",4,1);
        Bank("R18","approach",4,1);
        // Keep world impacts where they happened while the player walks away.
        soundRoot61=new GameObject("Raumton").transform;
        close26=new AudioSource[16];
        for(int i=0;i<close26.Length;i++)close26[i]=WorldSource61("Kontakt "+i);
    }
    AudioSource WorldSource61(string name,AudioClip loop=null){
        var t=new GameObject(name).transform;
        t.SetParent(soundRoot61,false);
        var s=t.gameObject.AddComponent<AudioSource>();
        s.playOnAwake=false;
        s.dopplerLevel=0;
        s.minDistance=1.5f;
        s.maxDistance=15;
        s.spatialBlend=1;
        s.rolloffMode=AudioRolloffMode.Linear;
        if(loop){
            s.clip=loop;
            s.loop=true;
            s.volume=0;
        }
        return s;
    }
    AudioClip Next26(string name){
        var options=sounds26[name];
        int i=prev26[name]=(prev26[name]+Random.Range(1,options.Length))%options.Length;
        return options[i];
    }
    AudioSource Effect61(AudioClip clip,Vector3 position,float level,float pitch,float blend=1,float range=10){
        var s=close26[voice26++%close26.Length];
        s.transform.position=position;
        s.spatialBlend=blend;
        s.maxDistance=range;
        s.clip=clip;
        s.pitch=pitch;
        s.volume=effects*level;
        s.Play();
        return s;
    }
    void Foley26(string name,Vector3 position,float level=.65f,bool near=false) {
        if(close26==null)return;
        Effect61(Next26(name),position,level,Random.Range(.969f,1.026f),near?0:1);
    }
    void TorchClick26(bool filter,bool on) {
        if(clickFrame26==Time.frameCount)return;
        clickFrame26=Time.frameCount;click26=.197f;
        Foley26((filter?"Filter":"Licht")+(on?"Ein":"Aus"),eye,on?.83f:.68f,true);
    }
}
