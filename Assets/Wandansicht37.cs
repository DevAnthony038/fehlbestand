using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Survey{
    readonly RaycastHit[] wallRays37=new RaycastHit[48];
    string wallPage37,wallCaption37="";
    Camera wallCamera37;
    RenderTexture wallTexture37;
    float wallRatio37,wallOpened37;
    static bool WallCandidate37(Collider c){
        if(!c||!c.enabled||c.GetComponent<Lesebuch29>())return false;
        return c.name is "Photo" or "Plan" or "Section" or "Stores" or "Note" or
            "Plant" or "Record" or "Tag" or "Field" or "Druckblatt" or "Dienst" or "Auftrag" or "Bestand" or "Abzug" or "Melder";
    }
    bool FindWall37(out RaycastHit picked){
        picked=default;
        float found=float.PositiveInfinity,barrier=float.PositiveInfinity;
        int n=Physics.RaycastNonAlloc(eye,cam.transform.forward,wallRays37,Mathf.Infinity,~0,QueryTriggerInteraction.Ignore);
        for(int i=0;i<n;i++){
            var hit=wallRays37[i];var c=hit.collider;
            if(WallCandidate37(c)){if(hit.distance<found){found=hit.distance;picked=hit;}}
            else if((c.bounds.size.y>=2.12f||c.GetComponentInParent<Fluegel>())&&hit.distance<barrier)
                barrier=hit.distance;
        }
        return found<barrier;
    }
    void OpenWall37(Collider source){
        var b=source.bounds;
        if(b.size.y<.2f||Mathf.Min(b.size.x,b.size.z)>.19f)return;
        V normal=b.size.x<b.size.z?V.right:V.forward;
        if(V.Dot(eye-b.center,normal)<0)normal=-normal;
        V across=V.Cross(V.up,normal);
        float w=Mathf.Abs(V.Dot(b.size,across)), h=b.size.y;
        V center=b.center;
        var chosen=new List<(GameObject o,int layer)>();
        var caption=new List<string>();
        bool originalFramedBoard=source.name is "Tag" or "Stores";
        foreach(var r in FindObjectsByType<Renderer>(FindObjectsSortMode.None)){
            if(!r.enabled)continue;
            if(originalFramedBoard && (r.transform.parent!=source.transform.parent || r.gameObject==source.gameObject))continue;
            var bounds=r.bounds;
            var d=bounds.center-center;
            float rw=Mathf.Abs(V.Dot(bounds.size,across));
            float depth=Mathf.Abs(V.Dot(bounds.size,normal));
            float offset=V.Dot(d,normal);
            if(offset-depth*.5f<-.08f||offset+depth*.5f>.12f||Mathf.Abs(V.Dot(d,across))>w*.56f||
                Mathf.Abs(d.y)>h*.57f||rw>w*1.25f||depth>.36f||bounds.size.y>h*1.22f)continue;
            if(r.GetComponent<TextMesh>() is TextMesh lettering)caption.Add(lettering.text);
            chosen.Add((r.gameObject,r.gameObject.layer));
        }
        if(chosen.Count==0)return;
        if(running&&originalFramedBoard){
            int trim=chosen.FindAll(item=>item.o.name=="Graphite").Count;
            if(caption.Count!=1||trim!=4||chosen.Exists(item=>item.o.name!="Graphite"&&item.o.name!="Bronze"&&item.o.name!="Brass"&&item.o.name!="Paper"&&!item.o.GetComponent<TextMesh>()))
                throw new System.InvalidOperationException("Incorrect wall document parts: "+source.name+" "+string.Join(",",chosen.ConvertAll(item=>item.o.name)));
            Debug.Log("FB41 "+source.name+" original four frame rails and single text; no props");
        }
        if(!wallCamera37){
            var go=new GameObject("Manuskriptkamera");
            go.transform.SetParent(transform,false);
            wallCamera37=go.AddComponent<Camera>();wallCamera37.enabled=false;
            wallCamera37.cullingMask=1<<31;wallCamera37.orthographic=true;
            wallCamera37.nearClipPlane=.30f;wallCamera37.farClipPlane=2.2f;
            wallCamera37.clearFlags=CameraClearFlags.SolidColor;
            wallCamera37.backgroundColor=new Color(.025f,.021f,.017f);
        }
        wallRatio37=Mathf.Clamp(w/h,.51f,2.4f);
        const int height=1000;
        int width=Mathf.RoundToInt(height*wallRatio37);
        if(!wallTexture37||wallTexture37.width!=width){
            if(wallTexture37){wallTexture37.Release();Destroy(wallTexture37);}
            wallTexture37=new RenderTexture(width,height,24,RenderTextureFormat.Default);
        }
        wallCamera37.targetTexture=wallTexture37;
        wallCamera37.aspect=wallRatio37;
        wallCamera37.orthographicSize=h*.564f;
        wallCamera37.transform.SetPositionAndRotation(center+normal*1.75f,Quaternion.LookRotation(-normal,V.up));
        float oldProbe=Shader.GetGlobalFloat("_Probe");
        var beam=Shader.GetGlobalVector("_Beam");var uv=Shader.GetGlobalVector("_UVLamp");
        try{
            foreach(var item in chosen)item.o.layer=31;
            Shader.SetGlobalFloat("_Probe",2);Shader.SetGlobalVector("_Beam",V.zero);Shader.SetGlobalVector("_UVLamp",V.zero);
            wallCamera37.Render();
        }finally{
            foreach(var item in chosen)item.o.layer=item.layer;
            Shader.SetGlobalFloat("_Probe",oldProbe);Shader.SetGlobalVector("_Beam",beam);Shader.SetGlobalVector("_UVLamp",uv);
        }
        wallCaption37=string.Join("\n",caption);
        wallPage37=page;
        wallOpened37=Time.unscaledTime;
    }
    bool WallHud37(){
        if(page!=wallPage37||!wallTexture37)return false;
        Box(-2000,-2000,5300,5000,new Color(.012f,.016f,.013f,.88f));
        float a=reduced19?1:Mathf.SmoothStep(0,1,Mathf.Clamp01((Time.unscaledTime-wallOpened37)/.24f));
        float h=Mathf.Min(595,940/wallRatio37)*Mathf.Lerp(.91f,1,a);
        float w=h*wallRatio37;
        GUI.DrawTexture(new Rect(640-w*.5f,338-h*.5f,w,h),wallTexture37);
        if(page=="Plan"&&aligned){
            Text(annotation==""?"Welche Raumnummer fehlt auf der Ostseite?":annotation,640,594,19,ivory,false,true,720);
            for(int i=1;i<=3;i++)if(Button("0"+(2*i),365+180*i-150,618,110))MarkPlan(2*i);
        }
        Text(ProofPage39?"E    Schließen       V    Belege vergleichen":"E    Schließen",640,678,18,ivory,true,true);
        return true;
    }
}
