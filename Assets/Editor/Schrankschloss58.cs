using UnityEngine;
using U=UnityEngine.Object;

public static partial class Production19 {
    public static void Schrankschloss58()=>Pass29(ApplySchrankschloss58);
    static void ApplySchrankschloss58(){
        var parts=Import56("Schrankschloss58");
        var body=game.lock26;
        if(!body||game.keys26.Length!=2||game.wheels26.Length!=2)
            throw new System.InvalidOperationException("Stückzahl assembly not found.");
        // Preserve the animated pivots, number text and click positions.
        foreach(var old in body.GetComponentsInChildren<MeshRenderer>(true))
            if(!old.GetComponent<TextMesh>())old.enabled=false;
        Part56(body,parts["Gehaeuse"]);
        foreach(var button in game.keys26)Part56(button,parts["Druecker"]);
        foreach(var drum in game.wheels26)Part56(drum,parts["Ziffernrolle"]);
    }
}

