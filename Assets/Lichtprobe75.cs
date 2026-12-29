using System.Collections;
using System.IO;
using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Survey {
    // Temporary flags intersect the cone above/below its axis. The camera can still see the
    // target between the flag and the lamp, so any fall in brightness must be a cast shadow.
    IEnumerator CheckLight75(){
        yield return null;
        ResetGame();wake=5;clock=8;SetSwitch(true);torch=true;StartPowerLight27();
        var here=new V(-4.48f,.01f,4.74f);
        Arrive61(here,new V(-4.46f,1.03f,2.74f));
        DrawHands19(1);DrawHands19(1);
        var flag=GameObject.CreatePrimitive(PrimitiveType.Cube);
        flag.name="QA75 light flag";flag.GetComponent<Collider>().enabled=false;
        flag.transform.localScale=new V(.073f,.026f,.008f);
        flag.SetActive(false);
        try{
            for(int test=0;test<2;test++){
                if(test==1){CollectLamp();inspect19=0;torch=false;uvOn=true;DrawHands19(1);DrawHands19(1);}
                yield return null;
                DrawHands19(1);StartPowerLight27();
                string id=test==0?"weiss":"filter";
                var origin=(V)Shader.GetGlobalVector(test==0?"_TorchOrigin27":"_UVOrigin27");
                var beam=(V)Shader.GetGlobalVector(test==0?"_Beam":"_UVLamp");
                var q=Quaternion.LookRotation(beam,cam.transform.up);
                V target=origin+q*new V(0,.18f,1.34f);
                var p=cam.WorldToViewportPoint(target);
                var opposite=cam.WorldToViewportPoint(origin+q*new V(0,-.18f,1.34f));
                Expect61(beam.sqrMagnitude>.95f&&p.z>1,"real lens "+id);
                flag.transform.SetPositionAndRotation(origin+q*new V(0,.020f,.15f),q);
                var front=cam.WorldToViewportPoint(flag.transform.position);
                Expect61(V.Distance((Vector2)front,(Vector2)p)>.046f,"flag clear of line of sight "+id);
                float Luminance(string name,V sample){
                    var tex=new Texture2D(2,2,TextureFormat.RGB24,false);
                    try{
                        tex.LoadImage(File.ReadAllBytes(Path.Combine(folder,name+".png")));
                        float sum=0;
                        for(int j=-6;j<=6;j++)for(int i=-6;i<=6;i++)
                            sum+=tex.GetPixelBilinear(sample.x+i*.003f,sample.y+j*.0022f).maxColorComponent;
                        return sum/169;
                    }finally{Destroy(tex);}
                }
                Capture61(id);
                Expect61(Shader.GetGlobalFloat("_Cast63")>.5f,"depth enabled "+id);
                flag.SetActive(true);Capture61(id+"-abgedeckt");flag.SetActive(false);
                var full=Luminance(id,p);var dark=Luminance(id+"-abgedeckt",p);
                var lower=Luminance(id,opposite);var lowerDark=Luminance(id+"-abgedeckt",opposite);
                Debug.Log($"LIGHT75 {id} at {p} open {full:F3} dark {dark:F3} lower {lower:F3} after {lowerDark:F3} flag {front}");
                Expect61(full>.05f&&dark<full*.5f&&Mathf.Abs(lower-lowerDark)<.035f,"occlusion and vertical orientation "+id);
            }
        }finally{Destroy(flag);}
    }
}