using System;
using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class Survey {
    public Transform yard79,aged79;
    public MeshRenderer[] agedSurface79;
    public Material[] after79;
    Material[] before79;
    const int outdoorLayer79=30;
    int mask79;
    float far79;
    void Exterior79(bool active){
        if(!yard79||yard79.gameObject.activeSelf==active)return;
        if(active){
            mask79=cam.cullingMask;far79=cam.farClipPlane;
            cam.cullingMask=1<<outdoorLayer79;cam.farClipPlane=Mathf.Max(105,far79);
            cam.clearFlags=CameraClearFlags.SolidColor;
            cam.backgroundColor=new Color(.065f,.085f,.094f);
        }else{
            cam.cullingMask=mask79;cam.farClipPlane=far79;
            cam.clearFlags=bunkerClear;cam.backgroundColor=bunkerSky;
        }
        yard79.gameObject.SetActive(active);
        StartPowerLight27();
    }
    void Years79(bool active){
        if(!aged79||aged79.gameObject.activeSelf==active)return;
        if(before79==null){
            before79=new Material[agedSurface79.Length];
            for(int i=0;i<before79.Length;i++)before79[i]=agedSurface79[i].sharedMaterial;
        }
        for(int i=0;i<before79.Length;i++)agedSurface79[i].sharedMaterial=active?after79[i]:before79[i];
        if(active)Patina122();
        aged79.gameObject.SetActive(active);
        StartPowerLight27();
    }
    void Dolly79(float t){
        float back=Ease24(t,.045f,1),reveal=Ease24(t,.07f,.84f);
        var at=V.Lerp(new V(20.298f,5.786f,38.894f),new V(20.89f,6.437f,35.86f),back);
        var target=V.Lerp(new V(19.882f,5.43f,39.964f),new V(21.22f,6.182f,40.672f),reveal);
        cam.transform.SetPositionAndRotation(at,Q.LookRotation(target-at));
        cam.fieldOfView=Mathf.Lerp(54,66,reveal);

    }
    // Only used by an isolated, muted local player. No OS events or desktop capture.
    bool artTest79;
    bool Check79(){
        if(!artTest79)return false;
        artTest79=false;
        try{
            Expect61(!running&&SaveRoot19==folder&&page=="Title"&&SilentDiagnostics49,"local23 title and isolated save path");
            Expect61(yard79.childCount==10&&aged79.childCount==5&&!yard79.gameObject.activeSelf&&!aged79.gameObject.activeSelf,"two stages inactive");
            var original=cam.cullingMask;
            Control(0,Vector2.zero,Vector2.zero,false,false,false,true);
            CheckCover105("neu",Ziel105.NewGame);
            Expect61(page==""&&outside89&&age89==0,"new game via menu");
            VerifyEntry89();Years79(true);
            Expect61(Shader.GetGlobalFloat("_NetzStufe27")==6&&Shader.GetGlobalFloat("_BunkerAus27")==0,"independent Hof luminaire");
            for(int j=0;j<3;j++){
                Dolly79(j*.5f);Still19(System.IO.Path.Combine(folder,"jahre"+j+".png"),Screen.width);
            }
            Years79(false);
            for(int j=0;j<5;j++)Expect61(agedSurface79[j].sharedMaterial==before79[j],"restored original Hof material "+j);
            Expect61(cam.cullingMask==original,"interior visibility restored");
            Limits89();
            ResetGame();wake=5;clock=8;Look();cam.transform.localPosition=V.up*1.59f;
            powerStage=powerCue28=6;powerTime=7;SetSwitch(false);StartPowerLight27();
            Reload61("isolated local23");
            var saved=transform.position;
            var originalSave=System.IO.File.ReadAllText(StandFile);
            Open("Title");focusIndex=1;
            void Enter()=>Control(0,Vector2.zero,Vector2.zero,false,false,false,true);
            Enter();Expect61(newConfirm19&&!Loading105,"new game confirmation before cover");
            Enter();Expect61(!newConfirm19&&!Loading105&&page=="Title","back preserves save");
            focusIndex=0;Enter();
            CheckCover105("weiter",Ziel105.Resume);
            Expect61(page==""&&!outside89&&motor.enabled&&wake==5&&Vector3.Distance(saved,transform.position)<.001f,"continue at save");
            Expect61(powerStage==6&&!dimmed,"restore lit room");Capture61("weiter-bunker");
            Open("Title");focusIndex=1;Enter();focusIndex=1;Enter();
            CheckCover105("bestaetigt",Ziel105.NewGame);
            Expect61(outside89&&age89==0&&System.IO.File.ReadAllText(StandFile)==originalSave,"confirmed approach with original save until checkpoint");
            Debug.Log($"QA COMPLETE 79 local23 {Screen.width}x{Screen.height} peak={meter.peak} save={StandFile}");
        }catch(Exception ex){Debug.LogException(ex);}
        Quit();return true;
    }
}