using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static partial class Production19 {
    static Material Lack30(string name,int form,Color32 paint){
        string path=art+"Materials/"+name+".mat";
        if(AssetDatabase.LoadAssetAtPath<Material>(path))throw new InvalidOperationException("Existing "+path);
        var shader=Asset<Shader>(art+"Schutzlack30.shader");
        if(ShaderUtil.ShaderHasError(shader))throw new InvalidOperationException("Schutzlack30");
        var mat=new Material(shader){name=name};
        mat.SetFloat("_Form30",form);mat.SetColor("_Paint30",paint);
        AssetDatabase.CreateAsset(mat,path);stock.Add(name,mat);
        return mat;
    }
    public static void Kessel30()=>Pass29(()=>{
        var tanks=inherited.Where(r=>r.name=="Kessel"&&r.enabled&&r.gameObject.activeInHierarchy&&r.transform.position.y<0).ToArray();
        if(tanks.Length!=3||tanks.Any(r=>r.transform.position.x<17||r.transform.position.z<21))
            throw new InvalidOperationException("Luftwache");
        var coat=Lack30("Kessellack30",0,new Color32(65,92,89,255));
        var basecoat=Lack30("Sockel30",1,new Color32(57,64,62,255));
        var pipe=Lack30("Rohrlack30",2,new Color32(86,94,89,255));
        foreach(var r in tanks)r.sharedMaterial=coat;
        int iron=0,walls=0;
        foreach(var r in inherited){
            if(!r.enabled||!r.gameObject.activeInHierarchy)continue;
            string root=r.transform.root.name;
            var p=r.bounds.center;
            if(root=="Air exchange"&&r.name=="Iron"&&p.x>17&&p.z>21){
                r.sharedMaterial=p.y< -2?basecoat:pipe;
                iron++;
            }else if(root=="Registratur / 1944"&&(r.name=="Slag"||r.name=="Plank"||r.name=="Floor")||
                     root=="U1 / register"&&r.name=="Slag"&&p.z>20.8f||
                     root=="Lift commissioning"&&r.name=="Plank"&&Mathf.Abs(p.z-26.35f)<.1f&&p.y<0){
                r.sharedMaterial=stock[r.name=="Floor"?"Estrich":p.y>0?"Decke":p.x>17.1f?"Grau":"Kalk"];
                walls++;
            }
        }
        if(iron!=9||walls!=15)throw new InvalidOperationException("Ducts "+iron+" walls "+walls);
        Debug.Log("FB30 Luftwache: "+tanks.Length+" tanks, "+iron+" foundations and ducts, "+walls+" room surfaces");
    });
}
