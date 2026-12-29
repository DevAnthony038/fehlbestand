using System;
using System.IO;
using System.Globalization;
using UnityEditor;
using UnityEngine;

public static partial class Production19 {
    public static void Tuch91()=>Pass29(()=>{
        if(game.tuch91!=null&&game.tuch91.Length>0)throw new InvalidOperationException("r10 already bound");
        game.tuch91=new Mesh[3];
        string[] names={"Tuch","ArmL","ArmR"};
        foreach(var row in File.ReadLines("Staging~/Checkpoints/VorTuch91/tuch.tsv")){
            if(row.StartsWith("Mesh\t"))continue;
            var c=row.Split('\t');
            int i=Array.IndexOf(names,Path.GetFileNameWithoutExtension(c[0]).Substring("Tuch70-".Length));
            if(i<0||AssetDatabase.AssetPathToGUID(c[0])!=c[1]||AssetDatabase.AssetPathToGUID(c[3])!=c[4])throw new InvalidDataException(c[0]);
            game.tuch91[i]=AssetDatabase.LoadAssetAtPath<Mesh>(c[0]);
            game.hof91=AssetDatabase.LoadAssetAtPath<Material>(c[3]);
        }
        if(!game.hof91||Array.Exists(game.tuch91,mesh=>!mesh))throw new InvalidDataException("Tuch70 incomplete");
        var poses=File.ReadAllLines("Staging~/Checkpoints/VorTuch91/Posen70.tsv");
        if(poses.Length!=8)throw new InvalidDataException("Missing shot positions");
        game.pose91=new Vector4[7];
        for(int j=0;j<7;j++){
            var fields=poses[j+1].Split('\t');
            for(int k=0;k<4;k++)game.pose91[j][k]=float.Parse(fields[k+1],CultureInfo.InvariantCulture);
        }
        Debug.Log("r10 three references and seven poses");
    });
}
