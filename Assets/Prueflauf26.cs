using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Survey {
    readonly HashSet<string> handsSeen26=new();
    void CheckHand26(float before){
        if(!reaching26||captureSet19==null)return;
        float a=reachLength26*.396f;
        if(before>=a||reachTime26<a)return;
        string stem="hand"+contact26;
        if(!captureSet19.Contains(","+stem+",")||!handsSeen26.Add(stem))return;
        DrawHands19(0);
        if(!reach26.gameObject.activeSelf){Debug.Log("FB26 obscured "+contact26);return;}
        Still19(Path.Combine(folder,stem+".png"),1280);
    }
    int tapsTest26;
    bool CheckSound26(float t,float dt){
        if(t<=dt+.00001f)CollectLamp();
        Control(dt,Vector2.zero,Vector2.zero,false,false);
        int i=tapsTest26;
        if(t>=.679f+i*.479f&&i<16){
            bool uv=i>=8,on=i%2==0;
            string type=(uv?"Filter":"Licht")+(on?"Ein":"Aus");
            int prior=prev26[type];
            SwitchLamp19(uv?2:1);
            var active=close26[(voice26+close26.Length-1)%close26.Length];
            if(Slot25!=(on?uv?2:1:0)||click26<=0||prev26[type]==prior||!active.clip||!active.clip.name.StartsWith(type)||!active.isPlaying)
                Debug.LogError("FB26 lamp transient failed "+type);
            Debug.Log("FB26 lamp "+i+" "+active.clip.name+" @ "+(meter.used/(float)AudioSettings.outputSampleRate)+" pitch="+active.pitch+" peak="+meter.peak);
            tapsTest26++;
        }
        if(t<8.648f)return false;
        if(meter.capture==null||meter.used<AudioSettings.outputSampleRate*6||meter.peak<.06f||meter.peak>=.976f||tapsTest26!=16)
            Debug.LogError("FB26 player audio failed");
        return true;
    }
    bool CheckPace26(float t,float dt){
        if(t<.49f){
            Control(dt,Vector2.zero,new Vector2(Mathf.DeltaAngle(yaw,180),Mathf.DeltaAngle(78,pitch)),false,false);
            return false;
        }
        bool moving=t<2.61f;
        sprintKey26=t>.97f&&t<2.61f;
        crouch19=t>1.703f&&t<2.65f;
        V a=transform.position;
        Control(dt,moving?Vector2.up:Vector2.zero,Vector2.zero,false,false);
        float speed=(transform.position-a).magnitude/Mathf.Max(.001f,dt);
        if(duck19>0&&dash26>0)Debug.LogError("FB26 crouch sprint failed");
        void Measure(float time,string id,float goal,float h){
            if(t<time||t-dt>=time)return;
            Debug.Log("FB26 "+id+" speed="+speed+" height="+motor.height+" eye="+cam.transform.localPosition.y+" stride="+StepLength26);
            if(Mathf.Abs(speed-goal)>.15f||Mathf.Abs(motor.height-h)>.009f)Debug.LogError("FB26 gait failed "+id);
            DrawHands19(0);Still19(folder+"/"+id+".png",1280);
        }
        Measure(.896f,"gehen",2.06f,1.77f);
        Measure(1.539f,"laufen",3.642f,1.77f);
        Measure(2.193f,"schleichen",1.19f,.954f);
        Measure(2.456f,"schleichen2",1.19f,.954f);
        Measure(3.086f,"aufstehen",0,1.77f);
        return t>=3.18f;
    }
    // Batch-only inspection. Exercise the same motion functions and colliders as the player.
    void CheckArcs26(){
        try{
            ResetGame();wake=5;motor.enabled=false;
            Shader.SetGlobalFloat("_Title19",0);
            Shader.SetGlobalVector("_Beam",V.zero);
            Shader.SetGlobalFloat("_PowerStage",6);
            SetUpperSky23(8);
            int steps=0;
            var peaks=new Dictionary<string,(float d,float a)>();
            void Sample(Transform root,float angle){
                Physics.SyncTransforms();steps++;
                foreach(var c in root.GetComponentsInChildren<BoxCollider>()){
                    if(!c.enabled)continue;
                    var t=c.transform;
                    var check=Physics.OverlapBox(t.TransformPoint(c.center),V.Scale(c.size,t.lossyScale)*.5f,t.rotation,~0,QueryTriggerInteraction.Ignore);
                    foreach(var b in check){
                        if(b.transform.IsChildOf(root)||b==motor)continue;
                        if(!Physics.ComputePenetration(c,t.position,t.rotation,b,b.transform.position,b.transform.rotation,out var dir,out float depth)||depth<.0005f)continue;
                        string key=root.name+" "+root.GetSiblingIndex()+" / "+c.name+" vs "+b.transform.root.name+" / "+b.name+" "+b.bounds.center;
                        if(!peaks.TryGetValue(key,out var entry)||depth>entry.d)peaks[key]=(depth,angle);
                    }
                }
            }
            foreach(var leaf in leaves){
                foreach(int side in new[]{1,-1}){
                    var origin=leaf.transform.position;
                    V at=origin+new V(-Mathf.Sign(origin.x)*side*2.345f,0,leaf.reversed26?-.665f:.665f);
                    if(!leaf.Use(at))throw new Exception("door handle");
                    float travel=0;
                    while(leaf.Busy&&travel<4){
                        leaf.Advance(1f/120,at);
                        travel+=1f/120;
                        Sample(leaf.transform,Quaternion.Angle(leaf.transform.rotation,Quaternion.identity));
                    }
                    if(leaf.Busy||leaf.open!=(side>0))throw new Exception("swing "+leaf.name);
                }
                Debug.Log("FB26 out and back "+leaf.name);
            }
            for(int j=0;j<=180;j++){
                float u=j/180f;
                lockerT26=u;PoseLocker26();Sample(lockerDoor26,u);
                SetGate24(true,u);SetGate24(false,u);
                Sample(false22,u);Sample(exit22,u);
                if(j%45==0){
                    void View(string key,V pos,V aim){
                        cam.transform.SetPositionAndRotation(pos,Quaternion.LookRotation(aim-pos));
                        DrawHands19(.25f);
                        Still19(Path.Combine(folder,key+j+".png"),1280);
                    }
                    View("landing",new V(20.85f,6.59f,38.52f),new V(20.85f,6.19f,40.8f));
                    View("reverse",new V(21.54f,7.164f,42.673f),new V(21.575f,5.847f,40.087f));
                }
            }
            SetGate24(true,0);
            foreach(var pos in new[]{new V(21.57f,6.59f,40.39f),new V(21.57f,5.73f,40.39f),new V(21.57f,6.923f,41.48f),new V(21.57f,6.056f,41.48f)}){
                cam.transform.SetPositionAndRotation(pos,Quaternion.LookRotation(new V(21.57f,5.038f,40.956f)-pos));
                DrawHands19(.25f);
                var id=(pos.z<41?"lower":"stair")+(pos.y>6.2f?"Eye":"Low");
                Still19(Path.Combine(folder,id+".png"),1440);
            }
            foreach(var item in peaks)Debug.LogWarning($"FB26 arc {item.Key} depth={item.Value.d:F4} at {item.Value.a:F3}");
            Debug.Log($"FB26 arcs samples={steps} overlaps={peaks.Count}");
            Debug.Log("QA COMPLETE sweep");
        }catch(Exception e){Debug.LogException(e);}
        finally{Quit();}
    }
}
