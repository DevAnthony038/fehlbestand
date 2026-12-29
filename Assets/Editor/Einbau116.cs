using System;
using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class Production19 {
    public static void Hof116()=>Pass29(()=>{
        var dawn=Root("Umladung / Schutzraum").Find("Morgenhof24");
        const string id="Hof116-Stiege";
        if(dawn.Find(id))throw new InvalidOperationException("Stair already extended");
        var portal=Model(null,id,new V(0,6.82f,0),0,null,"Morgen24");
        portal.SetParent(dawn,true);
        portal.gameObject.layer=dawn.gameObject.layer;
        Sign(portal,"BAU 17",new V(21.59f,2.437f,45.536f),180,.127f,.68f);
        Hit(portal,"Pflaster",new V(21.59f,-.09f,48.15f),new V(2.42f,.18f,2.30f));
        foreach(int side in new[]{-1,1}){
            Hit(portal,"Gelaender",new V(21.59f+side*1.211f,.50f,47.216f),new V(.169f,1.02f,3.55f));
            Hit(portal,"Stirn",new V(21.59f+side*1.014f,1.1f,45.32f),new V(.505f,2.20f,.38f));
            Hit(portal,"Bord",new V(21.59f+side*.952f,-.09f,46.25f),new V(.33f,.18f,1.50f));
        }
    });
}
