using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;

// The desk and inspection view share the same moving parts and geometry.
static class Werk61 {
    static readonly Material[] paint=new Material[11];
    const int Enamel=0,Brass=1,Steel=2,Black=3,Gold=4,Bulb=5,Felt=6,Rag=7,Red=8,Green=9,Ink=10;
    static readonly Color32[] color={
        new(45,76,68,255),new(178,122,53,255),new(114,119,114,255),new(32,34,32,255),
        new(224,175,89,255),new(255,235,191,255),new(71,63,45,255),new(42,40,31,255),
        new(129,48,31,255),new(64,78,59,255),new(200,190,153,255)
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
            m.SetColor("_Farbe",color[surface]);m.SetFloat("_Typ",surface>7?0:surface);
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
    public static Transform Lamp(){
        var t=Part(null,"Gelenkleuchte · 01");
        Turned(t,"Gussfuß",new V(0,-.483f,0),Enamel,Up,(.004f,-.044f),(.239f,-.044f),(.263f,-.03f),(.263f,-.013f),(.249f,0),(.235f,.033f),(.154f,.056f),(.069f,.066f),(.004f,.067f));
        Disc(t,"Fußring",new V(0,-.499f,0),.264f,.014f,Brass,Up);
        Disc(t,"Sockel",new V(0,-.403f,0),.113f,.045f,Black,Up);
        var sw=Part(t,"Druckschalter",new V(.092f,-.439f,-.157f),Q.Euler(-16,0,0));
        Disc(sw,"Fassung",V.zero,.054f,.026f,Brass,Up);
        Disc(sw,"Bakelit",new V(0,.026f,0),.042f,.037f,Black,Up);
        Disc(sw,"Punkt",new V(0,.046f,0),.012f,.002f,Ink,Up);
        Disc(t,"Gelenk unten",new V(0,-.349f,0),.087f,.093f,Brass,Up);
        Plate(t,"Hohlschaft",new V(0,-.068f,.026f),new V(.159f,.471f,.097f),Enamel,.033f);
        Plate(t,"Schacht",new V(0,-.077f,-.026f),new V(.122f,.348f,.009f),Black,.019f);
        foreach(int s in new[]{-1,1}){
            Plate(t,"Schiene",new V(s*.071f,-.057f,-.049f),new V(.019f,.449f,.058f),Brass,.006f);
            Screw(t,s*.069f,.135f,-.078f,.008f);Screw(t,s*.069f,-.268f,-.078f,.008f);
        }
        // Hinge runs along the vertical stem, above the sliding sleeve.
        var hinge=Part(t,"Schaftklappe",new V(-.072f,-.049f,-.081f));
        Plate(hinge,"Deckel",new V(.072f,0,0),new V(.143f,.324f,.014f),Enamel,.012f);
        Plate(hinge,"Messingrand",new V(.122f,0,-.011f),new V(.014f,.239f,.008f),Brass,.004f);
        for(int j=0;j<3;j++)Disc(hinge,"Scharnier",new V(0,-.103f+j*.103f,0),.0105f,.088f,Steel,Up);
        var collar=Part(t,"Hülse",new V(0,-.222f,0));
        Plate(collar,"Spange",new V(0,0,-.077f),new V(.194f,.067f,.059f),Brass,.014f);
        for(int j=-3;j<=3;j++)Plate(collar,"Rändel",new V(.018f*j,0,-.108f),new V(.006f,.049f,.006f),Steel);
        Score(t,new V(.071f,-.295f,-.077f),.085f,true);
        Disc(t,"Gelenk oben",new V(0,.209f,0),.069f,.136f,Black);
        Disc(t,"Flügelmutter",new V(0,.209f,-.084f),.048f,.028f,Brass);
        Screw(t,0,.209f,-.101f,.027f);
        Rod(t,"Bügel",new V(0,.214f,0),new V(-.23f,.522f,.041f),.032f,Brass);
        Rod(t,"Bügel",new V(-.23f,.522f,.041f),new V(-.346f,.483f,.025f),.031f,Black);
        var shade=Part(t,"Reflektor",new V(-.343f,.435f,.012f),Q.Euler(-77,0,-23));
        Turned(shade,"Schirm",V.zero,Enamel,Q.identity,(.287f,-.143f),(.297f,-.139f),(.294f,-.118f),(.235f,.029f),(.175f,.104f),(.109f,.124f),(.002f,.125f));
        Turned(shade,"Porzellan",V.zero,Ink,Q.identity,(.002f,.115f),(.105f,.114f),(.165f,.095f),(.224f,.021f),(.283f,-.123f),(.286f,-.141f));
        Disc(shade,"Rand",new V(0,0,-.139f),.296f,.016f,Brass,Q.identity,.282f);
        Disc(shade,"Hals",new V(0,0,.14f),.078f,.063f,Black);
        Turned(shade,"Glühbirne",new V(0,0,-.03f),Bulb,Q.identity,(.001f,-.114f),(.055f,-.092f),(.081f,-.05f),(.081f,0),(.058f,.049f),(.039f,.074f),(.037f,.133f));
        return t;
    }
    public static Transform Box(){
        var t=Part(null,"Werkzeugkasten · 02");
        Plate(t,"Boden",new V(0,-.224f,0),new V(1.23f,.053f,.63f),Black,.018f);
        Plate(t,"Filz",new V(0,-.191f,0),new V(1.16f,.027f,.59f),Felt);
        for(int s=-1;s<2;s+=2){
            Plate(t,"Seitenblech",new V(s*.598f,-.044f,0),new V(.037f,.367f,.602f),Green);
            Plate(t,"Stirnblech",new V(0,-.044f,s*.297f),new V(1.19f,.368f,.034f),Green);
            Plate(t,"Falz",new V(0,.122f,s*.302f),new V(1.224f,.024f,.044f),Steel);
            foreach(int k in new[]{-1,1}){
                Plate(t,"Kantenschutz",new V(s*.561f,-.05f,k*.312f),new V(.102f,.333f,.021f),Black,.012f);
                if(k<0)foreach(float y in new[]{-.172f,.075f})Screw(t,s*.559f,y,-.327f);
            }
            Disc(t,"Band",new V(s*.381f,.146f,.314f),.03f,.25f,Steel,Q.Euler(0,90,0));
        }
        Plate(t,"Trennsteg",new V(-.133f,-.092f,0),new V(.026f,.183f,.551f),Felt);
        var lid=Part(t,"Deckel",new V(0,.14f,.311f));
        Plate(lid,"Deckplatte",new V(0,.115f,-.31f),new V(1.241f,.045f,.636f),Green,.019f);
        Plate(lid,"Innenseite",new V(0,.089f,-.31f),new V(1.178f,.021f,.553f),Black,.009f);
        for(int s=-1;s<2;s+=2){
            Plate(lid,"Sturz",new V(0,.06f,-.31f+s*.30f),new V(1.22f,.112f,.035f),Green);
            Plate(lid,"Wange",new V(s*.602f,.06f,-.31f),new V(.039f,.112f,.62f),Green);
            Plate(lid,"Grifflasche",new V(s*.217f,.165f,-.31f),new V(.071f,.054f,.117f),Brass);
            Rod(lid,"Klammer",new V(s*.217f,.168f,-.31f),new V(s*.198f,.259f,-.31f),.024f,Steel);
            Plate(lid,"Sicke",new V(0,.14f,-.31f+s*.184f),new V(1.033f,.021f,.043f),Green,.01f);
            Plate(lid,"Zunge",new V(s*.119f,-.046f,-.643f),new V(.104f,.206f,.029f),Steel);
            Plate(lid,"Auge",new V(s*.119f,-.095f,-.661f),new V(.093f,.079f,.026f),Black);
            Screw(lid,s*.119f,.059f,-.66f);
        }
        Rod(lid,"Tragegriff",new V(-.204f,.259f,-.31f),new V(.204f,.259f,-.31f),.041f,Black);
        Plate(t,"Beschlag",new V(0,-.056f,-.333f),new V(.942f,.237f,.035f),Black,.024f);
        for(int s=-1;s<2;s+=2){
            var catchT=Part(t,s<0?"Riegel links":"Riegel rechts",new V(s*.228f,-.005f,-.38f));
            Plate(catchT,"Schubstange",V.zero,new V(.345f,.055f,.033f),Brass);
            Plate(catchT,"Daumen",new V(-s*.044f,0,-.026f),new V(.09f,.098f,.034f),Steel,.016f);
            for(int j=-2;j<3;j++)Plate(catchT,"Grat",new V(-s*.044f+.014f*j,0,-.044f),new V(.006f,.071f,.006f),Brass);
            Plate(t,"Führung",new V(s*.399f,-.005f,-.391f),new V(.068f,.128f,.042f),Steel);
            foreach(float y in new[]{-.049f,.041f})Screw(t,s*.399f,y,-.416f,.009f);
            Score(t,new V(s*.243f,-.081f,-.353f),.137f);
        }
        var stop=Part(t,"Sperrstift",new V(0,-.026f,-.392f));
        Plate(stop,"Nase",V.zero,new V(.101f,.169f,.048f),Brass,.011f);
        foreach(int s in new[]{-1,1}){
            Plate(stop,"Sperrlasche",new V(s*.061f,.029f,-.025f),new V(.122f,.026f,.028f),Brass);
            Plate(stop,"Bund",new V(s*.117f,.029f,-.002f),new V(.023f,.038f,.035f),Black);
        }
        Disc(stop,"Kopf",new V(0,-.036f,-.037f),.044f,.058f,Red);
        Score(t,new V(.019f,-.145f,-.353f),.079f,true);
        return t;
    }
    public static Transform Socket(){
        var t=Part(null,"Regleraufnahme · 04");
        Plate(t,"Gussplatte",new V(0,0,.118f),new V(1.097f,1.09f,.109f),Green,.064f);
        Disc(t,"Bohrung",new V(0,0,.043f),.444f,.056f,Black);
        Disc(t,"Buchse",new V(0,0,.029f),.483f,.083f,Brass,Q.identity,.423f);
        Disc(t,"Fassung",new V(0,0,.012f),.131f,.045f,Steel,Q.identity,.088f);
        Disc(t,"Lager",new V(0,0,.013f),.086f,.006f,Black);
        Plate(t,"Passnut",new V(0,.091f,-.013f),new V(.043f,.054f,.008f),Black);
        for(int i=0;i<20;i++){
            float a=i*18*Mathf.Deg2Rad;
            Plate(t,"Rastmarke",new V(.451f*Mathf.Sin(a),.451f*Mathf.Cos(a),-.014f),
                 new V(.013f,i%5==0?.045f:.023f,.005f),i==0?Red:Black,.002f,Q.Euler(0,0,-i*18));
        }
        foreach(int i in new[]{-1,1})foreach(int j in new[]{-1,1})Screw(t,.449f*i,.444f*j,.06f,.034f);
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
