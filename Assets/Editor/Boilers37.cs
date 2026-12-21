using System;
using System.Linq;
using UnityEngine;

public static partial class Production19 {
    static void Boilers37Assets(){
        const string modelFile="Kesselfuesse";
        const string label="Kessel - Blender-Halterung";
        var room=Root("Air exchange");
        var bases=inherited.Where(r=>r&&r.enabled&&r.transform.parent==room&&
            r.name=="Iron"&&r.sharedMaterial&&r.sharedMaterial.name=="Sockel30"&&
            Mathf.Abs(r.bounds.center.z-21.81f)<.015f&&Mathf.Abs(r.bounds.center.y+2.84f)<.015f)
            .OrderBy(r=>r.bounds.center.x).ToArray();
        var tanks=inherited.Where(r=>r&&r.enabled&&r.gameObject.activeInHierarchy&&
            r.name=="Kessel"&&r.bounds.center.y<0&&
            Mathf.Abs(r.bounds.center.z-21.8433f)<.015f)
            .OrderBy(r=>r.bounds.center.x).ToArray();
        if(bases.Length!=3||tanks.Length!=3||
            bases.Where((r,i)=>Mathf.Abs(r.bounds.center.x-tanks[i].bounds.center.x)>.015f).Any())
            throw new InvalidOperationException("Expected three matching lower elevator-room boiler tanks and blocks");

        var casting=Lack30("Kesselguss37",1,new Color32(68,86,79,255));
        Transform template=null;
        foreach(var old in bases){
            var origin=old.bounds.center;
            origin.y=old.bounds.min.y;
            var at=room.InverseTransformPoint(origin);
            if(!template){
                template=Node(label,room,at);
                Blender34(template,modelFile,label,casting);
                FixWinding35(modelFile);
            }else{
                var copy=UnityEngine.Object.Instantiate(template,room);
                copy.name=label;
                copy.localPosition=at;
            }
            // Keep the original collision volume; only replace its block rendering.
            old.enabled=false;
        }
        Debug.Log("FB37: Blender mounting shoes and inspection covers installed on all three original lower elevator-room boilers");
    }

    public static void Boilers37()=>Pass29(Boilers37Assets);
}
