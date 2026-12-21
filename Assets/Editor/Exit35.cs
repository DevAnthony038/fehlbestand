using System;
using System.Linq;
using UnityEngine;

public static partial class Production19 {
    static void FixWinding35(string file){
        for(int i=0;i<4;i++){
            var mesh=Asset<Mesh>(art+"Mesh/"+file+"34-"+i+".asset");
            var indices=mesh.triangles;
            for(int j=0;j<indices.Length;j+=3)(indices[j+1],indices[j+2])=(indices[j+2],indices[j+1]);
            mesh.triangles=indices;
            UnityEditor.EditorUtility.SetDirty(mesh);
        }
    }
    public static void Exit35()=>Pass29(()=>{
        FixWinding35("Raum13");
        FixWinding35("Luftwache");

        var old=game.false22;var exit=game.exit22;var shell=exit.parent;
        foreach(var r in old.GetComponentsInChildren<Renderer>(true))r.enabled=false;
        foreach(var c in old.GetComponentsInChildren<Collider>(true))c.enabled=false;
        foreach(var r in exit.GetComponentsInChildren<Renderer>(true))r.enabled=false;
        foreach(Transform t in shell){
            if(t==old||t==exit)continue;
            if(t.name=="Torangel26"&&t.localPosition.x<0)t.gameObject.SetActive(false);
        }
        Box(shell,"Kalk",P(-.709f,1.117f,.018f),P(1.34f,2.24f,.208f),"Stillgelegter Einlass");
        var art35=Node("Schwere Bunkertür – Blender",exit,P(0,1.12f,-.015f));
        Blender34(art35,"Schleuse","Notausgang",Lack30("Schleusenlack35",0,new Color32(68,77,68,255)));
        FixWinding35("Schleuse");
        Sign(shell,"NOTAUSGANG",P(.705f,2.38f,-.154f),0,.085f,.86f,"EFE2BD");
        foreach(float x in new[]{.633f,.772f})Box(shell,"Messing",P(x,2.258f,-.114f),P(.019f,.019f,.051f));
        foreach(var t in UnityEngine.Object.FindObjectsByType<TextMesh>(FindObjectsInactive.Exclude)){
            if(t.text.Contains("HOFSTIEGE")&&t.text.Contains("WACHRAUM"))t.text="STILLGELEGT                    HOFSTIEGE";
            else if(t.text.Contains("Hofstiege")&&t.text.Contains("Wachraum"))t.text="Stillgelegt                     Hofstiege";
            else if(t.text.Trim().StartsWith("A")&&t.text.Trim().EndsWith("B")&&t.text.Replace(" ","").Trim()=="AB")t.gameObject.SetActive(false);
        }
        var lever=game.exitHandle24;
        lever.localPosition=P(.028f,1.12f,-.129f);
        foreach(var c in lever.GetComponentsInChildren<BoxCollider>(true))
            if(c.name=="TorB22")c.enabled=false; // The leaf's original hit shape covers the whole new door.
        Debug.Log("FB35 one visible emergency exit, old inlet closed off");
    });
}
