using UnityEngine;
using System.IO;
using System;

public partial class Survey {
    AudioClip alarm99;
    AudioSource horn99;
    const float level99=.66f;
    float Red99(float t){
        float pulse=reduced19||!flicker?1:.84f+.16f*Mathf.Cos(t*8.75f);
        return Ease24(t,0,.18f)*(1-Ease24(t,2.63f,3.36f))*pulse;
    }
    void Klaxon99(){
        const int rate=44100;
        // Pre-mixed from the original alarm and the same room's roller and impact recordings.
        if(!alarm99)alarm99=Clip61("Hof121");
        horn99=Effect61(alarm99,panel86.position+Vector3.up*.685f,level99,1,.84f,14);
        if(!running||!SilentDiagnostics49||string.IsNullOrWhiteSpace(folder))return;
        var raw=new float[alarm99.samples];
        if(!alarm99.GetData(raw,0))throw new InvalidOperationException("Alarm sample unavailable");
        using(var f=new BinaryWriter(File.Create(Path.Combine(folder,"Hof99.wav")))){
            f.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));f.Write(raw.Length*2+36);
            f.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));f.Write(16);f.Write((short)1);f.Write((short)1);
            f.Write(rate);f.Write(rate*2);f.Write((short)2);f.Write((short)16);
            f.Write(System.Text.Encoding.ASCII.GetBytes("data"));f.Write(raw.Length*2);
            foreach(float x in raw)f.Write((short)(32767*Mathf.Clamp(x*level99,-1,1)));
        }
        Debug.Log("QA99 alarm 0.000 s, source="+horn99.volume+" listener="+AudioListener.volume+" effects="+effects);
    }
}
