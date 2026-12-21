using System;
using System.Linq;
using UnityEngine;
public static partial class Production19 {
    public static void RestoreR17()=>Pass29(()=>{
        var rig=Root("R17 assembly");
        var old=rig.Find("Vent").GetComponent<Renderer>();
        var column=inherited.Single(r=>r.transform.parent==rig&&r.name=="Graphite"&&
            Mathf.Abs(r.bounds.center.x-18.02f)<.015f&&Mathf.Abs(r.bounds.center.z-26.14f)<.015f);
        var replacement=rig.Find("Luftwache – Regler und Stütze – Blender");
        if(!replacement||old.enabled||column.enabled)throw new InvalidOperationException("R17 restore precondition");
        if(replacement.GetComponentsInChildren<Collider>().Length!=0)throw new InvalidOperationException("Replacement must be visual only");
        replacement.gameObject.SetActive(false);
        old.enabled=true;column.enabled=true;
        if(!rig.Find("Supply")||!rig.Find("Spare")||!rig.Find("Blind"))throw new InvalidOperationException("Missing R17 original controls");
        Debug.Log("FB36 original R17 housing and support restored; original controls unchanged");
    });
}
