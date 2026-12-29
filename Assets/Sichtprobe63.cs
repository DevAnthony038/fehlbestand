using UnityEngine;
using System.Collections;
using System.IO;
using V=UnityEngine.Vector3;
using P=UnityEngine.Vector2;

public partial class Survey {
    IEnumerator CheckWalls63(){
        yield return null;
        ResetGame();clock=8;wake=5;
        powerTime=7;powerStage=powerCue28=6;
        foreach(var t in new[]{("Dienst",14.23f,11.38f),("Auftrag",15.29f,11.38f),("Bestand",17.98f,16.92f),("Abzug",21.12f,16.92f)}){
            bool first=t.Item3<13;
            foreach(bool dark in new[]{false,true}){
                string id=t.Item1+(dark?"-dunkel":"-hell");
                var feet=new V(first?14.77f:19.55f,-2.99f,first?14.15f:14.59f);
                var point=new V(t.Item2,-1.43f,t.Item3);
                SetSwitch(dark);torch=dark;StartPowerLight27();
                Arrive61(feet,point);yield return null;
                Capture61(id+"-raum");
                Select61(t.Item1);yield return null;
                Expect61(page==t.Item1&&!reach26.gameObject.activeSelf,"E opens "+id+" without pointing");
                for(int i=0;i<24;i++){Control(1/60f,P.zero,P.zero,false,false);yield return null;}
                ReadWall63(id);
                Control(.017f,P.zero,P.zero,true,true);
                Expect61(page==""&&V.Distance(transform.position,feet)<.06f,"return from "+id);
            }
        }
        Expect61(meter.peak==0&&meter.inputPeak==0,"muted");
    }
    void ReadWall63(string id){
        Expect61(OnWall63&&wallParts63.Count>=7&&wallCaption37.Length>19&&cam.cullingMask==(1<<31),"original parts "+id);
        Capture61(id);
        var img=new Texture2D(2,2,TextureFormat.RGB24,false);
        try{
            img.LoadImage(File.ReadAllBytes(Path.Combine(folder,id+".png")));
            int light=0,dark=0;
            for(int x=4;x<16;x++)for(int y=3;y<17;y++){
                var c=img.GetPixelBilinear(x/20f,y/20f);
                if(c.grayscale>.48f)light++;else if(c.grayscale<.29f)dark++;
            }
            Expect61(light>18&&dark>4,"paper and frame visible "+id+" lit="+light+" shadow="+dark);
        }finally{Destroy(img);}
    }
}