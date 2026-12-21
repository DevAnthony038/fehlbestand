using System;
using System.Linq;
using UnityEngine;
using UnityEditor;
using U=UnityEngine.Object;

public static partial class Production19 {
    public static void Bindings29()=>Pass29(()=>{
        int count=0,lower=0;
        foreach(var name in new[]{"Buch_green","Buch_navy"}){
            var source=Asset<Mesh>("Assets/G/"+name+".asset");
            var live=inherited.Where(r=>r.enabled&&r.gameObject.activeInHierarchy&&
                r.TryGetComponent<MeshFilter>(out var mf)&&mf.sharedMesh==source).ToArray();
            if(live.Length!=6)throw new InvalidOperationException("Unexpected stack "+name+" "+live.Length);
            // Keep every vertex, ribbon, UV and original trim. Werk reads its surface type from alpha.
            var binding=U.Instantiate(source);
            binding.name=name=="Buch_green"?"Regalband29":"RegalbandDunkel29";
            var colors=binding.colors32;
            var relief=new Vector2[colors.Length];
            for(int i=0;i<colors.Length;i++){
                var c=colors[i];
                switch(c.r){
                    case 52:colors[i]=new Color32(83,39,30,9);break;
                    case 56:colors[i]=new Color32(65,42,32,9);break;
                    case 187:colors[i]=new Color32(179,138,74,4);break;
                    case 217:colors[i]=new Color32(233,216,174,5);break;
                    case 178:colors[i]=new Color32(217,201,157,5);break;
                    case 152:colors[i]=new Color32(69,93,104,6);break;
                    default:throw new InvalidOperationException("Unexpected binding "+c);
                }
                relief[i]=new Vector2(c.r==187?.19f:.064f,c.a==2?.91f:.98f);
            }
            binding.colors32=colors;binding.uv2=relief;
            AssetDatabase.CreateAsset(binding,art+"Mesh/"+binding.name+".asset");
            foreach(var r in live){
                r.GetComponent<MeshFilter>().sharedMesh=binding;
                r.sharedMaterial=stock["Werk"];
                if(r.transform.position.y<0)lower++;
                count++;
            }
        }
        if(lower!=8)throw new InvalidOperationException("Lower archive "+lower);
        Debug.Log("FB29 bindings "+count+" including "+lower+" below");
    });
}
