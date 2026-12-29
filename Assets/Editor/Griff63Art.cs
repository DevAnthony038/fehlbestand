using System;
using UnityEditor;
using UnityEngine;

public static partial class Production19 {
    static void Griff63(){
        if(!game.mirrorGlove57||!game.mirror19||!game.mirror19.GetComponent<MeshFilter>())
            throw new InvalidOperationException("Handspiegel57 is required");
        var next=Import56("Spiegel63")["Griffhand"];
        if(next.bounds.size.magnitude<.42f||next.bounds.size.magnitude>.9f)
            throw new InvalidOperationException("Mirror hand scale");
        game.mirrorGlove57=next;
        EditorUtility.SetDirty(game);
        Debug.Log("ART63 rigid right grip. Existing frame and glass retained");
    }
    public static void ProbeGriff63()=>Pass29(Griff63);
}
