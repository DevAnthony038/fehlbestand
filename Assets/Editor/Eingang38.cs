using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class Production19 {
    static void Eingang38Assets(){
        if(GameObject.Find("Bau17 Hauptzugang"))return;
        var filter=GameObject.Find("Frischluft26");
        if(!filter)throw new System.InvalidOperationException("Zuluft / Filter I missing");
        filter.SetActive(false); // The former filter facade, not the structural exterior wall.
        var entry=Node("Bau17 Hauptzugang",null,V.zero);
        var surround=Node("Halbrunde Laibung",entry,V.zero);
        Box(surround,"Kalk",P(-.824f,1.05f,.368f),P(.415f,2.1f,.575f));
        Box(surround,"Kalk",P(.824f,1.05f,.368f),P(.415f,2.1f,.575f));
        for(int i=0;i<13;i++){
            float a=(i+.5f)*Mathf.PI/13f;
            var voussoir=Box(surround,"Kalk",P(.686f*Mathf.Cos(a),2.02f+.686f*Mathf.Sin(a),.365f),P(.176f,.169f,.572f));
            voussoir.localRotation=Quaternion.Euler(0,0,(a-Mathf.PI/2)*Mathf.Rad2Deg);
        }
        Sign(entry,"Haupteingang",P(0,2.895f,.657f),180,.075f,.87f);
        var ladder=Node("Steigleiter",entry,V.zero);
        foreach(float x in new[]{-.267f,.267f}){
            Box(ladder,"Stahl",P(x,1.378f,.405f),P(.048f,2.733f,.066f));
            foreach(float y in new[]{.24f,1.24f,2.485f})Box(ladder,"Stahl",P(x,y,.247f),P(.079f,.067f,.309f));
        }
        for(int i=0;i<9;i++)Box(ladder,"Altmetall26",P(0,.222f+i*.29f,.461f),P(.552f,.033f,.054f));
        // Original concrete remains behind this shallow recess; no opening to the outside.
        Box(entry,"Stahl",P(0,2.756f,.372f),P(1.07f,.123f,.558f));
        Box(entry,"Altmetall26",P(0,2.68f,.411f),P(.86f,.04f,.47f));
        foreach(float x in new[]{-.417f,.417f})Box(entry,"Schwarz",P(x,2.652f,.427f),P(.022f,.028f,.477f));
        Box(entry,"Schwarz",P(0,2.652f,.663f),P(.856f,.028f,.022f));
        foreach(float x in new[]{-.088f,-.232f})Box(entry,"Stahl",P(x,2.611f,.551f),P(.031f,.117f,.031f));
        Box(entry,"Stahl",P(-.16f,2.554f,.551f),P(.171f,.035f,.034f));
        Hit(entry,"Eingangsleiter38",P(0,1.44f,.448f),P(.636f,2.68f,.192f));
    }
}

