using System;
using System.Collections.Generic;
using UnityEngine;
using V = UnityEngine.Vector3;
using P = UnityEngine.Vector2;

// Centred inspection models. Front faces -Z. Only the six mechanically independent meshes move.
public static class Watch61 {
    const float Tau = 6.28318530718f;
    static float Sin(float a) => (float)Math.Sin(a);
    static float Cos(float a) => (float)Math.Cos(a);
    static P Polar(float a) => new P(Cos(a), Sin(a));
    static Color32 Tone(int rgb, byte gloss) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, gloss);
    static readonly Color32 Brass = Tone(0xB7884A, 180), Gold = Tone(0xD6A75F, 207), Edge = Tone(0xEACB86, 217),
        Bronze = Tone(0x80562D, 152), Patina = Tone(0x58432C, 108), Steel = Tone(0x929B98, 181),
        Nickel = Tone(0xC4C5B9, 201), Blue = Tone(0x283D46, 147), Iron = Tone(0x4D514D, 136),
        Bed = Tone(0x2F332F, 90), Shadow = Tone(0x171913, 34), Ink = Tone(0x151C22, 75),
        Ruby = Tone(0x8E3329, 173), Paint = Tone(0xCA5F39, 68), Dial = Tone(0xFFFFFF, 0), Turned = Tone(0xAC8047, 255);

    static Material close, room;
    static Material Surface(bool world) {
        if (!close) {
            var shader = Resources.Load<Shader>("Watch61");
            var face = Resources.Load<Texture2D>("Watch61Dial");
            if (!shader || !face) throw new InvalidOperationException("Missing Resources/Watch61 or Watch61Dial");
            close = new Material(shader) {name="Eingriff · Metall", mainTexture=face};
            room = new Material(close) {name="Eingriff · Raum"};
            room.SetFloat("_InWorld", 1);
        }
        return world ? room : close;
    }
    public static void InWorld(Transform root, bool world=true) {
        foreach (var piece in root.GetComponentsInChildren<MeshRenderer>(true))
            piece.sharedMaterial=Surface(world);
    }

    static readonly Dictionary<string,Mesh> cache = new Dictionary<string,Mesh>();
    static Transform Part(Transform parent, string name, Action<Form> draw, V pos=default) {
        var go = new GameObject(name);
        if (parent) go.layer=parent.gameObject.layer;
        go.transform.SetParent(parent,false);
        go.transform.localPosition=pos;
        if (!cache.TryGetValue(name,out Mesh mesh) || !mesh) {
            var shape = new Form();
            draw(shape);
            mesh = shape.Bake(name);
            cache[name] = mesh;
        }
        go.AddComponent<MeshFilter>().sharedMesh=mesh;
        go.AddComponent<MeshRenderer>().sharedMaterial=Surface(false);
        return go.transform;
    }
    public static Transform Create(Transform parent) {
        var body = Part(parent,"Watch",Body);
        var lid = Part(body,"Lid",Cover,new V(-.479f,0,.148f));
        Part(lid,"Lock",Cylinder,new V(.758f,.016f,.055f));
        Part(body,"SlideA",a=>Latch(a,true),new V(.068f,.111f,.13f));
        Part(body,"SlideB",b=>Latch(b,false),new V(0,-.012f,.13f));
        var axle=Axle(body);
        axle.localPosition=new V(0,-.117f,.025f);
        axle.localRotation=Quaternion.Euler(0,90,0);
        return body;
    }
    public static Transform Countershaft77(Transform parent) => Part(parent,"Vorgelege",g=>{
        // Module and offset match the 28-tooth removable gear. Half a pitch separates the two crowns.
        g.Turn(default,Tau/20,()=>Teeth(g,default,.102f,.140f,.072f,-.036f,.036f,10,Iron));
        g.Rim(default,.03f,.078f,-.042f,.042f,Steel,40);
        g.Rim(default,.061f,.074f,-.045f,-.042f,Patina,40);
        g.Stud(default,.032f,-.117f,.11f,Bronze,32);
        Teeth(g,default,.059f,.079f,.029f,-.112f,-.055f,12,Steel);
        g.Stud(default,.041f,-.121f,-.111f,Iron,24);
        g.Bar(default,.048f,.008f,-.123f,-.121f,.002f,Nickel);
    },new V(0,.463f,-.084f));
    public static Transform Gear(Transform parent) => Part(parent,"Gear",Wheel);
    public static Transform Axle(Transform parent) => Part(parent,"Axle",Spindle);
    public static Transform Key(Transform parent) => Part(parent,"Key",Winder);

    sealed class Form {
        readonly List<V> points = new List<V>(), normals = new List<V>();
        readonly List<Color32> colours = new List<Color32>();
        readonly List<int> indices = new List<int>();
        public Mesh Bake(string name) {
            var mesh = new Mesh {name="Bau17 / "+name};
            if (points.Count>65535) mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetColors(colours);
            mesh.SetTriangles(indices,0,true);
            mesh.UploadMeshData(true);
            return mesh;
        }
        void Add(V p, V n, Color32 c) { points.Add(p); normals.Add(n); colours.Add(c); }
        void Tri(int i, int j, int k) { indices.Add(i); indices.Add(j); indices.Add(k); }
        void Quad(V a,V b,V c,V d,Color32 col) {
            int k=points.Count;
            var n=V.Cross((b-a)*1000,(c-a)*1000).normalized;
            Add(a,n,col); Add(b,n,col); Add(c,n,col); Add(d,n,col);
            Tri(k,k+1,k+2); Tri(k,k+2,k+3);
        }
        // Rotate a finished mesh section around X, keeping individual hardware out of the hierarchy.
        public void Upright(V at, Action draw) {
            int k=points.Count;
            draw();
            for (;k<points.Count;k++) {
                V p=points[k], n=normals[k];
                points[k]=new V(p.x,p.z,-p.y)+at;
                normals[k]=new V(n.x,n.z,-n.y);
            }
        }
        public void Turn(P at, float angle, Action draw) {
            int k=points.Count;
            draw();
            V Rotate(V v) => new V(v.x*Cos(angle)-v.y*Sin(angle), v.x*Sin(angle)+v.y*Cos(angle),v.z);
            for (;k<points.Count;k++) {
                points[k]=Rotate(points[k])+(V)at;
                normals[k]=Rotate(normals[k]);
            }
        }
        public void Lathe(P p, Color32 col, int count, params (float r,float z)[] profile) {
            for (int j=1;j<profile.Length;j++) {
                var a=profile[j-1]; var b=profile[j];
                var norm = new P(b.z-a.z,a.r-b.r).normalized;
                int first=points.Count;
                for (int i=0;i<count;i++) {
                    var q=Polar(Tau*i/count);
                    var n=new V(q.x*norm.x,q.y*norm.x,norm.y);
                    if (a.r>0) Add(new V(p.x+a.r*q.x,p.y+a.r*q.y,a.z), n,col);
                    if (b.r>0) Add(new V(p.x+b.r*q.x,p.y+b.r*q.y,b.z), n,col);
                }
                if (a.r==0 || b.r==0) {
                    int centre=points.Count;
                    Add(new V(p.x,p.y,a.r==0?a.z:b.z),a.r==0?V.back:V.forward,col);
                    for (int i=0;i<count;i++) {
                        int k=first+i, next=first+(i+1)%count;
                        if (a.r==0) Tri(centre,next,k); else Tri(centre,k,next);
                    }
                } else {
                    for (int i=0;i<count;i++) {
                        int k=first+2*i, next=first+2*((i+1)%count);
                        Tri(k,next,next+1); Tri(k,next+1,k+1);
                    }
                }
            }
        }
        public void Stud(P p, float r, float back, float front, Color32 c, int n=24) {
            float cut=Math.Min(.143f*r,(front-back)*.28f);
            Lathe(p,c,n,(0,back),(r-cut,back),(r,back+cut),(r,front-cut),(r-cut,front),(0,front));
        }
        public void Rim(P p, float inner, float outer, float z0,float z1, Color32 c, int n=64) {
            float cut=Math.Min(.24f*(outer-inner),(z1-z0)*.26f);
            Lathe(p,c,n,(inner+cut,z0),(outer-cut,z0),(outer,z0+cut),(outer,z1-cut),
                            (outer-cut,z1),(inner+cut,z1),(inner,z1-cut),(inner,z0+cut),(inner+cut,z0));
        }
        public void Slot(P p,float r,float z,float angle) {
            Stud(p,r*1.17f,z-.013f,z-.005f,Shadow,18);
            Stud(p,r,z-.008f,z,Steel,18);
            var u=Polar(angle)*r*.76f;
            Stroke(p-u,p+u,r*.244f,z+.0005f,Ink);
        }
        public void Stroke(P a,P b,float width,float z,Color32 c,bool back=true) {
            var v=(b-a).normalized;
            var t=new P(-v.y,v.x)*width*(back?.5f:-.5f);
            Quad(At(a-t,z),At(b-t,z),At(b+t,z),At(a+t,z),c);
        }
        static V At(P p,float z)=>new V(p.x,p.y,z);
        // Flat-sided closed curves, counterclockwise about +Z. Used for chamfered catches and tooth profiles.
        public void Band(P[] a,float za,P[] b,float zb,Color32 c) {
            for (int i=0;i<a.Length;i++) {
                int j=(i+1)%a.Length;
                Quad(At(a[i],za),At(a[j],za),At(b[j],zb),At(b[i],zb),c);
            }
        }
        static P[] Chamfer(P p,float w,float h,float cut) {
            float a=w*.5f,b=h*.5f;
            return new[]{p+new P(a,b-cut),p+new P(a-cut,b),p+new P(cut-a,b),p+new P(-a,b-cut),
                         p+new P(-a,cut-b),p+new P(cut-a,-b),p+new P(a-cut,-b),p+new P(a,cut-b)};
        }
        public void Bar(P p,float w,float h,float z0,float z1,float cut,Color32 c) {
            float bevel=Math.Min(cut*.44f,(z1-z0)*.32f);
            var outer=Chamfer(p,w,h,cut);
            var inner=Chamfer(p,w-bevel*2,h-bevel*2,cut-bevel*.6f);
            Band(inner,z0,outer,z0+bevel,c);
            Band(outer,z0+bevel,outer,z1-bevel,c);
            Band(outer,z1-bevel,inner,z1,c);
            for (int side=0;side<2;side++) {
                int first=points.Count;
                for (int j=0;j<inner.Length;j++) Add(At(inner[j],side==0?z0:z1),side==0?V.back:V.forward,c);
                for (int j=1;j<inner.Length-1;j++) {
                    if (side==0) Tri(first,first+j+1,first+j); else Tri(first,first+j,first+j+1);
                }
            }
        }
    }

    static P[] Circle(P p,int n,float r,float yScale=1) {
        var path=new P[n];
        for (int i=0;i<n;i++) path[i]=p+new P(Cos(i*Tau/n)*r,Sin(i*Tau/n)*r*yScale);
        return path;
    }
    static void Bore(Form g,float bore,float halfWidth,float top,float outer,float lo,float hi,Color32 metal) {
        const int arc=56;
        var hole=new P[arc+9];
        float offset=(float)Math.Asin(halfWidth/bore);
        for (int i=0;i<=arc;i++) hole[i]=Polar(Tau*.25f+offset+(Tau-2*offset)*i/arc)*bore;
        for (int i=0;i<8;i++) hole[arc+1+i]=new P(halfWidth*(1-2f*i/7),top);
        var rim=Array.ConvertAll(hole,v=>v.normalized*outer);
        var lead=Array.ConvertAll(hole,v=>v*1.065f);
        g.Band(lead,lo,rim,lo,metal);
        g.Band(rim,lo,rim,hi,metal);
        g.Band(rim,hi,lead,hi,metal);
        g.Band(lead,hi,hole,hi-.003f,Edge);
        g.Band(hole,hi-.003f,hole,lo+.003f,Patina);
        g.Band(hole,lo+.003f,lead,lo,Edge);
    }
    static void Teeth(Form g,P p,float root,float outside,float inside,float z0,float z1,int count,Color32 metal) {
        float[] step={0,.145f,.24f,.344f,.656f,.76f,.855f,.964f};
        float[] radii={0,0,.62f,1,1,.62f,0,0};
        var a=new P[count*8]; var b=new P[count*8]; var c=new P[count*8];
        float cut=Math.Min((z1-z0)*.16f,(outside-root)*.116f);
        for (int i=0;i<a.Length;i++) {
            var v=Polar((i/8+step[i%8])*Tau/count);
            float r=root+(outside-root)*radii[i%8];
            a[i]=p+v*inside;b[i]=p+v*(r-cut);c[i]=p+v*r;
        }
        g.Band(a,z0,b,z0,metal);
        g.Band(b,z0,c,z0+cut,Gold);
        g.Band(c,z0+cut,c,z1-cut,Bronze);
        g.Band(c,z1-cut,b,z1,Gold);
        g.Band(b,z1,a,z1,metal);
        g.Band(a,z1,a,z0,Bronze);
    }
    static void Wheel(Form g) {
        Teeth(g,default,.318f,.36f,.256f,-.044f,.044f,28,Brass);
        g.Rim(default,.265f,.304f,-.049f,.049f,Gold,112);
        g.Rim(default,.285f,.289f,-.0495f,.0495f,Patina,112);
        g.Rim(default,.267f,.272f,-.051f,.051f,Edge,112);
        for (int i=0;i<6;i++) {
            g.Turn(default,Tau*i/6,()=>{
                g.Bar(new P(0,.188f),.048f,.168f,-.027f,.027f,.011f,Brass);
                g.Bar(new P(0,.19f),.016f,.123f,-.028f,.028f,.005f,Bronze);
                g.Stud(new P(0,.277f),.012f,-.054f,.054f,Steel,16);
                g.Stud(new P(0,.277f),.005f,-.055f,.055f,Iron,12);
            });
        }
        g.Rim(default,.112f,.137f,-.054f,.054f,Brass);
        g.Rim(default,.11f,.119f,-.062f,.062f,Patina);
        Bore(g,.067f,.020f,.087f,.114f,-.079f,.079f,Steel);
        foreach (int side in new[]{-1,1}) {
            float z=.0795f*side;
            g.Stroke(new P(-.009f,.106f),new P(0,.094f),.006f,z,Paint,side>0);
            g.Stroke(new P(.009f,.106f),new P(0,.094f),.006f,z,Paint,side>0);
        }
    }
    static void Spindle(Form g) {
        g.Lathe(default,Steel,48,(0,-.325f),(.041f,-.325f),(.048f,-.318f),(.048f,-.28f),
            (.054f,-.277f),(.054f,-.246f),(.061f,-.243f),(.064f,-.238f),(.064f,.206f),
            (.057f,.214f),(.057f,.256f),(.043f,.262f),(.043f,.319f),(.035f,.325f),(0,.325f));
        g.Rim(default,.051f,.062f,-.276f,-.255f,Brass,40);
        g.Rim(default,.063f,.068f,-.208f,-.194f,Iron,40);
        g.Rim(default,.063f,.068f,-.193f,-.187f,Gold,40);
        g.Rim(default,.062f,.085f,-.12f,-.081f,Brass,48);
        g.Rim(default,.084f,.0855f,-.115f,-.11f,Patina,48);
        g.Rim(default,.055f,.063f,.215f,.251f,Brass,40);
        g.Rim(default,.061f,.0635f,.225f,.234f,Patina,40);
        g.Rim(default,.042f,.044f,.295f,.301f,Blue,40);
        g.Bar(new P(0,.07f),.034f,.023f,-.08f,.116f,.003f,Gold);
        g.Stroke(new P(0,.066f),new P(0,.08f),.011f,-.1205f,Paint,false);
        g.Stroke(new P(-.019f,0),new P(.019f,0),.008f,-.3255f,Ink,false);
        g.Lathe(default,Ink,20,(.013f,.3255f),(0,.3255f));
    }
    static void Winder(Form g) {
        g.Upright(new V(0,0,-.216f),()=>{
            var a=Circle(default,56,.073f,.735f); var b=Circle(default,56,.082f,.766f);
            var c=Circle(default,56,.113f,.789f); var d=Circle(default,56,.119f,.79f);
            g.Band(a,-.009f,b,-.016f,Edge);
            g.Band(b,-.016f,c,-.016f,Brass);
            g.Band(c,-.016f,d,-.009f,Gold);
            g.Band(d,-.009f,d,.009f,Bronze);
            g.Band(d,.009f,c,.016f,Gold);
            g.Band(c,.016f,b,.016f,Brass);
            g.Band(b,.016f,a,.009f,Edge);
            g.Band(a,.009f,a,-.009f,Bronze);
            foreach (int side in new[]{-1,1}) {
                g.Stud(new P(.096f*side,0),.014f,-.019f,.019f,Gold,18);
                g.Stud(new P(.096f*side,0),.006f,-.02f,.02f,Patina,14);
            }
        });
        g.Lathe(default,Brass,36,(0,-.148f),(.026f,-.148f),(.034f,-.133f),(.034f,-.117f),
            (.041f,-.109f),(.041f,-.096f),(.029f,-.087f),(.026f,-.06f),(.021f,-.049f),
            (.021f,.244f),(.018f,.25f),(0,.25f));
        g.Rim(default,.031f,.043f,-.127f,-.116f,Gold,32);
        g.Rim(default,.026f,.034f,-.087f,-.079f,Patina,32);
        g.Rim(default,.02f,.025f,-.052f,-.039f,Gold,32);
        g.Rim(default,.02f,.025f,-.037f,-.03f,Bronze,32);
        g.Rim(default,.02f,.031f,.153f,.169f,Gold,32);
        g.Rim(default,.02f,.031f,.17f,.18f,Bronze,32);
        g.Bar(new P(0,.027f),.016f,.022f,.183f,.248f,.002f,Gold);
    }
    static void Cylinder(Form g) {
        Bore(g,.024f,.010f,.042f,.053f,-.041f,0,Gold);
        g.Rim(default,.047f,.051f,.0002f,.0006f,Bronze,48);
        g.Stroke(new P(-.033f,0),new P(-.043f,0),.005f,.001f,Ink);
        g.Stroke(new P(.033f,0),new P(.043f,0),.005f,.001f,Ink);
    }

    static void Cover(Form g) {
        var centre=new P(.479f,0); var key=new P(.758f,.016f);
        var rim=Circle(centre,120,.422f);var socket=Circle(key,120,.054f);
        g.Band(socket,.013f,rim,.013f,Brass);
        g.Band(rim,.013f,rim,.031f,Bronze);
        g.Band(rim,.031f,socket,.031f,Turned);
        g.Band(socket,.031f,socket,.013f,Shadow);
        g.Lathe(centre,Brass,120,(.433f,-.002f),(.453f,-.002f),(.462f,.003f),(.462f,.009f),
            (.454f,.019f),(.436f,.028f),(.421f,.031f),(.418f,.025f),(.418f,.012f),(.433f,.006f),(.433f,-.002f));
        g.Rim(centre,.432f,.45f,.008f,.026f,Gold,120);
        g.Rim(centre,.413f,.427f,.016f,.033f,Edge,120);
        g.Rim(centre,.391f,.395f,.028f,.032f,Patina,120);
        g.Rim(centre,.384f,.386f,.028f,.032f,Gold,120);
        g.Rim(centre,.38f,.39f,.01f,.018f,Bronze,112);
        g.Rim(centre,.373f,.376f,.009f,.018f,Edge,112);
        g.Rim(key,.0535f,.069f,.025f,.05f,Patina,64);
        g.Rim(key,.058f,.067f,.044f,.054f,Edge,64);
        g.Rim(key,.052f,.066f,-.012f,.02f,Iron,56);
        g.Stud(key,.054f,-.014f,-.009f,Shadow,52);
        g.Slot(key+new P(0,.086f),.012f,.04f,1.3f);
        g.Slot(key-new P(0,.086f),.012f,.04f,-.2f);
        // Circular wear around the key spindle.
        for(int i=0;i<17;i++) {
            float a=.013f+i*.079f;
            g.Stroke(key+.076f*Polar(a),key+.076f*Polar(a+.081f),.003f,.032f,Edge);
        }
        g.Rim(centre,.149f,.157f,.028f,.034f,Gold,72);
        g.Rim(centre,.135f,.14f,.028f,.034f,Patina,72);
        g.Stud(centre,.124f,.027f,.035f,Bronze,72);
        g.Stud(centre,.113f,.031f,.036f,Brass,72);
        Emblem(g,centre,.037f,true);
        Emblem(g,centre,.012f,false);
        g.Bar(new P(.038f,0),.061f,.081f,-.001f,.017f,.008f,Bronze);
        g.Upright(default,()=>g.Stud(default,.021f,-.047f,.047f,Gold,28));
    }
    static void Emblem(Form g,P centre,float z,bool rear) {
        foreach (int d in new[]{-1,1}) {
            for (int j=0;j<3;j++)
                g.Stroke(centre+new P(.024f*d,.013f-j*.012f),centre+new P((.092f-.016f*j)*d,.03f-j*.017f),.006f,z,Patina,rear);
            g.Stroke(centre+new P(0,.038f),centre+new P(.023f*d,0),.005f,z,Bronze,rear);
            g.Stroke(centre-new P(0,.038f),centre+new P(.023f*d,0),.005f,z,Bronze,rear);
        }
        g.Stroke(centre-new P(0,.012f),centre+new P(0,.012f),.009f,z,Edge,rear);
    }
    static void ClockHand(Form g,float length,float width,float z,float angle) {
        g.Turn(default,angle,()=>{
            g.Bar(new P(length*.217f,0),length*.733f,width,z,z+.003f,width*.18f,Ink);
            g.Rim(new P(length*.65f,0),width*.77f,width*1.63f,z-.0005f,z+.003f,Ink,32);
            g.Rim(new P(length*.65f,0),width*.82f,width*1.11f,z-.0008f,z+.002f,Blue,32);
            g.Stroke(new P(length*.711f,0),new P(length,0),width*.62f,z,Ink,false);
            g.Stroke(new P(.035f,0),new P(.532f*length,0),width*.18f,z-.0005f,Steel,false);
        });
    }
    static void Body(Form g) {
        const int n=120;
        g.Lathe(default,Brass,n,(.412f,-.102f),(.415f,-.129f),(.426f,-.138f),(.443f,-.14f),
              (.456f,-.137f),(.467f,-.128f),(.471f,-.11f),(.485f,-.102f),(.496f,-.082f),
              (.499f,-.059f),(.499f,.071f),(.495f,.099f),(.488f,.115f),(.473f,.131f),(.465f,.14f),
              (.431f,.14f),(.424f,.132f),(.424f,-.07f),(.412f,-.102f));
        g.Rim(default,.408f,.42f,-.124f,-.101f,Patina,n);
        g.Rim(default,.426f,.43f,-.14f,-.131f,Edge,n);
        g.Rim(default,.439f,.443f,-.141f,-.13f,Bronze,n);
        g.Rim(default,.453f,.458f,-.138f,-.122f,Gold,n);
        g.Rim(default,.466f,.476f,-.115f,-.102f,Bronze,n);
        g.Rim(default,.488f,.499f,-.084f,-.072f,Gold,n);
        g.Rim(default,.496f,.5f,-.044f,.058f,Bronze,n);
        g.Rim(default,.488f,.499f,.082f,.094f,Gold,n);
        g.Rim(default,.429f,.445f,.131f,.143f,Patina,n);
        g.Rim(default,.436f,.44f,.14f,.144f,Edge,n);
        g.Lathe(default,Dial,n,(0,-.103f),(.417f,-.103f));
        ClockHand(g,.244f,.018f,-.115f,2.52f);
        ClockHand(g,.371f,.011f,-.123f,.352f);
        g.Stud(default,.028f,-.131f,-.104f,Blue);
        g.Stud(default,.018f,-.134f,-.127f,Brass);
        g.Stud(default,.008f,-.136f,-.131f,Ink);
        var sec=new P(0,-.2101f);
        g.Stroke(sec+new P(.035f,.007f),sec-new P(.091f,.0182f),.0045f,-.108f,Ruby,false);
        g.Stud(sec,.009f,-.112f,-.104f,Brass,16);
        g.Stud(sec,.004f,-.113f,-.11f,Ink,12);
        // Winding crown and suspension bow.
        g.Upright(default,()=>{
            g.Stud(default,.045f,.482f,.562f,Bronze,32);
            g.Stud(default,.054f,.501f,.519f,Gold,36);
            g.Stud(default,.061f,.534f,.595f,Brass,40);
            Teeth(g,default,.061f,.067f,.055f,.547f,.586f,28,Gold);
            g.Stud(default,.052f,.589f,.601f,Bronze,40);
            g.Stud(default,.041f,.595f,.605f,Gold,40);
        });
        var bow = new (float,float)[17];
        for(int i=0;i<bow.Length;i++) bow[i]=(.125f+.016f*Cos(Tau*i/16), .016f*Sin(Tau*i/16));
        g.Lathe(new P(0,.649f),Gold,64,bow);
        foreach (int d in new[]{-1,1}) {
            g.Upright(new V(-.479f,.083f*d,.148f),()=>{
                g.Stud(default,.021f,-.034f,.034f,Brass,28);
                g.Stud(default,.014f,-.037f,.037f,Iron,24);
            });
            g.Bar(new P(-.458f,.081f*d),.055f,.064f,.107f,.14f,.007f,Brass);
        }
        Movement(g);
    }

    static void Train(Form g,P p,float r,int teeth,float z) {
        Teeth(g,p,r*.874f,r,r*.696f,z-.018f,z,teeth,Brass);
        g.Rim(p,r*.707f,r*.796f,z-.015f,z+.003f,Gold,48);
        for (int i=0;i<5;i++)
            g.Turn(p,i*Tau/5+.33f,()=>g.Bar(new P(0,r*.437f),r*.132f,r*.59f,z-.016f,z-.003f,.005f,Brass));
        g.Stud(p,.235f*r,-.064f,z+.006f,Bronze,24);
        g.Stud(p,.181f*r,z+.004f,z+.012f,Gold,24);
        g.Stud(p,.091f*r,z+.009f,z+.017f,Ruby,20);
    }
    static void Movement(Form g) {
        g.Stud(default,.426f,-.099f,-.063f,Bed,96);
        g.Rim(default,.397f,.425f,-.076f,.074f,Iron,96);
        g.Rim(default,.402f,.421f,.07f,.093f,Bronze,96);
        var train=new P(-.191f,.17f);
        Train(g,train,.173f,32,.039f);
        Train(g,new P(.038f,.29f),.098f,18,.022f);
        Train(g,new P(.233f,.186f),.132f,24,.028f);
        Train(g,new P(-.055f,-.301f),.091f,20,.003f);
        Train(g,new P(.111f,-.266f),.087f,18,.012f);
        g.Rim(train,.048f,.06f,.025f,.075f,Steel,48);
        g.Rim(train,.057f,.069f,.067f,.078f,Brass,48);
        g.Turn(train,.66f,()=>{
            g.Bar(new P(-.096f,0),.145f,.051f,.048f,.073f,.012f,Steel);
            g.Slot(new P(-.129f,0),.014f,.081f,-.47f);
        });
        // Cradle and guide ways are behind the removable shaft, never part of its mesh.
        g.Bar(new P(0,-.116f),.675f,.175f,-.079f,-.046f,.037f,Shadow);
        foreach (int d in new[]{-1,1}) {
            float x=.236f*d;
            g.Bar(new P(x,-.116f),.075f,.215f,-.063f,-.038f,.009f,Brass);
            g.Bar(new P(x,-.211f),.075f,.054f,-.044f,.058f,.01f,Steel);
            g.Slot(new P(x,-.211f),.015f,.065f,d*.614f);
            g.Bar(new P(x,-.022f),.075f,.042f,-.043f,.053f,.009f,Steel);
            g.Slot(new P(x,-.022f),.012f,.06f,-d*.925f);
            g.Bar(new P(.351f*d,-.116f),.047f,.109f,-.056f,.078f,.012f,Bronze);
            g.Slot(new P(.351f*d,-.116f),.014f,.084f,.25f*d);
        }
        g.Bar(new P(.127f,.111f),.434f,.098f,.061f,.099f,.012f,Iron);
        g.Bar(new P(0,.122f),.103f,.302f,.071f,.105f,.017f,Iron);
        g.Bar(new P(.132f,.111f),.407f,.046f,.098f,.107f,.01f,Shadow);
        g.Bar(new P(0,.122f),.047f,.278f,.103f,.109f,.015f,Shadow);
        foreach (int d in new[]{-1,1}) {
            g.Stroke(new P(-.071f,.111f+.04f*d),new P(.331f,.111f+.04f*d),.005f,.106f,Nickel);
            g.Stroke(new P(.042f*d,.022f),new P(.042f*d,.254f),.005f,.1065f,Nickel);
            g.Slot(new P(.032f*d,.248f),.01f,.111f,-1.34f*d);
        }
        // Wear continues beyond both thumb plates and marks the direction of their travel.
        for(int i=0;i<5;i++) {
            g.Stroke(new P(.185f,.095f+i*.007f),new P(.327f-.013f*(i%3),.096f+i*.007f),.0014f,.108f,i==3?Edge:Bronze);
            g.Stroke(new P(-.014f+i*.007f,.137f),new P(-.013f+i*.007f,.23f-.01f*(i%4)),.0016f,.11f,i==2?Edge:Bronze);
        }
        for (int i=0;i<8;i++) {
            float a=(i+.5f)*Tau/8;
            g.Slot(Polar(a)*.411f,.012f,.103f,3.8f*a);
        }
    }
    static void Latch(Form g,bool horizontal) {
        if (horizontal) {
            g.Bar(default,.254f,.068f,-.017f,.008f,.009f,Brass);
            g.Bar(new P(-.109f,0),.027f,.069f,-.018f,.012f,.005f,Steel);
            g.Slot(new P(.098f,0),.012f,.015f,.61f);
        } else {
            g.Bar(new P(0,-.029f),.065f,.218f,-.016f,.007f,.01f,Brass);
            g.Bar(new P(0,-.124f),.112f,.054f,-.017f,.012f,.009f,Steel);
            g.Slot(new P(0,-.124f),.012f,.018f,-.69f);
        }
        g.Turn(default,horizontal?0:Tau*.25f,()=>{
            g.Bar(default,.106f,.068f,.006f,.014f,.011f,Patina);
            g.Bar(default,.103f,.064f,.012f,.02f,.01f,Gold);
            for (int i=-2;i<=2;i++)
                g.Bar(new P(i*.014f,0),.008f,.046f,.019f,.025f,.002f,Edge);
            foreach (int d in new[]{-1,1})
                g.Stroke(new P(.053f,.013f*d),new P(.069f,0),.005f,.009f,Patina);
        });
    }
}
