using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using U=UnityEngine.Object;
using V=UnityEngine.Vector3;

public static partial class Production19 {
    static void Pass29(Action edit) {
        Destination();
        var scene=EditorSceneManager.OpenScene(scene26);
        game=U.FindAnyObjectByType<Survey>();
        groups=scene.GetRootGameObjects();
        inherited=U.FindObjectsByType<Renderer>(FindObjectsInactive.Include);
        stock.Clear(); meshes.Clear();
        foreach(var p in Directory.GetFiles(art+"Materials","*.mat"))
            stock.Add(Path.GetFileNameWithoutExtension(p),Asset<Material>(p.Replace('\\','/')));
        foreach(var p in Directory.GetFiles(art+"Mesh","*.asset"))
            meshes.Add(Path.GetFileNameWithoutExtension(p),Asset<Mesh>(p.Replace('\\','/')));
        edit();
        EditorUtility.SetDirty(game);
        Physics.SyncTransforms();
        if(!EditorSceneManager.SaveScene(scene,scene26))throw new IOException("Scene not saved");
        AssetDatabase.SaveAssets();
        Player();
    }

    public static void Books29()=>Pass29(()=>{
        if(game.bails26.Length!=0)throw new InvalidOperationException("Books already installed");
        // Keep the original registry book as the common binding and page template.
        var counter=Root("Wachstube24").Find("Annahme24/Kontobuch");
        counter.gameObject.SetActive(false);
        foreach(var r in inherited){
            if(!r||!r.gameObject.activeInHierarchy)continue;
            var p=r.bounds.center;
            if(r.transform.IsChildOf(game.shelfH)&&r.name=="decorative_book_set_01"&&p.y>-1.95f&&p.y< -1.37f)
                r.gameObject.SetActive(false);
            if((r.name=="Buch_green"||r.name=="Buch_navy"||r.transform.root.name=="Day sheet"||r.transform.root.name=="Carbon copies")&&
               p.y> -2.13f&&p.y< -1.85f&&((Mathf.Abs(p.x-13.18f)<.275f&&Mathf.Abs(p.z-23.07f)<.37f)||
                                        (Mathf.Abs(p.x-21.12f)<.275f&&Mathf.Abs(p.z-23.75f)<.37f)))
                r.gameObject.SetActive(false);
        }
        foreach(var c in U.FindObjectsByType<BoxCollider>(FindObjectsInactive.Exclude)){
            if((c.name=="Tag"||c.name=="Carbon")&&c.bounds.center.y< -1.9f)c.enabled=false;
        }
        DeskBook29("Record","Wachbuch","Wache 01",P(-5.635f,.842f,5.04f),-95,1.19f,
          "Nacht zum 21. April|18.00   Bau 17|Öffentlicher|Luftschutzraum|Keine Belegung.||22.00   Raum 13|Gefangene nur auf|gesonderter Liste.",
          "Dienstschluss|04.15   Letzter|Transport abgefertigt.|Wache abgezogen.||04.20   Haupteingang|versiegelt.||Dienstbuch vernichten.");
        DeskBook29("Tag","Registratur","Raum 13",P(13.18f,-2.1208f,23.07f),-90,1.29f,
          "Nachtwache|20. April 1945||Bett 7|Ohne Marke.|Verband gewechselt.||Tür bleibt von außen|verschlossen.",
          "Vermerk|Schlüssel für die|Behandlung in der|Wache holen.||Kein Eintrag ins|Belegungsbuch.|Zweite Liste bei|der Nachtwache.");
        DeskBook29("Carbon","Luftwache","Nachtschicht",P(21.12f,-2.1208f,23.75f),90,1.29f,
          "Durchschlag|21. April   04.05 Uhr||Gefangene aus|Raum 13 zur|Lastenbühne gebracht.|Bett 7 ohne Marke.||Original vernichten.",
          "Prüfung R 17|Zuluft   Fünf Zweige,|zwei gesperrt.|Nur offene einstellen.|Reserve   Je gesperrtem|Zweig eine Stellung.|Prüfbügel ziehen.|Kupplung, Motor,|dann Bremse lösen.");

        var ring=RingMesh29();
        game.bails26=new Transform[3];
        for(int i=0;i<3;i++){
            var pin=game.bookPins19[i];
            Box(pin,"Messing",P(0,.129f,.004f),P(.057f,.026f,.006f));
            foreach(var sign in new[]{-1,1})Box(pin,"Eisen",P(sign*.014f,.129f,.009f),P(.006f,.015f,.013f));
            Box(pin,"Messing",P(0,.129f,.012f),P(.046f,.006f,.006f));
            var bail=game.bails26[i]=Node("Zugring",pin,P(0,.129f,.012f));
            bail.gameObject.AddComponent<MeshFilter>().sharedMesh=ring;
            bail.gameObject.AddComponent<MeshRenderer>().sharedMaterial=stock["Messing"];
        }
        Debug.Log("FB29 installed three ring pivots and three bound desk books");
    });

