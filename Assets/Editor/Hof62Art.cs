using System;
using System.Linq;
using System.IO;
using UnityEditor;
using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class Production19 {
    static Material Oberflaeche62(string suffix,int slot) {
        var shader=Asset<Shader>(art61+"Hof62.shader");
        if(ShaderUtil.ShaderHasError(shader))throw new InvalidOperationException("Hof62");
        string path=art61+"Hof62-"+suffix+".mat";
        var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!mat){
            mat=new Material(stock[slot==1?"Kalk":"Werk"]){shader=shader,name="Hof62-"+suffix};
            AssetDatabase.CreateAsset(mat,path);
        }
        mat.SetTexture("_Zeichen",Asset<Texture2D>(art61+"Hofstiege62.png"));
        mat.SetFloat("_Slot",slot);
        EditorUtility.SetDirty(mat);
        return mat;
    }
    static void Hof62(){
        var m=Import56("Hof62");
        var leaf=game.exit22;
        var shell=leaf.parent;
        var moving=Child61(leaf,"Notausgang - gekantetes Stahlblatt");
        var frame=Child61(shell,"Notausgang - Stahlzarge");
        var sign=Child61(shell,"Emailschild Notausgang");
        var plate=Child61(sign,"Eisen").GetComponent<Renderer>();
        if(Mathf.Abs(leaf.localScale.x-.971f)>.001f||
            V.Distance(frame.position,P(21.558f,6.143f,40.761f))>.01f||
            V.Distance(game.exitHandle24.localPosition,P(.028f,1.10f,-.192f))>.001f)
            throw new InvalidOperationException("Hofstiege pivot differs from Modelle60");
        if(shell.GetComponentsInChildren<TextMesh>().Count(t=>t.text=="Notausgang")!=1)
            throw new InvalidDataException("Notausgang sign count");
        void Retire(Renderer r){
            if(!r||!r.enabled)return;
            r.enabled=false;
            if(PrefabUtility.IsPartOfPrefabInstance(r))PrefabUtility.RecordPrefabInstancePropertyModifications(r);
        }
        foreach(var t in new[]{frame,moving,game.exitHandle24})
            foreach(var old in t.GetComponentsInChildren<Renderer>(true))
                if(!old.name.StartsWith("Hof62-",StringComparison.Ordinal))Retire(old);
        foreach(Transform child in shell){
            if(child.name=="Schwarz"||child.name=="Stillgelegter Einlass"||child.name=="Sturz Notausgang")
                Retire(child.GetComponent<Renderer>());
        }
        Retire(inherited.Single(r=>r.name=="Mauer22"&&V.Distance(r.bounds.center,P(20.85f,7.6f,40.8f))<.01f));
        var iron=Oberflaeche62("Stahl",0);
        Transform Bind(Transform t,string key,Material mat){
            var mesh=m[key];
            var a=t.Find(mesh.name);
            if(!a)a=Part56(t,mesh);
            Replace61(a,mesh,mat);
            return a;
        }
        Bind(frame,"Wand",Oberflaeche62("Beton",1));
        Bind(frame,"Zarge",iron);
        Bind(frame,"Einbau",iron);
        var blade=Bind(moving,"Blatt",Oberflaeche62("Fluegel",2));
        var wheel=Bind(game.exitHandle24,"Handrad",iron);
        blade.localScale=wheel.localScale=P(1f/leaf.localScale.x,1,1);
        sign.position+=frame.TransformPoint(P(-.014f,1.271f,-.605f))-plate.bounds.center;
        if(PrefabUtility.IsPartOfPrefabInstance(sign))PrefabUtility.RecordPrefabInstancePropertyModifications(sign);
        Debug.Log("ART62 Hofstiege, single frame, existing pivots. Sign "+plate.bounds.center);
    }

    public static void ProbeHof62()=>Pass29(()=>{Nische61();Hof62();});
}
