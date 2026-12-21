using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class Production19 {
    public static void Eingang41()=>Pass29(Eingang41Assets);
    static void Eingang41Assets(){
        var wall=GameObject.Find("Intake / corridor").transform.Find("Stirnwand");
        var old=GameObject.Find("Bau17 Hauptzugang");
        if(old)UnityEngine.Object.DestroyImmediate(old);
        wall.gameObject.SetActive(false);

        const float radius=.73f, spring=1.79f, face=.09f, back=-.31f;
        var entry=Node("Bau17 Hauptzugang",null,V.zero);
        for(int s=-1;s<=1;s+=2)
            Box(entry,"Kalk",P(s*(2+radius)/2,1.5f,(face+back)/2),P(2-radius,3,face-back),"Stirnwand");

        // One continuous face and soffit cut into the wall; no arch pasted onto it.
        var verts=new List<V>(); var uv=new List<Vector2>(); var tris=new List<int>();
        void Quad(V a,V b,V c,V d,bool reveal=false){
            int n=verts.Count;
            foreach(var v in new[]{a,b,c,d}){
                verts.Add(v);
                uv.Add(reveal?new Vector2(v.x,v.z):new Vector2(v.x,v.y));
            }
            tris.AddRange(new[]{n,n+1,n+2,n,n+2,n+3});
        }
        for(int i=0;i<24;i++){
            float a=Mathf.PI*(24-i)/24f,b=Mathf.PI*(23-i)/24f;
            float x=radius*Mathf.Cos(a),u=radius*Mathf.Cos(b);
            float y=spring+radius*Mathf.Sin(a),v=spring+radius*Mathf.Sin(b);
            Quad(P(x,y,face),P(u,v,face),P(u,3,face),P(x,3,face));
            Quad(P(u,v,back),P(x,y,back),P(x,3,back),P(u,3,back));
            Quad(P(u,v,face),P(x,y,face),P(x,y,back),P(u,v,back),true);
        }
        const string path="Assets/R19/Mesh/Haupteingang41.asset";
        var arch=AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if(!arch){arch=new Mesh{name="Haupteingang41"};AssetDatabase.CreateAsset(arch,path);}
        arch.Clear();arch.SetVertices(verts);arch.SetUVs(0,uv);arch.SetTriangles(tris,0);
        arch.RecalculateNormals();arch.RecalculateBounds();EditorUtility.SetDirty(arch);
        var crown=Node("Halbrunder Wanddurchbruch",entry,V.zero).gameObject;
        crown.AddComponent<MeshFilter>().sharedMesh=arch;
        crown.AddComponent<MeshRenderer>().sharedMaterial=stock["Kalk"];
        crown.AddComponent<MeshCollider>().sharedMesh=arch;
        Sign(entry,"Haupteingang",P(0,2.77f,face+.012f),180,.065f,.75f);

        Box(entry,"Estrich",P(0,-.10f,-1.34f),P(1.46f,.20f,2.86f),"Schachtboden");
        foreach(float side in new[]{-1f,1f})
            Box(entry,"Grau",P(side*.83f,2.72f,-1.45f),P(.20f,5.44f,2.72f),"Schachtwand");
        Box(entry,"Grau",P(0,2.72f,-2.80f),P(1.66f,5.44f,.24f),"Schachtrückwand");
        Box(entry,"Grau",P(0,4.22f,-.41f),P(1.46f,2.44f,.20f),"Schachtwand oben");
        Box(entry,"Grau",P(0,3.0f,-.80f),P(1.46f,.20f,.75f),"Stollendecke");

        var ladder=Node("Steigleiter",entry,V.zero);
        foreach(float x in new[]{-.267f,.267f}){
            Box(ladder,"Stahl",P(x,2.66f,-2.43f),P(.048f,5.17f,.066f));
            foreach(float y in new[]{.30f,1.55f,2.8f,4.03f,5.12f})
                Box(ladder,"Stahl",P(x,y,-2.56f),P(.079f,.067f,.30f));
        }
        for(int i=0;i<18;i++)Box(ladder,"Altmetall26",P(0,.222f+i*.29f,-2.38f),P(.552f,.033f,.054f));
        Hit(ladder,"Eingangsleiter38",P(0,1.44f,-2.39f),P(.65f,2.68f,.18f));
        var hatch=Node("Verschweißte Außenluke",entry,V.zero);
        Box(hatch,"Stahl",P(0,5.41f,-1.94f),P(1.46f,.14f,1.53f),"Luke");
        Box(entry,"Grau",P(0,5.44f,-.814f),P(1.46f,.2f,.754f),"Schachtabschluss");
        Box(hatch,"Altmetall26",P(0,5.323f,-1.94f),P(1.08f,.055f,1.12f));
        foreach(float x in new[]{-.54f,.54f})Box(hatch,"Schwarz",P(x,5.29f,-1.94f),P(.026f,.031f,1.14f));
        foreach(float z in new[]{-2.51f,-1.37f})Box(hatch,"Schwarz",P(0,5.29f,z),P(1.08f,.031f,.026f));
        foreach(float x in new[]{-.088f,-.232f})Box(hatch,"Stahl",P(x,5.225f,-2.18f),P(.031f,.115f,.031f));
        Box(hatch,"Stahl",P(-.16f,5.168f,-2.18f),P(.171f,.035f,.034f));

        Physics.SyncTransforms();
        if(!Physics.Raycast(P(0,1.55f,1.17f),V.back,out var approach,6f)||approach.collider.name!="Eingangsleiter38"||approach.distance<3f)
            throw new System.InvalidOperationException("The entry wall has no clear opening through to the shaft");
        if(!Physics.Raycast(P(0,3.25f,-1.9f),V.up,out var cap,4f)||cap.collider.name!="Luke"||cap.distance<1.8f)
            throw new System.InvalidOperationException("Missing clearance to the welded hatch");
        Debug.Log($"FB41 actual wall opening {approach.distance:F2} m; open shaft to hatch {cap.distance:F2} m");
    }
}

