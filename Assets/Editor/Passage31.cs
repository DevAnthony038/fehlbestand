using System;
using System.Linq;
using UnityEngine;
public static partial class Production19 {
    public static void Passage31()=>Pass29(()=>{
        var office=Root("Meldestelle");
        var strips=inherited.Where(r=>r.transform.parent==office&&r.name=="Iron"&&
            Mathf.Abs(r.bounds.center.z-17.08f)<.015f&&Mathf.Abs(r.bounds.size.y-2.2f)<.02f).ToArray();
        if(strips.Length!=2)throw new InvalidOperationException("Expected both old doorway strips");
        foreach(var strip in strips)strip.gameObject.SetActive(false);
        var old=Root("Schiene mit Konsolen");
        old.gameObject.SetActive(false);
        var slide=Node("Regalführung31",null,P(0,0,0));
        Box(slide,"Eisen",P(16.79f,-.353f,15.10f),P(.18f,.094f,3.98f));
        Box(slide,"Schwarz",P(16.697f,-.372f,15.10f),P(.012f,.026f,3.94f));
        for(int i=0;i<4;i++){
            Box(slide,"Eisen",P(16.899f,-.283f,13.43f+1.12f*i),P(.18f,.079f,.14f));
        }
        foreach(float z in new[]{13.64f,14.68f}){
            Box(game.shelfH,"Eisen",P(16.62f,-.46f,z),P(.106f,.23f,.105f));
            Box(game.shelfH,"Schwarz",P(16.695f,-.371f,z),P(.075f,.072f,.14f));
        }
        Debug.Log("FB31 passage strips removed; slide mounts follow the shelf");
    });
}
