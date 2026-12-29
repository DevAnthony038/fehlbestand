using UnityEngine;
using V=UnityEngine.Vector3;
using P=UnityEngine.Vector2;
using Q=UnityEngine.Quaternion;

public partial class Survey {
    static readonly V start89=new(12.2f,7.88f,45.5f), hatch89=new(0,5.68f,-.475f), mark89=new(.02f,5.48f,.36f);
    bool outside89,approach89;
    float age89,scene89,pace89,step89,bob89;
    Q fromLook89;
    V from89;
    int boots89;
    bool AtHatch89=>Mathf.Abs(transform.position.x)<1.14f&&transform.position.z<=1.42f;
    bool Facing89=>V.Dot(transform.forward,V.back)>.27f&&V.Dot(cam.transform.forward,(hatch89-eye).normalized)>.535f;
    void Start89(){
        ResetGame();
        outside89=true;age89=scene89=pace89=step89=bob89=boots89=0;
        motor.enabled=false;
        transform.position=start89;cam.transform.localPosition=V.up*1.59f;
        yaw=180;pitch=3;Look();Exterior79(true);
        if(running)Debug.Log("FB89 exterior via new game");
    }
    void Stop89(){
        outside89=approach89=false;
        Shader.SetGlobalVector("_Eye89",Vector4.zero);
        HideShot89();
        Exterior79(false);
        if(motor&&!motor.enabled)motor.enabled=true;
    }
    void Chart89(){
        // Move only the real paper into the inspection view. The approach resumes at the same step.
        Exterior79(false);
        Inspect61(View61.Chart);
    }
    void Yard89(float dt,P move,P look,bool use){
        if(approach89){Sequence89(dt);return;}
        age89+=dt;
        if(!running&&(Input.GetKeyDown(KeyCode.M)||Input.GetKeyDown(KeyCode.Tab)||Input.GetKeyDown(KeyCode.I))){
            Chart89();return;
        }
        yaw+=look.x;pitch=Mathf.Clamp(pitch-look.y,-79,82);Look();
        var before=transform.position;
        float speed=!running&&Input.GetKey(KeyCode.LeftShift)?3.18f:2.14f;
        var p=before+transform.TransformDirection(V.ClampMagnitude(new V(move.x,0,move.y),1))*(dt*speed);
        // The paved strip narrows between the rubble banks and the entrance cheeks.
        p.z=Mathf.Clamp(p.z,.33f,46.5f);
        float join=Ease24(p.z,14,16);
        float center=1.2f*join+Mathf.Clamp(p.z-20,0,11);
        float width=Mathf.Lerp(.91f,2.12f,Ease24(p.z,1.38f,3.42f));
        width=Mathf.Lerp(width,1.32f,join)+.63f*Ease24(p.z,20,21)+.10f*Ease24(p.z,35,36);
        p.x=Mathf.Clamp(p.x,center-width,center+width);
        p.y=5.48f+.16f*Mathf.Clamp(p.z-20,0,15);
        // Sliding along the angled retaining wall must not accelerate the scout.
        p=V.MoveTowards(before,p,dt*speed);
        p.y=5.48f+.16f*Mathf.Clamp(p.z-20,0,15);
        transform.position=p;
        float dist=(p-before).magnitude;
        step89+=dist;pace89+=dist;
        bob89=Mathf.MoveTowards(bob89,dist>.0001f?1:0,dt*6);
        if(step89>.729f){
            step89-=.729f;boots89++;
            Sound(1,p+transform.right*(boots89%2==0?-.106f:.106f));
        }
        // Let the approach carry the gaze down to the hatch while the player walks straight.
        // Mouse input always wins and stopping leaves the view alone.
        if(p.z<4.1f&&before.z>p.z&&Mathf.Abs(look.y)<.012f&&V.Dot(transform.forward,V.back)>.75f){
            float tilt=Mathf.Lerp(2,56,Ease24(4.1f-p.z,.04f,3.23f));
            pitch=Mathf.MoveTowards(pitch,tilt,(before.z-p.z)*26f);
            Look();
        }
        float cycle=pace89*4.3095f;
        float bob=reduced19?0:bob89;
        cam.transform.localPosition=new V(.014f*bob*Mathf.Sin(cycle),1.59f-.012f*bob*Mathf.Cos(2*cycle),0);
        if(AtHatch89&&use&&Facing89){
            approach89=true;from89=p;fromLook89=cam.transform.rotation;scene89=0;
            if(running)Debug.Log("FB89 hatch "+p+" steps="+boots89);
        }
    }
    void Sequence89(float dt){
        float old=scene89-lead123;
        float time=scene89+=dt,t=time-lead123;
        float face=Ease24(time,0,.68f);
        transform.position=V.Lerp(from89,mark89,face);
        float kneel=Ease24(time,.38f,1.24f)*(1-Ease24(time,1.965f,2.91f));
        float pull=Ease24(time,1.47f,1.85f)*(1-Ease24(time,1.86f,2.07f));
        float struggle=Ease24(t,.89f,1.23f)*(1-Ease24(t,1.72f,2.89f));
        float sway=reduced19?0:struggle;
        cam.transform.position=transform.position+new V(-.027f*kneel+.017f*sway*Mathf.Sin(t*14.8f),
            1.59f-.807f*kneel+.039f*pull-.065f*Ease24(t,.17f,.78f)-.072f*Ease24(t,2,3.62f),-.22f*kneel);
        var axis=Q.LookRotation(hatch89-cam.transform.position);
        cam.transform.rotation=Q.Slerp(fromLook89,axis,face)*Q.Euler(-4.55f*struggle+3.9f*Ease24(t,2,3.8f),
            sway*1.85f*Mathf.Sin(10.9f*t),sway*3.1f*Mathf.Sin(t*12.7f)-(reduced19?0:2.55f*kneel)-2.2f*Ease24(t,2,3.8f));
        if(scene89-dt<1.297f&&time>=1.297f)Foley26("Griff",hatch89,.38f);
        if(scene89-dt<1.61f&&time>=1.61f)Foley26("Last",hatch89,.31f);
        if(scene89-dt<2.043f&&time>=2.043f)Foley26("Anschlag",hatch89,.46f);
        if(old<.96f&&t>=.96f)Foley26("Stoff",eye,.63f,true);
        if(old<1.71f&&t>=1.71f)Foley26("Stoff",eye,.38f,true);
        ShotPose89(t,struggle);
        float lid=Ease24(t,1.93f,3.93f);
        Shader.SetGlobalVector("_Eye89",new Vector4(lid,Ease24(t,1.56f,3.41f)*(reduced19?.35f:1),Ease24(t,2.59f,3.88f),0));
        if(t>=4.1f)Begin105(Ziel105.Indoor);
    }
    void Hud89(){
        if(approach89)return;
        if(AtHatch89){
            string action=Facing89?"E    Luke untersuchen":"Zur Luke hinuntersehen";
            Text(action,641,584,22,Color.black,false,true,605);
            Text(action,640,582,22,ivory,false,true,605);return;
        }
        if(transform.position.z<22&&transform.position.z>3){
            var marker=cam.WorldToViewportPoint(hatch89+V.up*.78f);
            if(marker.z>0&&marker.x>.025f&&marker.x<.975f&&marker.y>.09f&&marker.y<.92f){
                float x=1280*marker.x,y=720*(1-marker.y);
                Text("*",x+1,y+1,26,Color.black,true,true,34);
                Text("*",x,y,26,ivory,true,true,34);
            }
        }
        float a=1-Ease24(age89,7.6f,9.3f);
        if(a>.001f){
            Text("US-Aufklärung     ·     21. April 1945",68,71,20,new Color(.932f,.831f,.616f,a),false,false,780);
            Text("Am Kalkwerk hinunter zu Bau 17. Transportakten sichern.",68,104,25,new Color(.96f,.935f,.858f,a),false,false,940);
        }
        string cue=pace89<1.3f?"W A S D    Gehen         Maus    Umsehen         M    Marschskizze":"M    Marschskizze";
        Text(cue,641,638,19,Color.black,false,true,969);
        Text(cue,640,636,19,ivory,false,true,969);
    }
}