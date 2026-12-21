using UnityEngine;
using System.Collections.Generic;

public partial class Survey {
    readonly Dictionary<string,AudioClip[]> sounds26=new();
    readonly Dictionary<string,int> prev26=new();
    AudioSource[] close26;
    int voice26;
    float click26;
    int clickFrame26=-1;
    void FoleyBank26(){
        foreach(string name in new[]{"LichtEin","LichtAus","FilterEin","FilterAus","Blatt","Lade","Last","Hahn","Griff","Marke"}){
            int n=(name.EndsWith("Ein")||name.EndsWith("Aus"))?4:3;
            var clips=new AudioClip[n];
            for(int i=0;i<n;i++){
                clips[i]=Resources.Load<AudioClip>("R26/"+name+i);
                if(!clips[i])Debug.LogError("Missing sound "+name+i);
            }
            sounds26[name]=clips;
            prev26[name]=Random.Range(0,n);
        }
        close26=new AudioSource[9];
        for(int i=0;i<close26.Length;i++){
            var t=new GameObject("Handgeräusch "+i).transform;
            t.SetParent(transform,false);
            var s=close26[i]=t.gameObject.AddComponent<AudioSource>();
            s.playOnAwake=false;s.maxDistance=9;s.minDistance=1.5f;s.dopplerLevel=0;
        }
    }
    void Foley26(string name,Vector3 position,float level=.65f,bool near=false) {
        if(close26==null)return;
        var options=sounds26[name];
        int i=prev26[name]=(prev26[name]+Random.Range(1,options.Length))%options.Length;
        var s=close26[voice26++%close26.Length];
        s.transform.position=position;s.spatialBlend=near?0:.68f;
        s.clip=options[i];s.pitch=Random.Range(.969f,1.026f);s.volume=effects*level;
        s.Play();
    }
    void TorchClick26(bool filter,bool on) {
        if(clickFrame26==Time.frameCount)return;
        clickFrame26=Time.frameCount;click26=.197f;
        Foley26((filter?"Filter":"Licht")+(on?"Ein":"Aus"),eye,on?.83f:.68f,true);
    }
}
