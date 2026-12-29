using System;
using System.IO;
using System.Globalization;
using UnityEditor;
using UnityEngine;

public static partial class Production19 {
    public static void Koffer80()=>Pass29(()=>{
        if(game.koffer80!=null&&game.koffer80.Length>0)throw new InvalidOperationException("r07 already bound");
        game.koffer80=new Mesh[6];
        string[] names={"Korpus","Deckel","Buegel","RiegelL","RiegelR","Sperrstift"};
        foreach(var row in File.ReadLines("Staging~/Checkpoints/Melde80/koffer.tsv")){
            if(row.StartsWith("Mesh\t"))continue;
            var c=row.Split('\t');
            int i=Array.IndexOf(names,Path.GetFileNameWithoutExtension(c[0]).Substring("Koffer67-".Length));
            if(i<0||AssetDatabase.AssetPathToGUID(c[0])!=c[1]||AssetDatabase.AssetPathToGUID(c[3])!=c[4])throw new InvalidDataException(c[0]);
            game.koffer80[i]=AssetDatabase.LoadAssetAtPath<Mesh>(c[0]);
            game.werk80=AssetDatabase.LoadAssetAtPath<Material>(c[3]);
        }
        if(!game.werk80||Array.Exists(game.koffer80,mesh=>!mesh))throw new InvalidDataException("Koffer67 incomplete");
        // Neutral axes and individual meshes for the independent art fit check. Coordinates are Unity local metres.
        var folder=Path.GetFullPath("../FEHLBESTAND-INTEGRATION/Passung80");
        Directory.CreateDirectory(folder);
        void Export(Transform t){
            var mesh=t.GetComponent<MeshFilter>().sharedMesh;
            var path=Path.Combine(folder,t.name+".obj");
            if(!File.Exists(path)){
                using var w=new StreamWriter(path);
                w.WriteLine("# Unity local XYZ. Metres. No axis conversion.");
                foreach(var p in mesh.vertices)w.WriteLine(string.Format(CultureInfo.InvariantCulture,"v {0:R} {1:R} {2:R}",p.x,p.y,p.z));
                var f=mesh.triangles;
                for(int k=0;k<f.Length;k+=3)w.WriteLine($"f {1+f[k]} {1+f[k+1]} {1+f[k+2]}");
            }
            UnityEngine.Object.DestroyImmediate(t.gameObject);
        }
        Export(Watch61.Gear(null));Export(Watch61.Axle(null));Export(Watch61.Countershaft77(null));
        Debug.Log("r07 six references, three fitting meshes");
    });
}