    static void DeskBook29(string id,string title,string room,V pos,float yaw,float scale,string first,string last) {
        var root=U.Instantiate(game.ledger26,V.zero,Quaternion.identity);
        root.name=title+"  ·  "+room;
        root.localScale=V.one;
        var hit=root.GetComponentInChildren<BoxCollider>();
        hit.name=id;
        hit.center=P(.082f,0,0);
        hit.size=P(.306f,.093f,.351f);
        var book=hit.gameObject.AddComponent<Lesebuch29>();
        var cover=book.cover=root.Find(game.ledgerCover26.name);
        var sheet=book.leaf=root.Find(game.ledgerLeaf26.name);
        foreach(var old in root.GetComponentsInChildren<TextMesh>())U.DestroyImmediate(old.gameObject);
        const string ink="27211B",red="77271C";
        Printed(cover,title,P(.128f,.00537f,.051f),.022f,.12f,ink,true);
        Printed(cover,room,P(.128f,.00537f,.021f),.012f,.112f,red);
        Printed(cover,"BAU 17     ·     1945",P(.128f,.00398f,-.076f),.012f,.116f,"D4BC7A");
        Printed(cover.Find("Innentasche"),room,P(-.12f,.005f,.063f),.016f,.148f,red);
        Printed(sheet,title,P(.111f,.00092f,.063f),.022f,.158f,ink,true);
        Printed(sheet,"April 1945",P(.111f,.00092f,.006f),.015f,.145f,red);
        void Leaf(bool left,string text){
            var page=left?sheet.Find("Rückseite"):root;
            var parts=text.Split('|');
            for(int i=0;i<parts.Length;i++){
                if(parts[i].Length==0)continue;
                Printed(page,parts[i],P(left?-.116f:.123f,left?.00098f:.04068f,i==0?.121f:.104f-i*.024f),
                        i==0?.022f:.0148f,left?.177f:.178f,i==0||i==8?red:ink,i==0);
            }
            Printed(page,left?room:"BAU 17",P(left?-.116f:.123f,left?.00098f:.04068f,-.136f),.011f,.14f,ink);
        }
        Leaf(true,first);Leaf(false,last);
        root.localScale=V.one*scale;
        root.SetPositionAndRotation(pos,Quaternion.Euler(0,yaw,0));
    }

    static Mesh RingMesh29(){
        const string file=art+"Mesh/Buchzug29.asset";
        if(File.Exists(file))return Asset<Mesh>(file);
        const int major=36,minor=10;
        var v=new V[major*minor];var uv=new Vector2[v.Length];var tris=new int[v.Length*6];
        for(int i=0;i<major;i++)for(int j=0;j<minor;j++){
            var a=2*Mathf.PI*i/major;var b=2*Mathf.PI*j/minor;
            float radius=.025f+.004f*Mathf.Cos(b);
            int k=i*minor+j;
            v[k]=P(radius*Mathf.Cos(a),radius*Mathf.Sin(a)-.026f,.004f*Mathf.Sin(b));
            uv[k]=new Vector2((float)i/major,(float)j/minor);
            int next=((i+1)%major)*minor+j;int across=i*minor+(j+1)%minor;
            tris[6*k]=k;tris[6*k+1]=next;tris[6*k+2]=across;
            tris[6*k+3]=across;tris[6*k+4]=next;tris[6*k+5]=((i+1)%major)*minor+(j+1)%minor;
        }
        var ring=new Mesh{name="Buchzug29",vertices=v,uv=uv,triangles=tris};
        ring.RecalculateNormals();ring.RecalculateBounds();
        AssetDatabase.CreateAsset(ring,file);
        return ring;
    }
}
