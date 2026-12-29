using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public static partial class Production19 {
    public static void Scout75()=>Pass29(()=>{
        int n=0;
        foreach(var row in File.ReadLines("Staging~/Checkpoints/PreScout75/bindings.tsv")){
            if(row.StartsWith("ExistingObject"))continue;
            var cols=row.Split('\t');
            var part=game.transform.Find(cols[0].Substring("Surveyor/".Length));
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(cols[1]);
            if(!part||!mesh||AssetDatabase.AssetPathToGUID(cols[1])!=cols[2]||
               AssetDatabase.GetAssetPath(part.GetComponent<MeshRenderer>().sharedMaterial)!=cols[3]||
               AssetDatabase.AssetPathToGUID(cols[3])!=cols[4]||cols[5]!="unchanged")
                throw new InvalidOperationException("Scout binding "+cols[0]);
            var filter=part.GetComponent<MeshFilter>();
            filter.sharedMesh=mesh;
            EditorUtility.SetDirty(filter);
            n++;
        }
        if(n!=23)throw new InvalidOperationException("Scout mesh count "+n);
        Debug.Log("SCOUT75 23 bindings, original material and pivots");
    });
}