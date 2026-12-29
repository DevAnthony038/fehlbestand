using System.Collections;
using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class Survey {
    IEnumerator Check82(){
        yield return null;
        ResetGame();clock=7;wake=5;powerStage=powerCue28=6;powerTime=7;SetSwitch(false);images19=true;
        assigned=lineLatched=true;
        parts61.pin=parts61.left=parts61.right=parts61.box=parts61.tag=true;
        CollectLamp();Reset61(parts61);StartPowerLight27();
        var handset=new V(19.55f,-1.82f,16.04f);
        Arrive61(new V(19.55f,-2.986f,14.1f),handset);
        Select61("Ruf");Expect61(Listening90&&page=="","optional tap");
        ListenTick90(2);Expect61(Line90().Contains("Ami"),"first voice timecode");
        Listen90();Expect61(!Listening90&&!events19.Contains(heard90),"tap cancellable");
        Listen90();ListenTick90(14);Expect61(Line90().Contains("prächtig"),"second voice timecode");
        ListenTick90(3.2f);Reload61("monitor finished");
        Expect61(!Listening90&&events19.Contains(heard90)&&lineLatched,"no replay after load");
        Arrive61(new V(19.26f,-2.986f,13.43f),bins19[1].position);
        WerkProbe75("werkIssue81");yield return null;
        for(int i=0;i<222;i++)SlideH(1/60f);
        Expect61(unlockedH&&drawerOpen19&&!ChestMoving19,"full drawer run");
        Arrive61(new V(18.95f,-2.986f,9.65f),new V(17.1245f,-1.535f,10.47f));
        torch=false;Capture61("riemen");torch=true;Capture61("riemen-licht");
        var rack106=GameObject.Find("Tragriemen – Rückgabe").transform;
        Expect61(rack106.GetComponentsInChildren<TextMesh>().Length==1&&rack106.GetComponentsInChildren<Collider>().Length==0,"r18 single label, no new target");
        Expect61(Shader.GetGlobalFloat("_Cast63")==1&&cone63,"r18 beam depth on");
        foreach(string part in new[]{"Bohle","Schlaufen"}){
            var m=rack106.Find(part);
            Expect61(m&&m.gameObject.activeInHierarchy&&m.GetComponent<Renderer>().isVisible&&(cone63.cullingMask&(1<<m.gameObject.layer))!=0,"r18 visible in beam "+part);
        }
        torch=false;
        Arrive61(new V(19.55f,-2.986f,8.45f),tagsI[1].position);
        WerkProbe75("werkSend81");yield return null;
        Expect61(releasedH&&parts61.report,"load and documents retained");
        for(int i=0;i<240;i++)SlideH(1/60f);
        foreach(float x in new[]{13.17f,15.86f}){
            Arrive61(new V(x,-2.986f,18.71f),index83.position);
            torch=x>15;Capture61(x>15?"register-rechts":"register-links");
        }
        torch=false;Arrive61(new V(14.55f,-2.986f,19),index83.position);
        WerkProbe75("werkFile83");yield return null;
        for(int i=0;i<181;i++){
            MoveRecords(1/60f);
            if(i==11)Expect61(fileTime==0&&drawer83.localPosition.z<0,"drawer closes before rack moves");
            if(i==87)Capture61("register-fahrt");
        }
        Capture61("register-durchgang");
        Expect61(rollers100.Length==2&&Q.Angle(rollers100[0].localRotation,Q.AngleAxis(1.57f/.051f*Mathf.Rad2Deg,V.forward))<.1f,"rollers follow rail");
        Expect61(!collected&&fileTime==1,"drawer opens without reading");
        Reload61("rack opened");
        Inspect61(View61.Map);Capture61("plan-ost");Exit61();
    }
}