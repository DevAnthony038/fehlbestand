using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Survey {
    Camera cone63;
    RenderTexture range63;
    Shader depthShader63;
    const int coneSize63=640;
    void ReleaseCone63(){
        Shader.SetGlobalFloat("_Cast63",0);
        if(range63){range63.Release();Destroy(range63);}
        if(cone63)Destroy(cone63.gameObject);
    }
    // The cone comes from the lens, so a shelf outside the eye's line of sight can still block it.
    void CastCone63(){
        Shader.SetGlobalFloat("_Cast63",0);
        if(AtBench61&&!Fixed92||OnWall63||InTitle||InBook26||EntryActive38||WakeTorch27||search19)return;
        V uv=Shader.GetGlobalVector("_UVLamp");
        bool filter=uv.sqrMagnitude>.01f;
        V forward=filter?uv:(V)Shader.GetGlobalVector("_Beam");
        if(forward.sqrMagnitude<.01f)return;
        V origin=Shader.GetGlobalVector(filter?"_UVOrigin27":"_TorchOrigin27");
        if(!cone63){
            depthShader63=Resources.Load<Shader>("Strahltiefe63");
            if(!depthShader63||!depthShader63.isSupported)throw new System.InvalidOperationException("Flashlight depth shader unavailable");
            range63=new RenderTexture(coneSize63,coneSize63,24,RenderTextureFormat.RFloat,RenderTextureReadWrite.Linear){
                name="Lichtkegel · Tiefentest",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp,antiAliasing=1
            };
            range63.Create();
            cone63=new GameObject("Fassung · Lichtschatten").AddComponent<Camera>();
            cone63.enabled=false;cone63.targetTexture=range63;
            cone63.clearFlags=CameraClearFlags.SolidColor;cone63.backgroundColor=Color.white;
            cone63.allowMSAA=false;cone63.allowHDR=false;cone63.useOcclusionCulling=false;
            cone63.nearClipPlane=.034f;cone63.farClipPlane=16;cone63.aspect=1;
            cone63.fieldOfView=2*Mathf.Atan(.688f)*Mathf.Rad2Deg;
        }
        cone63.transform.SetPositionAndRotation(origin,Quaternion.LookRotation(forward,cam.transform.up));
        cone63.cullingMask=cam.cullingMask&~((1<<31)|(1<<28));
        var prev=RenderTexture.active;
        try{cone63.RenderWithShader(depthShader63,"RenderType");}
        finally{RenderTexture.active=prev;}
        Shader.SetGlobalTexture("_Range63",range63);
        Shader.SetGlobalMatrix("_Cone63",cone63.worldToCameraMatrix);
        Shader.SetGlobalFloat("_Cast63",1);
    }
}