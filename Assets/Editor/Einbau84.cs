using System;
using System.IO;
using System.Globalization;
using UnityEditor;
using UnityEngine;

public static partial class Production19 {
    public static void Antrieb84()=>Pass29(()=>{
        if(game.antrieb84!=null&&game.antrieb84.Length>0)throw new InvalidOperationException("r08 already bound");
        game.antrieb84=new Mesh[6];
        string[] names={"Sitz","Bruecke","Mitnehmer","Klinke","Vorgelege","Druckstueck"};
        foreach(var row in File.ReadLines("Staging~/Checkpoints/Fach83c/antrieb.tsv")){
            if(row.StartsWith("Mesh\t"))continue;
            var c=row.Split('\t');
            int i=Array.IndexOf(names,Path.GetFileNameWithoutExtension(c[0]).Substring("Antrieb68-".Length));
            if(i<0||AssetDatabase.AssetPathToGUID(c[0])!=c[1]||AssetDatabase.AssetPathToGUID(c[3])!=c[4])throw new InvalidDataException(c[0]);
            game.antrieb84[i]=AssetDatabase.LoadAssetAtPath<Mesh>(c[0]);
            game.werk80=AssetDatabase.LoadAssetAtPath<Material>(c[3]);
        }
        if(!game.werk80||Array.Exists(game.antrieb84,mesh=>!mesh))throw new InvalidDataException("Antrieb68 incomplete");
        Debug.Log("r08 six references");
    });
}
