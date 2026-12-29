using System;
using System.IO;
using System.Globalization;
using UnityEditor;
using UnityEngine;

public static partial class Production19 {
    public static void Riegel94()=>Pass29(()=>{
        var blade=game.exit22.Find("Notausgang - gekantetes Stahlblatt/Hof62-Blatt");
        var frame=game.exit22.parent.Find("Notausgang - Stahlzarge");
        if(!frame||!blade||blade.GetComponent<MeshFilter>().sharedMesh.name!="Hof62-Blatt")throw new InvalidDataException("r02 required");
        int count=0;
        foreach(var row in File.ReadLines("Staging~/Checkpoints/VorRiegel94/Riegel71-Bindung.tsv")){
            if(row.StartsWith("Mesh\t"))continue;
            var c=row.Split('\t');
            if(AssetDatabase.AssetPathToGUID(c[0])!=c[1]||AssetDatabase.AssetPathToGUID(c[3])!=c[4])throw new InvalidDataException(c[0]);
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(c[0]);
            var mat=AssetDatabase.LoadAssetAtPath<Material>(c[3]);
            if(mesh.name=="Riegel71-Blatt"){
                if(blade.GetComponent<MeshRenderer>().sharedMaterial!=mat)throw new InvalidDataException("Blatt material");
                blade.GetComponent<MeshFilter>().sharedMesh=mesh;
            }else{
                var parent=mesh.name=="Riegel71-Fang"?frame:blade;
                var t=new GameObject(mesh.name).transform;
                t.SetParent(parent,false);
                var v=Array.ConvertAll(c[5].Trim('[',']').Split(','),n=>float.Parse(n,CultureInfo.InvariantCulture));
                t.localPosition=new Vector3(v[0],v[1],v[2]);
                t.gameObject.layer=parent.gameObject.layer;
                t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
                t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=mat;
            }
            count++;
        }
        if(count!=6||blade.childCount!=4||!frame.Find("Riegel71-Fang"))throw new InvalidDataException("r11 binding");
        Debug.Log("r11 Blatt, 4 Riegel, 1 Fang");
    });
}
