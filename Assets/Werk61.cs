using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;

// The desk and inspection view share the same moving parts and geometry.
static partial class Werk61 {
    static readonly Material[] paint=new Material[12];
    const int Enamel=0,Brass=1,Steel=2,Black=3,Gold=4,Bulb=5,Felt=6,Rag=7,Red=8,Green=9,Ink=10,Oak=11;
    static readonly Color32[] color={
        new(45,76,68,255),new(178,122,53,255),new(114,119,114,255),new(32,34,32,255),
        new(224,175,89,255),new(255,235,191,255),new(71,63,45,255),new(42,40,31,255),
        new(129,48,31,255),new(64,78,59,255),new(200,190,153,255),new(140,91,52,255)
    };
    public static Transform Part(Transform parent,string name,V p=default,Q r=default){
        var t=new GameObject(name).transform;
        t.SetParent(parent,false);
        t.SetLocalPositionAndRotation(p,r==default?Q.identity:r);
        return t;
    }
    static void Finish(Transform t,int surface,List<V> v,List<int> indices){
        var mesh=new Mesh{name=t.name};
        mesh.SetVertices(v);mesh.SetTriangles(indices,0);mesh.RecalculateNormals();
        t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        if(!paint[surface]){
            var m=new Material(Resources.Load<Shader>("Werk61")){name="Patina "+surface};
            m.SetColor("_Farbe",color[surface]);m.SetFloat("_Typ",surface==Oak?11:surface>7?0:surface);
            paint[surface]=m;
        }
        t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=paint[surface];
    }
    static List<int> Bands(int n,int layers,bool caps){
        var tri=new List<int>();
        for(int i=0;i<n;i++){
            int next=(i+1)%n;
            for(int j=0;j<layers-1;j++){
                int a=j*n+i,b=j*n+next;
                tri.Add(a);tri.Add(b);tri.Add(a+n);
                tri.Add(b);tri.Add(b+n);tri.Add(a+n);
            }
            if(caps&&i>0&&i<n-1){
                tri.Add(0);tri.Add(next);tri.Add(i);
                int k=n*(layers-1);tri.Add(k);tri.Add(k+i);tri.Add(k+next);
            }
        }
        return tri;
    }
    static Transform Plate(Transform parent,string id,V p,V size,int mat,float round=.012f,Q q=default){
        var t=Part(parent,id,p,q);
        var v=new List<V>();
        float x=size.x*.5f,y=size.y*.5f,z=size.z*.5f;
        float r=Mathf.Min(round,Mathf.Min(x,y)*.94f),e=Mathf.Min(r*.73f,z*.48f);
        const int steps=5;
        for(int layer=0;layer<4;layer++){
            float radius=layer==0||layer==3?r-e:r;
            float depth=layer==0?-z:layer==1?-z+e:layer==2?z-e:z;
            for(int c=0;c<4;c++){
                float ox=(x-r)*(c==0||c==3?1:-1),oy=(y-r)*(c<2?1:-1);
                for(int k=0;k<=steps;k++){
                    float a=(c+k/(float)steps)*Mathf.PI*.5f;
                    v.Add(new V(ox+radius*Mathf.Cos(a),oy+radius*Mathf.Sin(a),depth));
                }
            }
        }
        // Split front and rear cap vertices from the rounded edge.
        int n=(steps+1)*4;
        var tris=Bands(n,4,false);
        for(int side=0;side<2;side++){
            int b=v.Count;
            for(int k=0;k<n;k++)v.Add(v[side*3*n+k]);
            for(int k=1;k<n-1;k++){
                tris.Add(b);tris.Add(b+k+1-side);tris.Add(b+k+side);
            }
        }
        Finish(t,mat,v,tris);return t;
    }
    static Transform Turned(Transform parent,string id,V p,int mat,Q q,params (float r,float z)[] profile){
        var t=Part(parent,id,p,q);var v=new List<V>();
        int n=profile[0].r>.05f?64:32;
        foreach(var a in profile)for(int j=0;j<n;j++){
            float u=j*2*Mathf.PI/n;
            v.Add(new V(a.r*Mathf.Cos(u),a.r*Mathf.Sin(u),a.z));
        }
        Finish(t,mat,v,Bands(n,profile.Length,false));return t;
    }
    static Transform Disc(Transform t,string name,V p,float r,float d,int mat,Q q=default,float hole=.0001f){
        float h=d*.5f,e=Mathf.Min((r-hole)*.24f,h*.38f,.004f);
        return Turned(t,name,p,mat,q,(hole,-h),(r-e,-h),(r,-h+e),(r,h-e),(r-e,h),(hole,h),(hole,-h));
    }
    static Transform Rod(Transform p,string name,V a,V b,float radius,int mat){
        var dir=b-a;
        return Disc(p,name,(a+b)*.5f,radius,dir.magnitude,mat,Q.FromToRotation(V.forward,dir));
    }
    static void Screw(Transform p,float x,float y,float z,float r=.014f){
        var cap=Disc(p,"Senkkopf",new V(x,y,z),r,r*.48f,Steel);
        Plate(cap,"Kerbe",new V(0,0,-r*.25f),new V(r*1.72f,r*.18f,.001f),Black,.001f,Q.Euler(0,0,(x*1327+y*921)%180));
    }
    static void Score(Transform p,V at,float length,bool vertical=false){
        for(int k=0;k<4;k++){
            var q=Q.Euler(0,0,(vertical?90:0)+k*.86f-1);
            Plate(p,"Schleifspur",at+q*new V(.007f*k,k*.0031f,0),new V(length*(1-.139f*k),.0014f,.0009f),k%2==0?Steel:Brass,.0004f,q);
        }
    }
    public static BoxCollider Pick(Transform t,string label,V p,V size){
        var hit=Part(t,label,p).gameObject.AddComponent<BoxCollider>();hit.size=size;return hit;
    }
    static readonly Q Up=Q.Euler(-90,0,0);
    public static Transform Backdrop(){
        return Plate(null,"Leinen",new V(0,-80,1.9f),new V(12,9,.03f),Rag);
    }
    public static Transform Cast(Transform parent,string name,V offset,Mesh mesh,Material surface){
        var part=Part(parent,name,offset);
        part.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        part.gameObject.AddComponent<MeshRenderer>().sharedMaterial=surface;
        return part;
    }
    public static Transform Box(Mesh[] shapes,Material surface){
        var t=Part(null,"Feldkoffer · 02");
        Transform Piece(int index,Transform parent,string name,V offset)=>Cast(parent,name,offset,shapes[index],surface);
        Piece(0,t,"Korpus",V.zero);
        var lid=Piece(1,t,"Deckel",new V(0,.14f,.311f));
        Piece(2,lid,"Bügel",new V(0,.173f,-.36f));
        Piece(3,t,"Riegel links",new V(-.228f,-.005f,-.38f));
        Piece(4,t,"Riegel rechts",new V(.228f,-.005f,-.38f));
        Piece(5,t,"Sperrstift",new V(0,-.026f,-.392f));
        return t;
    }
    public static Transform Fastener(Transform p){
        var t=Part(p,"Sicherung");
        Disc(t,"Mutter",V.zero,.111f,.052f,Brass,Q.identity,.072f);
        for(int k=0;k<8;k++){
            var rot=Q.Euler(0,0,45*k);
            Plate(t,"Rändel",rot*new V(0,.109f,0),new V(.04f,.012f,.048f),k==0?Red:Steel,.004f,rot);
        }
        return t;
    }
    public static void Roman(Transform t,int n){
        for(int i=0;i<n;i++){
            float x=(i-(n-1)*.5f)*.029f;
            Plate(t,"Ziffer",new V(x,0,0),new V(.009f,.061f,.003f),Ink,.001f);
            foreach(int j in new[]{-1,1})Plate(t,"Serife",new V(x,j*.029f,0),new V(.023f,.005f,.003f),Ink,.001f);
        }
    }
}
