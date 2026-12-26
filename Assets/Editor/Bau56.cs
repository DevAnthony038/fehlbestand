using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using U=UnityEngine.Object;
using V=UnityEngine.Vector3;

public static partial class Production19 {
    // Blender positions are metres. Keep the imported pigment and Werkstoff surface class per vertex.
    static Dictionary<string,Mesh> Import56(string file){
        var source=JsonUtility.FromJson<MeshData34>(File.ReadAllText("ArtSource~/"+file+"-mesh.json"));
        var result=new Dictionary<string,Mesh>();
        foreach(var p in source.parts){
            string name=file+"-"+p.key;
            var mesh=Decode34(p,file,name);
            if(p.c.Length!=mesh.vertexCount||p.edge.Length!=p.c.Length)throw new InvalidDataException(name);
            var colors=new Color32[p.c.Length];
            var relief=new Vector2[p.c.Length];
            for(int i=0;i<p.c.Length;i++){
                int c=p.c[i];
                colors[i]=new Color32((byte)(c>>24),(byte)(c>>16),(byte)(c>>8),(byte)c);
                relief[i]=new Vector2(p.edge[i],1);
            }
            mesh.colors32=colors;mesh.uv2=relief;
            string path=art+"Mesh/"+name+".asset";
            var old=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if(old){
                if(old.name!=name)throw new IOException(path);
                EditorUtility.CopySerialized(mesh,old);EditorUtility.SetDirty(old);U.DestroyImmediate(mesh);mesh=old;
            }else AssetDatabase.CreateAsset(mesh,path);
            result.Add(p.key,mesh);
        }
        return result;
    }
    static Transform Part56(Transform parent,Mesh mesh,string material="Werk",bool solid=false){
        var child=Node(mesh.name,parent,V.zero);
        child.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        child.gameObject.AddComponent<MeshRenderer>().sharedMaterial=stock[material];
        if(solid)child.gameObject.AddComponent<MeshCollider>().sharedMesh=mesh;
        return child;
    }
    public static void Hauptschacht56()=>Pass29(()=>{
        var parts=Import56("Hauptschacht56");
        U.DestroyImmediate(Root("Bau17 Hauptzugang").gameObject);
        var entry=Node("Bau17 Hauptzugang",null,V.zero);
        var inner=Part56(entry,parts["Nische"],"Kalk",true);
        Part56(entry,parts["Boden"],"Estrich",true);
        Part56(entry,parts["Kopf"],"Decke",true);
        Part56(entry,parts["Leiter"]);Part56(entry,parts["Luke"]);
        Hit(entry,"Eingangsleiter38",P(0,1.462f,-.673f),P(.634f,2.79f,.116f));
        Sign(entry,"Haupteingang",P(-1.462f,1.883f,.003f),180,.081f,.793f);
        Physics.SyncTransforms();
        foreach(float x in new[]{-.78f,-.47f,0,.47f,.78f}){
            if(!inner.GetComponent<MeshCollider>().Raycast(new Ray(P(x,1.71f,.18f),V.back),out var hit,1.19f)||
               Mathf.Abs(hit.point.z+Mathf.Sqrt(.96f*.96f-x*x))>.003f)throw new InvalidDataException("Shaft radius "+x);
        }
        Debug.Log("FB56 shaft 5 plan sections r=0.96, 17 rungs, welded cover");
    });
}
