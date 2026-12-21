using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using U=UnityEngine.Object;
using V=UnityEngine.Vector3;

public static partial class Production19 {
    static Survey game;
    const string art="Assets/R19/";
    static readonly Dictionary<string,Material> stock=new();
    static readonly Dictionary<string,Mesh> meshes=new();
    static Renderer[] inherited;
    static GameObject[] groups;
    static V P(float x,float y,float z)=>new V(x,y,z);
    static T Asset<T>(string path) where T:U {
        var a=AssetDatabase.LoadAssetAtPath<T>(path);
        if(!a)throw new FileNotFoundException(path);
        return a;
    }
    static void Meshes(string source=null){
        meshes.Clear();
        foreach(string path in Directory.GetFiles(source??(work+"/source/mesh"),"*.bin").OrderBy(p=>p)){
            var id=Path.GetFileNameWithoutExtension(path);
            using var stream=new BinaryReader(File.OpenRead(path));
            int n=stream.ReadInt32(),m=stream.ReadInt32();
            if(n<3||m<3||m%3!=0||8L+n*44L+m*4L!=stream.BaseStream.Length)throw new InvalidDataException(id);
            var positions=new V[n];var normals=new V[n];var uv=new Vector2[n];var data=new Vector2[n];var colors=new Color32[n];var indices=new int[m];
            float F()=>stream.ReadSingle();
            for(int j=0;j<n;j++){
                positions[j]=P(F(),F(),F());normals[j]=P(F(),F(),F());
                uv[j]=new Vector2(F(),F());data[j]=new Vector2(F(),F());
                // The old pillow used one occlusion sample per bent quad, leaving black squares on the covering.
                if(id=="Kissen")data[j].y=1;
                colors[j]=new Color32(stream.ReadByte(),stream.ReadByte(),stream.ReadByte(),stream.ReadByte());
            }
            for(int j=0;j<m;j++)indices[j]=stream.ReadInt32();
            for(int j=0;j<m;j+=3){
                int a=indices[j],b=indices[j+1],c=indices[j+2];
                if(V.Dot(V.Cross(positions[b]-positions[a],positions[c]-positions[a]),normals[a])<=0)throw new InvalidDataException("Winding "+id+" triangle "+j/3);
            }
            string assetPath=art+"Mesh/"+(id=="Kissen"?"Kissen24":id)+".asset";
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(assetPath);
            if(!mesh){mesh=new Mesh{name=id};AssetDatabase.CreateAsset(mesh,assetPath);}
            mesh.Clear();mesh.indexFormat=n>=65535?UnityEngine.Rendering.IndexFormat.UInt32:UnityEngine.Rendering.IndexFormat.UInt16;
            mesh.vertices=positions;mesh.normals=normals;mesh.uv=uv;mesh.uv2=data;mesh.colors32=colors;mesh.triangles=indices;
            mesh.RecalculateBounds();EditorUtility.SetDirty(mesh);meshes.Add(id,mesh);
        }
    }
    static Material Surface(string name,int mode,string rgb,string wall="Concrete032",float wear=1){
        string path=art+"Materials/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){m=new Material(Asset<Shader>(art+"Werkstoff.shader"));AssetDatabase.CreateAsset(m,path);}
        m.SetFloat("_Mode",mode);m.SetFloat("_WearScale",wear);
        ColorUtility.TryParseHtmlString("#"+rgb,out var color);m.SetColor("_Color",color);
        void Map(string slot,string tex){m.SetTexture("_"+slot,Asset<Texture2D>(art+"Textures/"+tex+".jpg"));}
        Map("Wood","Wood049_Color");Map("WoodR","Wood049_Roughness");Map("Plank","Wood035_Color");
        Map("Metal","Metal009_Color");Map("MetalR","Metal009_Roughness");Map("Paint","PaintedMetal006_Color");
        Map("Cloth","Fabric030_Color");Map("Wall",wall+"_Color");Map("WallN",wall+"_NormalGL");Map("WallR",wall+"_Roughness");Map("Plaster","Plaster001_Color");
        stock[name]=m;EditorUtility.SetDirty(m);return m;
    }
    static void Materials(){
        stock.Clear();
        foreach(var path in Directory.GetFiles(art+"Textures","*.jpg")){
            var imp=(TextureImporter)AssetImporter.GetAtPath(path.Replace('\\','/'));
            bool color=path.EndsWith("_Color.jpg");
            if(imp.sRGBTexture==color&&imp.anisoLevel==6)continue;
            imp.sRGBTexture=color;imp.anisoLevel=6;imp.wrapMode=TextureWrapMode.Repeat;imp.mipmapEnabled=true;imp.SaveAndReimport();
        }
        Surface("Werk",0,"FFFFFF");
        Surface("Kalk",1,"59685B");Surface("Grau",1,"6C7775");Surface("Ocker",1,"8D7555");Surface("Blau",1,"526A73");
        Surface("Estrich",2,"EBE6DE","Concrete028");Surface("Decke",3,"BFC2B5");Surface("Putz",4,"D2C7AC");
        Surface("Nuss",5,"795132");Surface("Brett",5,"976942");Surface("Hartholz",5,"503324");
        Surface("Feld",6,"475F52");Surface("Kasten",6,"314940");Surface("Rot",6,"993927");Surface("Beige",6,"C8BFA2");Surface("Marine",6,"314550");
        Surface("Eisen",7,"43494A");Surface("Stahl",7,"757871");Surface("Schwarz",7,"292F2E");
        Surface("Messing",8,"AC864B");Surface("Karton",9,"CEB888");Surface("Papier",9,"DBCCA2");Surface("Stoff",10,"94937E");
        Surface("Fuge",11,"171916");Surface("Porzellan",12,"E1D9BD");Surface("Leder",13,"68372D");Surface("Licht",14,"FFE6A5");
        foreach(var path in Directory.GetFiles("Assets","*.mat"))stock.TryAdd(Path.GetFileNameWithoutExtension(path),Asset<Material>(path.Replace('\\','/')));
    }
    static Transform Node(string name,Transform parent,V pos,float yaw=0){
        var t=new GameObject(name).transform;
        t.SetParent(parent,false);t.localPosition=pos;t.localRotation=Quaternion.Euler(0,yaw,0);
        return t;
    }
    static Transform Model(Transform parent,string name,V p,float yaw=0,string id=null,string material="Werk"){
        var t=Node(id??name,parent,p,yaw);
        t.gameObject.AddComponent<MeshFilter>().sharedMesh=meshes[name];
        t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=stock[material];
        return t;
    }
    static Transform Box(Transform parent,string mat,V center,V size,string hit=null,float yaw=0){
        var o=GameObject.CreatePrimitive(PrimitiveType.Cube);
        o.name=hit??mat;
        var t=o.transform;t.SetParent(parent,false);t.localPosition=center;t.localScale=size;t.localRotation=Quaternion.Euler(0,yaw,0);
        var r=o.GetComponent<MeshRenderer>();
        if(mat==null)U.DestroyImmediate(r);
        else r.sharedMaterial=stock[mat];
        if(hit==null)U.DestroyImmediate(o.GetComponent<BoxCollider>());
        return t;
    }
    static Transform Hit(Transform parent,string name,V p,V size){
        var node=Node(name,parent,p);node.gameObject.AddComponent<BoxCollider>().size=size;return node;
    }
    static Transform Sign(Transform parent,string text,V p,float yaw,float scale,float width,string hex="E9DCB8"){
        var t=Node("Schrift · "+text.Replace("\n"," "),parent,p,yaw);
        var m=t.gameObject.AddComponent<TextMesh>();
        m.text=text;m.font=game.printFace;m.fontSize=84;m.anchor=TextAnchor.MiddleCenter;m.alignment=TextAlignment.Center;
        m.characterSize=scale/6;m.lineSpacing=.93f;
        var r=m.GetComponent<MeshRenderer>();r.sharedMaterial=game.stencil;
        if(!ColorUtility.TryParseHtmlString("#"+hex,out var c))throw new Exception(hex);m.color=c;
        if(width>0)m.characterSize*=Mathf.Min(1,width/Mathf.Max(.001f,Mathf.Max(r.bounds.size.x,r.bounds.size.z)));
        return t;
    }
    static Transform Root(string name)=>groups.Single(g=>g.name==name).transform;
    static void Finish(Transform t,string material){t.GetComponent<Renderer>().sharedMaterial=stock[material];}
    static void Hide(Renderer r){r.enabled=false;if(r is MeshRenderer && r.GetComponent<TextMesh>())r.gameObject.SetActive(false);}
    static void Trim(Transform root,Func<Renderer,V,bool> criteria){
        foreach(var r in inherited)if(r&&r.enabled&&r.transform.IsChildOf(root)&&criteria(r,r.transform.position))Hide(r);
    }
    static void LineBox(Transform root,string mat,V a,V b,float w,float h){
        var t=Box(root,mat,(a+b)*.5f,P(w,h,V.Distance(a,b)));t.localRotation=Quaternion.LookRotation(b-a);
    }
    static void Department(){
        var room=Root("Meldestelle");
        Trim(room,(r,p)=>p.x>12.85f&&p.x<16.45f&&p.z>=11.375f&&p.z<13.36f&&r.name!="Concrete028"&&p.y<-.65f);
        foreach(var r in inherited.Where(r=>r&&r.transform.IsChildOf(room))){
            if(r.name=="Plank"||r.name=="Concrete032"||r.name=="Slag"&&r.transform.position.y<0)Finish(r.transform,"Kalk");
            if(r.name=="Slag"&&r.transform.position.y>0)Finish(r.transform,"Decke");
            if(r.name=="Concrete028")Finish(r.transform,"Estrich");
        }
        var root=Node("Meldepult 19",null,P(14.77f,-3,12.07f));
        WallDesk25(root,room,.718f);OnDesk(root);
        Model(root,"Gelenkleuchte",P(1.015f,.959f,-.046f));
        Model(root,"Postkorb",P(-.977f,.959f,.131f));
        Model(root,"Lehnstuhl",P(-1.39f,0,.91f),137);
        Model(root,"Anschlagtafel",P(0,1.66f,-.694f));
        Model(root,"Dienstverteiler",P(0,.959f,.24f));
        Sign(root,"W A C H A B L Ö S U N G    ·    U  1",P(0,2.119f,-.63f),180,.068f,1.48f);
        for(int i=0;i<2;i++){
            float x=i==0?-.53f:.53f;
            Sign(root,i==0?"Dienstplan":"Laufzettel",P(x,1.754f,-.635f),180,.081f,.565f,"332719");
            Sign(root,"18. April 1945",P(x,1.648f,-.635f),180,.041f,.48f,"693224");
            for(int j=0;j<3;j++)
                Sign(root,i==0?new[]{"Dietz    /    Kesselhaus","Roth     /    Lazarett","Rehm    /    Nordtor"}[j]:new[]{"22.10     Kessel besetzt","22.15     Tor besetzt","22.20     gestrichen"}[j],P(x,1.495f-.059f*j,-.635f),180,.025f,.49f,"403429");
            Sign(root,i==0?"Nachtschicht":"gez. Merten",P(x,1.256f,-.635f),180,.032f,.486f,"7D3025");
        }
        game.posts19=new Transform[3];
        for(int i=0;i<3;i++){
            float x=(i-1)*.54f;
            game.posts19[i]=Model(root,"Zuggriff",P(x,1.057f,.438f));
            Sign(root,new[]{"Küche","Lazarett","Wache"}[i],P(x,1.16f,.445f),180,.049f,.264f,"392818");
        }
        // Keep the new false back behind all files and in front of the offset jamb.
        var shelf=game.shelfH;
        Trim(shelf,(r,p)=>true);
        var backing=shelf.Find("PaintedMetal006");
        backing.position=P(16.838f,-1.726f,14.15f);
        backing.localScale=P(.038f,2.526f,1.827f);
        Model(shelf,"Schieberegal",P(16.56f,-3,14.15f),-90);
        for(int i=0;i<6;i++){
            if(i==3)continue;
            float y=-3+.126f+.385f*i;
            for(int j=0;j<4;j++){
                float z=13.535f+.412f*j;
                if((i*3+j)%7==0||i==4&&j==2){
                    if(i==1||i==3||i==4){
                        Model(shelf,"Buendel",P(16.53f,y,z),-90+(i%2==1?-4:7));
                        Model(shelf,"Umschlag",P(16.531f,y+.132f,z),-95);
                    }else if(i==0)Model(shelf,"Umschlag",P(16.43f,y,z),-75);
                    continue;
                }
                if((j+2*i)%4==2){
                    for(int k=0;k<5;k++)Model(shelf,"Mappe"+((i+j+k)%4),P(16.452f,y,z+(k-2)*.078f),-90);
                }else{
                    Model(shelf,"Archivkarton",P(16.54f+((i*3+j)%4-2)*.018f,y,z),-90);
                    Sign(shelf,"U "+(1+i/3)+"   /   "+(4*i+j+1).ToString("00"),P(16.328f+((i*3+j)%4-2)*.018f,y+.165f,z),90,.027f,.156f,"3F3027");
                }
            }
        }
        var frame=Node("Blendrahmen U 1",null,P(17,-3,14.15f),-90);
        for(int i=-1;i<=1;i+=2){
            Box(frame,"Hartholz",P(.828f*i,1.166f,0),P(.105f,2.332f,.239f));
            Box(frame,"Fuge",P(.793f*i,1.16f,.127f),P(.073f,2.32f,.014f));
            Box(frame,"Nuss",P(.8f*i,1.14f,-.128f),P(.092f,2.28f,.032f));
        }
        Box(frame,"Hartholz",P(0,2.299f,0),P(1.8f,.113f,.233f));
        Box(frame,"Fuge",P(0,2.286f,.127f),P(1.66f,.075f,.014f));
        AtShelf(shelf);
        // Hinges, gap strip and an offset return wall behind the mobile chest.
        var partitions=Root("Fernsprechstelle");
        foreach(Transform t in partitions){
            if(t.name=="Plank"&&t.position.z<12){
                bool left=t.position.x<19;
                t.position=P(left?17.77f:20.995f,-1.5f,11.25f);t.localScale=P(left?1.54f:2.05f,3,.2f);
                Finish(t,"Nuss");
            }
            if(t.name=="Iron"&&Mathf.Abs(t.position.z-11.25f)<.01f)t.position=P(19.26f,-.36f,11.25f);
        }
        foreach(Transform t in game.drawerH){
            t.position+=V.left*.29f;
            if(t.name=="Plank"){
                t.localScale=P(1.78f,2.583f,.067f);
                t.position=P(19.26f,-1.7085f,11.403f);
                Finish(t,"Hartholz");
            }
        }
        var arch=Node("Falsche Wand Süd",null,P(19.26f,-3,11.25f));
        for(int s=-1;s<=1;s+=2){
            Box(arch,"Schwarz",P(s*.752f,1.153f,0),P(.104f,2.305f,.217f));
            Box(arch,"Fuge",P(s*.763f,1.169f,.11f),P(.123f,2.339f,.017f));
        }
        Box(arch,"Schwarz",P(0,2.313f,0),P(1.635f,.115f,.216f));
        for(int row=0;row<3;row++){
            float y=-1.85f+row*.402f;
            Box(game.drawerH,"Nuss",P(19.26f,y,11.614f),P(1.667f,.044f,.397f));
            for(int j=0;j<4;j++){
                if(row==2&&j==0)continue;
                float x=18.674f+.39f*j;
                if((row+j)%3==0){
                    for(int n=0;n<4;n++)Model(game.drawerH,"Mappe"+((n+j)%4),P(x+(n-1.5f)*.078f,y+.022f,11.652f));
                }else{
                    Model(game.drawerH,"Archivkarton",P(x,y+.022f,11.697f)).localScale=P(.91f,1,.85f);
                    Sign(game.drawerH,"L   /   "+(12-row*4-j).ToString("00"),P(x,y+.186f,11.877f),180,.035f,.142f,"36261B");
                }
            }
        }
    }
    static partial void Install(){
        game=U.FindAnyObjectByType<Survey>();
        groups=game.gameObject.scene.GetRootGameObjects();
        inherited=U.FindObjectsByType<Renderer>(FindObjectsInactive.Include);
        Meshes();Materials();Traces();
        Department();
        Frontispiece();Model(null,"Kanzleituer25",P(46.202f,0,5.5f));Ironwork();TestStation();People();Additional();Rooms24();Drawing24();Flucht22();Elevator25();Spind25();Feeder25();Casting25();Shadows();
        EditorUtility.SetDirty(game);
    }
    static partial void Additional();
}
