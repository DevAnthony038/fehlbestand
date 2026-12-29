using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public static partial class Production19 {
    public static void Zeichen108()=>Pass29(()=>{
        if(game.zeichen108!=null&&game.zeichen108.Length>0)throw new InvalidOperationException("r19 already bound");
        string[] names={"Bett","Links","Rechts","Massstab"};
        game.zeichen108=new Mesh[names.Length];
        foreach(var line in File.ReadLines("Staging~/Checkpoints/VorZeichen108/Zeichen79-Bindung.tsv")){
            if(!line.StartsWith("Assets/R19/Mesh/Zeichen79-"))continue;
            var row=line.Split('\t');
            if(AssetDatabase.AssetPathToGUID(row[0])!=row[1]||AssetDatabase.LoadAssetAtPath<Material>(row[3])!=game.werk80)
                throw new InvalidDataException(row[0]);
            int n=Array.IndexOf(names,Path.GetFileNameWithoutExtension(row[0]).Substring(10));
            game.zeichen108[n]=AssetDatabase.LoadAssetAtPath<Mesh>(row[0]);
        }
        if(Array.Exists(game.zeichen108,m=>!m))throw new InvalidDataException("missing r19 geometry");
        Debug.Log("r19 Zeichen79 4 mesh references on original Werk.mat");
    });
}
