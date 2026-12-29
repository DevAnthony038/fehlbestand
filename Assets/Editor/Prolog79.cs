using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;

public static partial class Production19 {
    public static void Prolog79()=>Pass29(()=>{
        if(game.yard79||game.aged79)throw new InvalidOperationException("Anlauf / Nachhall already integrated");
        game.agedSurface79=new MeshRenderer[5];game.after79=new Material[5];
        int swapped=0;
        Transform Stage(string file,string label,Vector3 center,int count,int layer){
            var group=new GameObject(label);
            group.transform.position=center;
            group.SetActive(false);group.layer=layer;
            foreach(var line in File.ReadLines("Staging~/Checkpoints/PreAnlauf78/"+file).Skip(1)){
                var c=line.Split('\t');
                var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(c[0]);
                var mat=AssetDatabase.LoadAssetAtPath<Material>(c[3]);
                if(!mesh||!mat||AssetDatabase.AssetPathToGUID(c[0])!=c[1]||AssetDatabase.AssetPathToGUID(c[3])!=c[4])
                    throw new InvalidOperationException(c[0]);
                if(c[6]=="unchanged"){
                    if(!c[0].Contains("/Hof62-")||c[5]!="existing, swap material only")throw new InvalidDataException(c[0]);
                    var part=inherited.OfType<MeshRenderer>().Single(x=>x.TryGetComponent<MeshFilter>(out var m)&&m.sharedMesh==mesh);
                    game.agedSurface79[swapped]=part;game.after79[swapped++]=mat;
                    continue;
                }
                if(c[5]!="0,0,0"||c[6]!="identity,1")throw new InvalidDataException(c[0]);
                var go=new GameObject(Path.GetFileNameWithoutExtension(c[0]));
                go.transform.SetParent(group.transform,false);
                go.layer=layer;
                go.AddComponent<MeshFilter>().sharedMesh=mesh;
                go.AddComponent<MeshRenderer>().sharedMaterial=mat;
            }
            if(group.transform.childCount!=count)throw new InvalidDataException(label+" mesh count");
            return group.transform;
        }
        game.yard79=Stage("bindings.tsv","Anlauf65",new Vector3(0,5.48f,0),10,30);
        game.aged79=Stage("nachhall.tsv","Nachhall66",new Vector3(20.007f,5.028f,40.186f),5,0);
        if(swapped!=5)throw new InvalidOperationException("Hof62 targets "+swapped);
        Debug.Log("PROLOG79 r05 + r06 serialized inactive, five Hof62 materials referenced only");
    });
}