using System;
using System.IO;
using System.Globalization;
using UnityEditor;
using UnityEngine;

public static partial class Production19 {
    public static void Lampe87()=>Pass29(()=>{
        if(game.lampe87!=null&&game.lampe87.Length>0)throw new InvalidOperationException("r09 already bound");
        game.lampe87=new Mesh[7];
        string[] names={"Gestell","Schirm","Schalter","Klappe","Huelse","Birne","BirneAn"};
        foreach(var row in File.ReadLines("Staging~/Checkpoints/VorLampe87/lampe.tsv")){
            if(row.StartsWith("Mesh\t"))continue;
            var c=row.Split('\t');
            int i=Array.IndexOf(names,Path.GetFileNameWithoutExtension(c[0]).Substring("Lampe69-".Length));
            if(i<0||AssetDatabase.AssetPathToGUID(c[0])!=c[1]||AssetDatabase.AssetPathToGUID(c[3])!=c[4])throw new InvalidDataException(c[0]);
            game.lampe87[i]=AssetDatabase.LoadAssetAtPath<Mesh>(c[0]);
            game.werk80=AssetDatabase.LoadAssetAtPath<Material>(c[3]);
        }
        if(!game.werk80||Array.Exists(game.lampe87,mesh=>!mesh))throw new InvalidDataException("Lampe69 incomplete");
        Debug.Log("r09 seven references");
    });
}
