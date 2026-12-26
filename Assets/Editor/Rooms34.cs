using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class Production19 {
    [Serializable] sealed class MeshPart34 { public float[] v,n,uv; public int[] t; public string key; public int[] c; public float[] edge; }
    [Serializable] sealed class MeshData34 { public MeshPart34[] parts; }
    static Mesh Decode34(MeshPart34 p,string file,string label){
        int count=p.v.Length/3;
        if(count==0||p.n.Length!=p.v.Length||p.uv.Length!=2*count)throw new InvalidOperationException(file+" attributes");
        var v=new V[count];var n=new V[count];var uv=new Vector2[count];
        for(int j=0;j<count;j++){
            v[j]=P(p.v[3*j],p.v[3*j+1],p.v[3*j+2]);
            n[j]=P(p.n[3*j],p.n[3*j+1],p.n[3*j+2]);
            uv[j]=new Vector2(p.uv[2*j],p.uv[2*j+1]);
        }
        for(int j=0;j<p.t.Length;j+=3)(p.t[j+1],p.t[j+2])=(p.t[j+2],p.t[j+1]);
        var mesh=new Mesh{name=label,indexFormat=UnityEngine.Rendering.IndexFormat.UInt32,
            vertices=v,normals=n,uv=uv,triangles=p.t};
        mesh.RecalculateBounds();
        return mesh;
    }
    static void Blender34(Transform anchor,string file,string label,Material coat){
        var source=JsonUtility.FromJson<MeshData34>(File.ReadAllText("ArtSource~/"+file+"-mesh.json"));
        var materials=new[]{coat,stock["Eisen"],stock["Messing"],stock["Schwarz"]};
        if(source.parts.Length!=materials.Length)throw new InvalidOperationException(file);
        for(int i=0;i<source.parts.Length;i++){
            var mesh=Decode34(source.parts[i],file,label+" "+i);
            AssetDatabase.CreateAsset(mesh,art+"Mesh/"+file+"34-"+i+".asset");
            var t=Node(label+" – "+i,anchor,V.zero);
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=materials[i];
        }
    }
    static void Shelf34(Transform parent,string title,string model,float x,float y,float z,float yaw){
        var shelf=Node(title,parent,P(x,y,z),yaw);
        Box(shelf,"Hartholz",P(0,-.032f,0),P(1.055f,.063f,.264f));
        Box(shelf,"Kasten",P(0,.134f,-.132f),P(1.055f,.32f,.039f));
        foreach(float side in new[]{-.463f,.463f}){
            Box(shelf,"Eisen",P(side,-.127f,-.061f),P(.034f,.23f,.13f),null,0);
            Box(shelf,"Hartholz",P(side,.093f,0),P(.042f,.19f,.266f));
        }
        for(int j=0;j<3;j++){
            var t=Model(shelf,model,P((j-1)*.273f,0,-.012f),j==1?-7:4);
            var mesh=t.GetComponent<MeshFilter>().sharedMesh;
            float size=.195f/Mathf.Max(mesh.bounds.size.x,mesh.bounds.size.z);
            t.localScale=V.one*size;
            var at=t.localPosition;at.y=.006f-mesh.bounds.min.y*size;t.localPosition=at;
        }
        Sign(shelf,title,P(0,.245f,-.108f),180,.034f,.773f,"DFCA9E");
    }
    public static void Rooms34()=>Pass29(()=>{
        var door=game.shutter;
        var oldDoor=door.GetComponentsInChildren<Renderer>(true).Where(r=>r.enabled).ToArray();
        if(oldDoor.Length<6)throw new InvalidOperationException("Existing Room 13 door");
        foreach(var r in oldDoor)r.enabled=false;
        var slider=Node("Schiebetür 13 – Blender",door,P(16.72f,-1.89f,23.75f));
        Blender34(slider,"Raum13","Schiebetür 13",Lack30("Tuerlack34",0,new Color32(64,78,73,255)));
        Sign(slider,"13",P(-.073f,.52f,0),90,.105f,.262f,"E8DABB");
        Sign(slider,"13",P(.073f,.52f,0),-90,.105f,.262f,"E8DABB");

        var rig=Root("R17 assembly");
        var housing=rig.Find("Vent").GetComponent<Renderer>();
        var column=inherited.Single(r=>r.transform.parent==rig&&r.name=="Graphite"&&
            Mathf.Abs(r.bounds.center.x-18.02f)<.015f&&Mathf.Abs(r.bounds.center.z-26.14f)<.015f);
        housing.enabled=false;column.enabled=false; // Existing interaction and support collision stay.
        var support=Node("Luftwache – Regler und Stütze – Blender",rig,P(19.13f,-3,25.55f));
        Blender34(support,"Luftwache","Luftwache-Tragwerk",Lack30("Reglerlack34",0,new Color32(58,74,68,255)));

        Shelf34(Root("Meldestelle"),"DIENSTMAPPEN","Mappe0",12.744f,-1.695f,15.48f,90);
        Shelf34(Root("Fernsprechstelle"),"AUSGABEVORRAT","Leinenpaket24",21.752f,-1.793f,12.99f,-90);
        // Paper labels and canvas pads are separate from the usable transport marks.
        var transport=Node("Tragriemen – Rückgabe",null,P(17.31f,-1.535f,7.595f),90);
        Box(transport,"Hartholz",V.zero,P(.994f,.28f,.049f));
        Sign(transport,"TRAGRIEMEN / RÜCKGABE",P(0,.069f,.028f),180,.04f,.82f,"DBC8A3");
        for(int j=0;j<3;j++){
            float x=(j-1)*.291f;
            Box(transport,"Eisen",P(x,-.067f,.058f),P(.035f,.055f,.096f));
            var roll=Model(transport,"Deckenrolle26",P(x,-.197f,.11f),-6+j*4);
            roll.localScale=P(.47f,.44f,.42f);
        }
        Debug.Log("FB34 Blender door, regulator stand and column; three noninteractive room fixtures");
    });
}
