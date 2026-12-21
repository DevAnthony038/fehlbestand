using System;
using System.Linq;
using UnityEngine;
using U=UnityEngine.Object;

public static partial class Production19 {
    static bool Near32(float a,float b)=>Mathf.Abs(a-b)<.016f;
    public static void Register32()=>Pass29(()=>{
        var annex=Root("Registratur / 1944");
        var office=Root("Meldestelle");
        var hall=Root("U1 / register");
        var oldSign=annex.GetComponentsInChildren<TextMesh>(true)
            .Single(t=>t.text.Replace(" ","").Trim()=="ABLAGE");
        oldSign.gameObject.SetActive(false);
        var plate=inherited.Single(r=>r.transform.parent==annex&&r.name=="Bronze"&&
            Near32(r.bounds.center.x,14.8f)&&Near32(r.bounds.center.z,20.77f));
        plate.gameObject.SetActive(false);
        var source=office.GetComponentsInChildren<TextMesh>(true).Single(t=>t.text=="MELDESTELLE");
        var sign=U.Instantiate(source,annex);
        sign.gameObject.name="ABLAGE – Wandschrift";
        sign.transform.SetPositionAndRotation(P(14.8f,-.328f,20.816f),Quaternion.identity);
        sign.text="ABLAGE";

        var oldRail=inherited.Single(r=>r.transform.parent==annex&&r.name=="Iron"&&Near32(r.bounds.center.z,20.47f));
        oldRail.gameObject.SetActive(false);
        Box(annex,"Eisen",P(14.80f,-.492f,20.61f),P(4.05f,.085f,.115f));
        Box(annex,"Schwarz",P(14.80f,-.506f,20.55f),P(4.01f,.025f,.012f));
        foreach(float x in new[]{13.24f,14.28f,15.32f,16.36f})
            Box(annex,"Eisen",P(x,-.45f,20.71f),P(.096f,.067f,.19f));
        foreach(float x in new[]{14.51f,15.39f}){
            Box(game.fileRack,"Eisen",P(x,-.584f,20.49f),P(.092f,.19f,.071f));
            Box(game.fileRack,"Schwarz",P(x,-.506f,20.54f),P(.125f,.062f,.059f));
        }

        // Keep the existing moving object's footprint and collision, replacing only its visible construction.
        var shutter=game.shutter;
        var gate=inherited.Single(r=>r.transform.parent==shutter&&r.name=="Gate");
        gate.sharedMaterial=stock["Altmetall26"];
        int ribs=0;
        foreach(var old in inherited.Where(r=>r.transform.parent==shutter&&
            (r.name=="Iron"||r.name=="Paper"||r.name=="Rust"||r.GetComponent<TextMesh>()))){
            old.enabled=false;ribs++;
        }
        if(ribs!=18)throw new InvalidOperationException("Room 13 fascia count "+ribs);
        foreach(float z in new[]{23.015f,24.485f})
            Box(shutter,"Eisen",P(16.659f,-1.86f,z),P(.032f,2.13f,.043f));
        foreach(float y in new[]{-2.90f,-.82f})
            Box(shutter,"Eisen",P(16.659f,y,23.75f),P(.032f,.037f,1.48f));
        Box(shutter,"Grau",P(16.662f,-1.84f,23.75f),P(.016f,1.93f,1.32f));
        Box(shutter,"Eisen",P(16.636f,-2.61f,23.75f),P(.033f,.263f,1.41f));
        for(int i=0;i<2;i++){
            Box(shutter,"Eisen",P(16.625f,-1.665f,24.23f+i*.12f),P(.053f,.052f,.06f));
        }
        Box(shutter,"Messing",P(16.590f,-1.665f,24.29f),P(.033f,.028f,.174f));
        Sign(shutter,"13",P(16.647f,-1.19f,23.75f),90,.105f,.26f,"E8DABB");

        int hallPaint=0;
        foreach(var r in inherited.Where(r=>r.transform.parent==hall&&r.enabled&&r.gameObject.activeInHierarchy)){
            var b=r.bounds;
            if(r.name=="Floor"&&b.size.x>4f){r.sharedMaterial=stock["Estrich"];hallPaint++;}
            if(r.name=="Slag"&&b.center.y<0&&b.size.y>2.8f&&b.center.x>12.5f){
                r.sharedMaterial=stock["Kalk"];hallPaint++;
            }
        }
        Box(hall,"Grau",P(16.882f,-2.61f,19f),P(.014f,.75f,3.98f));
        Box(hall,"Eisen",P(16.874f,-2.228f,19f),P(.014f,.027f,3.98f));
        Debug.Log("FB32 flush Ablage lettering, index runner, room 13 panel and "+hallPaint+" corridor surfaces");
    });
}
