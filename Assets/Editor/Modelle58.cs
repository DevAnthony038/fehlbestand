using System;
using System.Linq;
using UnityEngine;
using U=UnityEngine.Object;

public static partial class Production19 {
    public static void Modelle58()=>Pass29(()=>{
        Import56("Hauptschacht56");
        ApplyMirror57();
        ApplyHofstiege58();
        ApplySchrankschloss58();
        var slider=game.shutter.Cast<Transform>().Single(t=>t.name.StartsWith("Schiebet")&&t.name.EndsWith("Blender"));
        foreach(var f in slider.GetComponentsInChildren<MeshFilter>(true))U.DestroyImmediate(f.gameObject);
        Blender34(slider,"Raum13V58","Schiebetuer 13",Lack30("Tuerlack58",0,new Color32(64,78,73,255)));
        FixWinding35("Raum13V58");
        var rail=Node("Laufschiene am oberen Traeger 13",null,P(16.72f,-1.89f,23.75f));
        Blender34(rail,"Raum13Rail","Obere Laufschiene 13",Lack30("Schienenlack13",0,new Color32(59,68,61,255)));
        FixWinding35("Raum13Rail");
        foreach(var t in U.FindObjectsByType<TextMesh>(FindObjectsInactive.Exclude)){
            if(t.text.Contains("HOFSTIEGE")&&t.text.Contains("EINLASS"))
                t.text="HOFSTIEGE                          STILLGELEGT";
            else if(t.text.Contains("Hofstiege")&&t.text.Contains("Einlass"))
                t.text=t.text.Replace("Einlass","Stillgelegt");
        }
        Debug.Log("FB58 all five Blender models integrated");
    });
}