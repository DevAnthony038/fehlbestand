using System;
using System.Linq;
using System.IO;
using UnityEditor;
using UnityEngine;
using U=UnityEngine.Object;
using V=UnityEngine.Vector3;

public static partial class Production19 {
    const string art61="Assets/Art61/";
    static Material Putz61(){
        var shader=Asset<Shader>(art61+"Kalkputz61.shader");
        if(ShaderUtil.ShaderHasError(shader))throw new InvalidOperationException("Kalkputz61");
        string path=art61+"Kalkputz61.mat";
        var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!mat){
            mat=new Material(stock["Kalk"]){shader=shader,name="Kalkputz61"};
            AssetDatabase.CreateAsset(mat,path);
        }
        return mat;
    }
    static Transform Child61(Transform t,string name){
        var x=t.Find(name);
        if(!x)throw new InvalidOperationException(t.name+" / "+name);
        return x;
    }
    static void Replace61(Transform t,Mesh mesh,Material material){
        t.GetComponent<MeshFilter>().sharedMesh=mesh;
        var r=t.GetComponent<MeshRenderer>();
        r.sharedMaterial=material;r.enabled=true;
    }
    static void Nische61(){
        var m=Import56("Nische61");
        var root=Root("Bau17 Hauptzugang");
        foreach(string key in new[]{"Nische","Boden","Kopf","Leiter","Luke"}){
            var t=Child61(root,"Hauptschacht56-"+key);
            var material=key=="Nische"?Putz61():t.GetComponent<Renderer>().sharedMaterial;
            Replace61(t,m[key=="Nische"?"Putz":key],material);
        }
        if(root.GetComponentsInChildren<Collider>().Length!=4)throw new InvalidOperationException("Shaft collision");
        Debug.Log("ART61 curved wall, ladder, cover. All original colliders retained.");
    }
    public static void ProbeNische61()=>Pass29(Nische61);
    static void Hof61(){
        var m=Import56("Hof61");
        var leaf=game.exit22;
        var shell=leaf.parent;
        var moving=Child61(leaf,"Notausgang - gekantetes Stahlblatt");
        var frame=Child61(shell,"Notausgang - Stahlzarge");
        if(Mathf.Abs(leaf.localScale.x-.971f)>.001f||
           V.Distance(game.exitHandle24.localPosition,P(.028f,1.10f,-.192f))>.001f)
            throw new InvalidOperationException("Hofstiege pivot differs from Modell 60");
        foreach(var t in new[]{frame,moving,game.exitHandle24})
            foreach(var old in t.GetComponentsInChildren<Renderer>(true))old.enabled=false;
        foreach(Transform child in shell){
            if(child.name=="Schwarz"||child.name=="Stillgelegter Einlass"||child.name=="Sturz Notausgang")
                child.GetComponent<Renderer>().enabled=false;
        }
        var head=inherited.Single(r=>r.name=="Mauer22"&&V.Distance(r.bounds.center,P(20.85f,7.6f,40.8f))<.01f);
        head.enabled=false;
        // Fit only the replacement art to the old hinge; motion, triggers and frame colliders stay unchanged.
        Transform Add(Transform t,string key,Material mat){
            var mesh=m[key];
            var a=t.Find(mesh.name);
            if(!a)a=Part56(t,mesh);
            Replace61(a,mesh,mat);
            return a;
        }
        Add(frame,"Wand",Putz61());
        Add(frame,"Zarge",stock["Werk"]);
        var blade=Add(moving,"Blatt",stock["Werk"]);
        var wheel=Add(game.exitHandle24,"Handrad",stock["Werk"]);
        blade.localScale=wheel.localScale=P(1f/leaf.localScale.x,1,1);
        if(shell.GetComponentsInChildren<TextMesh>().Count(t=>t.text=="Notausgang")!=1)
            throw new InvalidDataException("Notausgang sign count");
        Debug.Log("ART61 one leaf, fitted fixed knuckles and independent wheel");
    }
    public static void ProbeHof61()=>Pass29(()=>{Nische61();Hof61();});
}
