using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;

public partial class Survey{
    readonly RaycastHit[] wallRays37=new RaycastHit[48];
    string wallPage37,wallCaption37="";
    readonly List<(GameObject item,int layer)> wallParts63=new();
    V wallPoint63,wallOut63,wallRight63,wallEye63;
    Q wallView63;
    Color wallColor63;
    CameraClearFlags wallClear63;
    int wallMask63;
    float wallFov63,wallDistance63,wallTime63,wallZoom63,wallFocus63,wallNear63,wallFar63;
    bool OnWall63=>wallPage37!=null&&page==wallPage37;
    static bool WallCandidate37(Collider c){
        if(!c||!c.enabled||c.GetComponent<Lesebuch29>())return false;
        if(c.name=="Field"&&c.bounds.size.y<.2f)return false;
        return c.name is "Photo" or "Plan" or "Section" or "Stores" or "Note" or
            "Plant" or "Record" or "Tag" or "Field" or "Druckblatt" or "Dienst" or "Auftrag" or "Bestand" or "Abzug" or "Melder";
    }
    bool FindWall37(out RaycastHit picked){
        picked=default;
        float found=float.PositiveInfinity,barrier=float.PositiveInfinity;
        int n=Physics.RaycastNonAlloc(eye,cam.transform.forward,wallRays37,5.5f,~0,QueryTriggerInteraction.Ignore);
        for(int i=0;i<n;i++){
            var hit=wallRays37[i];var c=hit.collider;
            if(WallCandidate37(c)){if(hit.distance<found){found=hit.distance;picked=hit;}}
            else if((c.bounds.size.y>=2.12f||c.GetComponentInParent<Fluegel>())&&hit.distance<barrier)barrier=hit.distance;
        }
        return found<barrier;
    }
    void LeaveWall63(){
        if(wallPage37==null)return;
        foreach(var p in wallParts63)if(p.item)p.item.layer=p.layer;
        wallParts63.Clear();
        cam.transform.SetLocalPositionAndRotation(wallEye63,wallView63);
        cam.fieldOfView=wallFov63;cam.cullingMask=wallMask63;
        cam.clearFlags=wallClear63;cam.backgroundColor=wallColor63;
        cam.nearClipPlane=wallNear63;cam.farClipPlane=wallFar63;
        Shader.SetGlobalFloat("_Probe",0);
        wallPage37=null;
    }
    void OpenWall37(Collider source){
        var b=source.bounds;
        if(b.size.y<.2f||Mathf.Min(b.size.x,b.size.z)>.19f)return;
        V normal=b.size.x<b.size.z?V.right:V.forward;
        if(V.Dot(eye-b.center,normal)<0)normal=-normal;
        V across=V.Cross(V.up,normal);
        float w=Mathf.Abs(V.Dot(b.size,across)), h=b.size.y;
        V center=b.center;
        var caption=new List<string>();
        bool board=source.name is "Dienst" or "Auftrag";
        bool phone=source.name is "Bestand" or "Abzug";
        string frame=source.name=="Bestand"?"Ausgabe":"Kohlepapier";
        bool original=source.name is "Tag" or "Stores";
        // Use the scene renderers, including a board shared by two documents. The hit box is not the frame.
        foreach(var r in FindObjectsByType<Renderer>(FindObjectsSortMode.None)){
            if(!r.enabled||r.transform.IsChildOf(transform))continue;
            var bounds=r.bounds;var delta=bounds.center-center;
            if(original&&(r.transform.parent!=source.transform.parent||r.gameObject==source.gameObject))continue;
            if(source.name=="Druckblatt"&&r.TryGetComponent<TextMesh>(out var text)&&text.text=="Rückstellen")continue;
            if(source.name=="Melder"){
                if(r.transform.parent!=source.transform.parent&&
                   !(r.name=="Ortspruefer"&&r.transform.root==source.transform.root))continue;
            }else if(board){
                if(r.transform.root.name!="Meldepult 19")continue;
                if(r.name!="Anschlagtafel"&&(!r.GetComponent<TextMesh>()||Mathf.Abs(delta.z)>.11f||Mathf.Abs(bounds.center.x-14.77f)>1.13f||Mathf.Abs(delta.y)>.72f))continue;
            }else if(phone){
                if(!r.transform.parent||r.transform.parent.name!=frame||Mathf.Abs(delta.z)>.12f)continue;
            }else{
                float rw=Mathf.Abs(V.Dot(bounds.size,across)),depth=Mathf.Abs(V.Dot(bounds.size,normal));
                float offset=V.Dot(delta,normal);
                if(offset-depth*.5f<-.085f||offset+depth*.5f>.123f||Mathf.Abs(V.Dot(delta,across))>w*.585f||
                    Mathf.Abs(delta.y)>h*.583f||rw>w*1.26f||depth>.36f||bounds.size.y>h*1.26f)continue;
                if(r.name.StartsWith("Seep")||r.name=="Leck")continue;
            }
            if(r.GetComponent<TextMesh>() is TextMesh label)caption.Add(label.text);
            if(r.gameObject.layer!=31){
                wallParts63.Add((r.gameObject,r.gameObject.layer));
                r.gameObject.layer=31;
            }
        }
        if(wallParts63.Count==0)return;
        wallCaption37=string.Join("\n",caption);
        wallPage37=page;wallTime63=0;wallZoom63=wallFocus63=1;
        wallEye63=cam.transform.localPosition;wallView63=cam.transform.localRotation;
        wallFov63=cam.fieldOfView;wallMask63=cam.cullingMask;
        wallColor63=cam.backgroundColor;wallClear63=cam.clearFlags;
        wallNear63=cam.nearClipPlane;wallFar63=cam.farClipPlane;
        if(board)center=new V(Mathf.Lerp(14.77f,center.x,.225f),-1.344f,center.z);
        wallPoint63=center+normal*(board||phone?.057f:.012f);wallOut63=normal;wallRight63=across;
        cam.fieldOfView=36;cam.cullingMask=1<<31;
        cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.037f,.033f,.027f);
        cam.nearClipPlane=.052f;cam.farClipPlane=12;
        float span=board?1.585f:phone?1.123f:source.name=="Melder"?1.28f:Mathf.Max(h,w/Mathf.Max(.6f,cam.aspect))*1.224f;
        wallDistance63=span/(2*Mathf.Tan(cam.fieldOfView*.5f*Mathf.Deg2Rad));
        Shader.SetGlobalFloat("_Probe",2);StartPowerLight27();PoseWall63(0);
        if(running||native61)Debug.Log("FB63 wall "+page+" retained "+wallParts63.Count+" renderers, lettering "+caption.Count);
    }
    void PoseWall63(float dt){
        wallTime63+=dt;
        if(!running)wallFocus63=Mathf.Clamp(wallFocus63+Input.mouseScrollDelta.y*.104f,1,1.86f);
        float zoom=page=="Photo"&&photoFocus25>0?1+.59f*photoFocus25:wallFocus63;
        wallZoom63=Mathf.MoveTowards(wallZoom63,zoom,dt*3.6f);
        var p=running?Vector2.zero:Window61(Input.mousePosition)-new Vector2(640,360);
        var motion=wallRight63*(-Mathf.Clamp(p.x/555,-1,1))+V.up*Mathf.Clamp(p.y/309,-1,1);
        float approach=reduced19?0:1-Ease24(wallTime63,0,.38f);
        V at=wallPoint63+motion*((wallZoom63-1)*wallDistance63*.166f);
        var drift=wallRight63*.063f*approach+(reduced19?V.zero:motion*.012f);
        var pos=at+(wallOut63*((1+.146f*approach)/wallZoom63)+drift)*wallDistance63;
        cam.transform.SetPositionAndRotation(pos,Q.LookRotation(at-pos,V.up));
    }
    bool WallHud37(){
        if(!OnWall63)return false;
        if(page=="Plan"&&aligned){
            Box(238,571,804,94,new Color(.027f,.024f,.019f,.88f));
            Text(annotation==""?"Welche Raumnummer fehlt auf der Ostseite?":annotation,640,580,19,ivory,false,true,720);
            for(int i=1;i<=3;i++)if(Button("0"+(2*i),365+180*i-150,613,110))MarkPlan(2*i);
        }
        Box(0,658,1280,62,new Color(.018f,.017f,.016f,.88f));
        Text(ProofPage39?"E    Schließen         Rad    Zoom         V    Belege vergleichen":"E    Schließen         Rad    Zoom",640,675,19,ivory,false,true);
        return true;
    }
}