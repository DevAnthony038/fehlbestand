using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public static partial class Production19 {
    public static void Band104()=>Pass29(()=>{
        if(game.band104!=null&&game.band104.Length>0)throw new InvalidOperationException("r17 already bound");
        string[] names={"Lager","Schieber","Band"};
        game.band104=new Mesh[names.Length];
        foreach(var line in File.ReadLines("Staging~/Checkpoints/VorBand104/Band77-Bindung.tsv")){
            if(!line.StartsWith("Assets/R19/Mesh/Band77-"))continue;
            var row=line.Split('\t');
            if(AssetDatabase.AssetPathToGUID(row[0])!=row[1]||AssetDatabase.LoadAssetAtPath<Material>(row[3])!=game.werk80)
                throw new InvalidDataException(row[0]);
            int n=Array.IndexOf(names,Path.GetFileNameWithoutExtension(row[0]).Substring(7));
            game.band104[n]=AssetDatabase.LoadAssetAtPath<Mesh>(row[0]);
        }
        if(Array.Exists(game.band104,m=>!m))throw new InvalidDataException("missing r17 geometry");
        Debug.Log("r17 Band77 3 mesh references on original Werk.mat");
    });
}
