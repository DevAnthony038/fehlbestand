using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public static partial class Production19 {
    public static void Wache103()=>Pass29(()=>{
        if(game.wache103!=null&&game.wache103.Length>0)throw new InvalidOperationException("r16 already bound");
        string[] names={"Brett","Dietz","Roth","Rehm","Rosette","Kern"};
        game.wache103=new Mesh[names.Length];
        foreach(var line in File.ReadLines("Staging~/Checkpoints/VorWache103/Wache76-Bindung.tsv")){
            if(!line.StartsWith("Assets/R19/Mesh/Wache76-"))continue;
            var row=line.Split('\t');
            if(AssetDatabase.AssetPathToGUID(row[0])!=row[1]||AssetDatabase.LoadAssetAtPath<Material>(row[3])!=game.werk80)
                throw new InvalidDataException(row[0]);
            int n=Array.IndexOf(names,Path.GetFileNameWithoutExtension(row[0]).Substring(8));
            game.wache103[n]=AssetDatabase.LoadAssetAtPath<Mesh>(row[0]);
        }
        if(Array.Exists(game.wache103,m=>!m))throw new InvalidDataException("missing r16 geometry");
        Debug.Log("r16 Wache76 6 mesh references on original Werk.mat");
    });
}
