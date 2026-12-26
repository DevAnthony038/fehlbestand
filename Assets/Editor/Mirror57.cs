using UnityEngine;
public static partial class Production19 {
 public static void Mirror57()=>Pass29(ApplyMirror57);
    static void ApplyMirror57(){
  var parts=Import56("Handspiegel57");
  game.mirror19.GetComponent<MeshFilter>().sharedMesh=parts["Fassung"];
  game.mirror19.GetComponent<MeshRenderer>().sharedMaterial=stock["Werk"];
  game.silver19.GetComponent<MeshFilter>().sharedMesh=parts["Glas"];
  game.silver19.GetComponent<MeshRenderer>().sharedMaterial=stock["Werk"];
  game.silver19.SetLocalPositionAndRotation(Vector3.zero,Quaternion.identity);
  game.silver19.localScale=game.mirror19.localScale=Vector3.one;
  game.mirrorGlove57=parts["Griffhand"];
    }
}
