using System;
using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class Production19 {
    public static void Berlin113()=>Pass29(()=>{
        var yard=game.yard79;
        var back=yard.Find("Anlauf65-Silhouette");
        if(yard.childCount!=10||back.childCount!=0||back.localPosition!=V.zero||back.localScale!=V.one||
           back.localRotation!=Quaternion.identity||back.gameObject.layer!=30)
            throw new InvalidOperationException("Unexpected yard layout");
        var paint=back.GetComponent<MeshRenderer>().sharedMaterial;
        foreach(var name in new[]{"Hinterhof","Silhouette","Rampe","Strasse","Ferne","Kalkwerk"}){
            var old=yard.Find("Anlauf65-"+name);
            var mesh=meshes["Berlin81-"+name];
            if(old){
                var mf=old.GetComponent<MeshFilter>();
                if(mf.sharedMesh.name!="Anlauf65-"+name)throw new InvalidOperationException("r21 already bound");
                mf.sharedMesh=mesh;
            }else{
                var piece=Node("Berlin81-"+name,back,V.zero);
                piece.gameObject.layer=30;
                piece.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
                piece.gameObject.AddComponent<MeshRenderer>().sharedMaterial=paint;
            }
        }
        var sky=yard.Find("Anlauf65-Abend");
        sky.localPosition=new V(5,0,8.525f);
        sky.localScale=V.one*2.45f;
    });
}
