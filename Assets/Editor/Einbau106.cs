using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public static partial class Production19 {
    public static void Gurt106()=>Pass29(()=>{
        if(game.gurt106!=null&&game.gurt106.Length>0)throw new InvalidOperationException("r18 already bound");
        string[] names={"Bohle","Schlaufen"};
        game.gurt106=new Mesh[names.Length];
        foreach(var line in File.ReadLines("Staging~/Checkpoints/VorGurt106/Gurt78-Bindung.tsv")){
            if(!line.StartsWith("Assets/R19/Mesh/Gurt78-"))continue;
            var row=line.Split('\t');
            if(AssetDatabase.AssetPathToGUID(row[0])!=row[1]||AssetDatabase.LoadAssetAtPath<Material>(row[3])!=game.werk80)
                throw new InvalidDataException(row[0]);
            int n=Array.IndexOf(names,Path.GetFileNameWithoutExtension(row[0]).Substring(7));
            game.gurt106[n]=AssetDatabase.LoadAssetAtPath<Mesh>(row[0]);
        }
        if(Array.Exists(game.gurt106,m=>!m))throw new InvalidDataException("missing r18 geometry");
        Debug.Log("r18 Gurt78 2 mesh references on original Werk.mat");
    });
}
