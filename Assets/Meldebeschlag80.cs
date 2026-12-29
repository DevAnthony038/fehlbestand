using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;

static partial class Werk61 {
    public static Transform NightBoard97(Transform[] keys,Mesh[] parts,Material material){
        var wall=Cast(null,"Schlüsselbrett U 1",new V(13.305f,-1.46f,11.3785f),parts[0],material);
        wall.rotation=Q.Euler(0,180,0);
        for(int i=0;i<3;i++)keys[i]=Cast(wall,parts[i+1].name,new V((i-1)*.118f,-.029f,-.072f),parts[i+1],material);
        return wall;
    }
    public static Transform NightDesk97(Transform original,Mesh[] parts,Material material,out Transform drawer,out Transform lock97){
        // Separate just the joined centre face, knob and escutcheon of this desk instance.
        // Keep the original vertices, aged artwork, normals and fittings on the sliding drawer.
        var filter=original.GetComponent<MeshFilter>();
        var source=filter.sharedMesh;
        var v=source.vertices;var indices=source.triangles;
        var top=new System.Collections.Generic.List<int>();var front=new System.Collections.Generic.List<int>();
        bool Middle(int n)=>Mathf.Abs(v[n].x)<.326f&&v[n].y>.707f&&v[n].y<.877f&&v[n].z>.495f;
        // Retire only the embedded cap and plug from this instance of the original furniture.
        bool Cap(int n){
            var p=original.TransformPoint(v[n]);
            return Mathf.Abs(p.x-14.77f)<.0161f&&Mathf.Abs(p.y+2.167f)<.0161f&&p.z>12.60308f;
        }
        int retired=0;
        for(int i=0;i<indices.Length;i+=3){
            if(Cap(indices[i])&&Cap(indices[i+1])&&Cap(indices[i+2])){retired++;continue;}
            var dst=Middle(indices[i])&&Middle(indices[i+1])&&Middle(indices[i+2])?front:top;
            dst.Add(indices[i]);dst.Add(indices[i+1]);dst.Add(indices[i+2]);
        }
        if(retired!=216||front.Count!=916*3)Debug.LogError($"r16 unexpected cap {retired} front {front.Count/3}");
        Mesh Cut(System.Collections.Generic.List<int> list){
            var m=Object.Instantiate(source);m.SetTriangles(list,0);m.RecalculateBounds();return m;
        }
        filter.sharedMesh=Cut(top);
        var desk=Part(null,"Meldeschreibtisch",original.TransformPoint(0,.792f,.540f),Q.Euler(0,180,0));
        drawer=Part(desk,"Schreibschublade");
        var panel=Cast(drawer,"Front",V.zero,Cut(front),original.GetComponent<MeshRenderer>().sharedMaterial);
        panel.SetPositionAndRotation(original.position,original.rotation);
        panel.localScale=original.lossyScale;
        Plate(drawer,"Boden",new V(0,-.07f,.204f),new V(.61f,.015f,.332f),Oak,.002f);
        Plate(drawer,"Rückwand",new V(0,-.01f,.362f),new V(.61f,.112f,.015f),Oak,.002f);
        foreach(int i in new[]{-1,1})
            Plate(drawer,"Läufer",new V(.297f*i,-.014f,.199f),new V(.015f,.118f,.318f),Oak,.003f);
        var surround=Cast(drawer,"Rosette",new V(0,.041f,0),parts[4],material);
        lock97=Cast(surround,"Kern",V.zero,parts[5],material);
        return desk;
    }
    public static Transform Slot97(Transform parent,Mesh[] parts,Material material,out Transform spring,out Transform book){
        var slot=Cast(parent,"Rückenführung",V.zero,parts[0],material);
        slot.SetPositionAndRotation(new V(16.29f,-1.58f,14.666f),Q.Euler(0,90,0));
        spring=Cast(slot,"Schieber",V.forward*.1915f,parts[1],material);
        book=Cast(null,"Fundsachen III",V.zero,parts[2],material);
        return slot;
    }
    public static Transform Slip80(){
        var slip=Part(null,"Verladeschein");
        Plate(slip,"Durchschrift",V.zero,new V(.174f,.131f,.001f),Ink,.001f);
        Plate(slip,"Rand",new V(-.068f,0,-.00058f),new V(.0008f,.119f,.0001f),Red,.0001f);
        return slip;
    }
}