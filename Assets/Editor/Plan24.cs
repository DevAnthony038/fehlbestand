using UnityEngine;
using UnityEditor;
using System.Linq;

public static partial class Production19 {
    static void Drawing24(){
        var paper=Asset<Texture2D>(art+"Plan24.png");
        var old=Asset<Material>("Assets/MountedPlan.mat");
        var path=art+"Materials/Plan24.mat";
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){
            m=new Material(old){name="Planfassung C"};
            AssetDatabase.CreateAsset(m,path);
        }
        m.mainTexture=paper;EditorUtility.SetDirty(m);
        var board=inherited.Single(r=>r&&r.enabled&&r.name=="MountedPlan");
        board.sharedMaterial=m;
        game.revision=paper;
    }
}
