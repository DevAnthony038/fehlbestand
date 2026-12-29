using UnityEngine;
using V=UnityEngine.Vector3;
public partial class Survey {
    // Timings match Staging~/Foley/Aufnahmen/Funk.de.Entwurf.srt.
    // No speech is bundled. The radio uses the existing switch noise and a caption track.
    const string heard90="Leitung 17 · mitgehört";
    static readonly V phone90=new(19.55f,-1.47f,16.71f);
    float radio90;
    bool Listening90=>radio90>0;
    string Line90(){
        float t=radio90;
        if(t>=.24f&&t<4.21f)return "Ach, übrigens, wir haben vorhin noch einen Ami erwischt.";
        if(t>=4.36f&&t<6.69f)return "Der sitzt jetzt unten im Bunker.";
        if(t>=6.86f&&t<10.12f)return "Die Eingangstür ist wie vorgesehen zugeschweißt.";
        if(t>=10.32f&&t<12.07f)return "Die Anlage ist dicht.";
        if(t>=12.53f&&t<13.65f)return "[Kurzes Lachen]";
        if(t>=13.68f&&t<16.94f)return "Na, der wird sich da unten ja prächtig amüsieren.";
        return "";
    }
    void Listen90(){
        if(Listening90){Stop90();return;}
        if(events19.Contains(heard90))return;
        radio90=.001f;Foley26("FunkAn",phone90,.53f);
    }
    void Stop90(){
        radio90=0;Foley26("FunkAus",phone90,.47f);
    }
    void ListenTick90(float dt){
        if(!Listening90)return;
        if((eye-phone90).sqrMagnitude>20){Stop90();return;}
        radio90+=dt;
        if(radio90>=17.12f){
            events19.Add(heard90);RequestStand();Stop90();
        }
    }
    void ListenHud90(){
        var words=Line90();
        if(words=="")return;
        string id=radio90<12.46f?"Funk   ·   I":"Funk   ·   II";
        Text(id,641,581,18,Color.black,false,true,260);
        Text(id,640,579,18,paleGold25,false,true,260);
        Text(words,641,613,25,Color.black,false,true,1168);
        Text(words,640,611,25,ivory,false,true,1168);
    }
}