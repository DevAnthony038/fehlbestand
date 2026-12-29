using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using U=UnityEngine.Object;
using V=UnityEngine.Vector3;

public static partial class Production19 {
    const string scene26="Assets/Schicht26.unity";
    // Reproducible, non-destructive upgrade. No dependency on the pre-25 staging directory.
    public static void Schicht26(){
        var scene=EditorSceneManager.OpenScene(scenePath);
        game=U.FindAnyObjectByType<Survey>();
        groups=scene.GetRootGameObjects();
        inherited=U.FindObjectsByType<Renderer>(FindObjectsInactive.Include);
        Meshes("Models/Schicht26/mesh");
        foreach(var file in Directory.GetFiles(art+"Mesh","*.asset")){
            string k=Path.GetFileNameWithoutExtension(file);
            if(!meshes.ContainsKey(k))meshes[k]=Asset<Mesh>(file.Replace('\\','/'));
        }
        stock.Clear();
        foreach(var file in Directory.GetFiles(art+"Materials","*.mat"))
            stock[Path.GetFileNameWithoutExtension(file)]=Asset<Material>(file.Replace('\\','/'));
        for(int i=1;i<=4;i++){
            string key=i==1?"Altmetall26":"Opal26_"+i;
            var metal=Surface(key,0,"FFFFFF",wear:1.26f);metal.SetFloat("_Age26",i);EditorUtility.SetDirty(metal);
        }
        // Unpack only fixtures receiving new children/meshes. The original source prefab remains intact.
        foreach(var go in groups.Where(g=>g&&PrefabUtility.IsOutermostPrefabInstanceRoot(g))){
            if(go.name is "Schaltraum25" or "Waschraum24" or "Waeschekammer24" or "Wandguss25" or "Schleuse24" or "Sammelstelle24" or "Luftschutzleitung24")
                PrefabUtility.UnpackPrefabInstance(go,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);
        }
        Doors26();LightFittings26();Upper26();Utilities26();Ward26();Hands26();Library26();
        Shadows();
        Physics.SyncTransforms();
        if(game.drawers24.Length!=6||U.FindObjectsByType<Fluegel>().Any(f=>f.open||f.Busy))throw new Exception("FB26 initial state");
        EditorUtility.SetDirty(game);
        EditorSceneManager.MarkSceneDirty(scene);
        if(!EditorSceneManager.SaveScene(scene,scene26))throw new IOException("Schicht26 save failed");
        AssetDatabase.SaveAssets();
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(scene26,true),new EditorBuildSettingsScene(scenePath,false)};
        PlayerSettings.bundleVersion="26.0";
        Player();
    }
    static void Mesh26(Transform t,string id,string material="Werk"){
        t.GetComponent<MeshFilter>().sharedMesh=meshes[id];
        t.GetComponent<Renderer>().sharedMaterial=stock[material];
    }
    static Transform Aged26(Transform parent,string name,V p,float yaw=0)=>Model(parent,name,p,yaw,null,"Altmetall26");
    static Renderer[] Old26(string n)=>inherited.Where(r=>r&&r.enabled&&r.name==n&&r.gameObject.activeInHierarchy).ToArray();
    static void Doors26(){
        foreach(var f in U.FindObjectsByType<Fluegel>()){
            f.startsClosed=true;f.Restore(false);
            foreach(var r in f.GetComponentsInChildren<Renderer>()){
                if(!r.enabled)continue;
                if(r.name is "Bohlentuer" or "Stahltuer")Mesh26(r.transform,r.name=="Stahltuer"?"Gastuer26":"Nebentuer26","Altmetall26");
                if(r.GetComponent<TextMesh>()){
                    var p=r.transform.localPosition;r.transform.localPosition=P(Mathf.Sign(p.x)*.084f,1.125f,.68f);
                }
            }
            Mesh26(f.handle,"Druckgriff26","Altmetall26");
        }
        void Add(string name,int side,float z){
            bool reversed=name=="Verteilung";
            var t=Node(name+" / Tür",null,P(side*2.176f,0,z+(reversed?.729f:-.729f)));
            var h=t.gameObject.AddComponent<Fluegel>();h.reversed26=reversed;
            Aged26(t,"Gastuer26",V.zero);
            h.handle=Aged26(t,"Druckgriff26",P(0,1.12f,1.235f));
            Hit(t,"Türblatt",P(0,1.12f,.73f),P(.171f,2.214f,1.448f));
            Hit(t,"Türblatt",P(0,1.12f,1.125f),P(.363f,.081f,.288f));
            foreach(int s in new[]{-1,1})Sign(t,s==(reversed?side:-side)?name:"Hauptgang",P(s*.084f,1.125f,.68f),s>0?-90:90,.083f,.54f);
            h.startsClosed=true;h.Restore(false);
        }
        Add("Wache",-1,5);Add("Verteilung",1,19);
        foreach(var r in inherited.Where(r=>r&&r.enabled)){
            var p=r.bounds.center;
            if(r.name=="Spindtuer"&&p.x>5&&p.z<4)r.gameObject.SetActive(false);
            if(r.name=="Amtsguss25")Mesh26(r.transform,"Amtsguss26","Altmetall26");
            if(r.name=="Wartungsblatt"||r.name=="Wartungsfeld"||r.name=="Tor B"||r.name=="Tor A") {
                if(r.sharedMaterial==stock["Werk"])r.sharedMaterial=stock["Altmetall26"];
            }
            if(r.name=="Ausgang"||r.name=="Schild"&&p.z<.3f&&Mathf.Abs(p.x)<.1f)r.gameObject.SetActive(false);
            if(r.transform.root.name=="Fire main"&&p.y>.05f&&p.z<.35f&&Mathf.Abs(p.x)<1.1f)r.gameObject.SetActive(false);
            if(r.name=="Exit"&&r.transform.root.name=="Intake / corridor"){
                r.name="Stirnwand";r.sharedMaterial=stock["Kalk"];
            }
            if(r.name=="Kanzleituer25")r.gameObject.SetActive(false);
        }
        var filter=Aged26(null,"Frischluft26",P(0,0,.088f));
        Hit(filter,"Filterwand",P(0,1.35f,.131f),P(2.1f,2.22f,.275f));
        Sign(filter,"Zuluft   /   Filter I",P(0,.655f,.229f),180,.089f,.757f);
        var shutter=game.lockerDoor26=Aged26(null,"Spindklappe26",P(6.295f,1.43f,3.555f),-90);
        Sign(shutter,"Prüflampe",P(.299f,-.243f,.028f),180,.032f,.196f,"32291C");
        Hit(shutter,"Lampenfach",P(.306f,0,.014f),P(.61f,.864f,.065f));
        Hit(shutter,"Lampenfach",P(.533f,0,.065f),P(.09f,.224f,.069f));
    }
    static void LightFittings26(){
        int n=0;
        var lamps=inherited.Where(r=>r&&r.enabled&&r.gameObject.activeInHierarchy&&(r.name=="Schutzkorb"||r.name=="Schutzkorb23")).ToArray();
        foreach(var r in lamps){
            var p=r.bounds.center;
            foreach(var old in inherited.Where(a=>a&&a.enabled&&a!=r&&(a.name is "Amber" or "Milk" or "Iron")&&V.Distance(a.bounds.center,p)<.299f))old.enabled=false;
            bool upper=r.name=="Schutzkorb23";
            bool dome=(p.x<-7||Mathf.Abs(p.x)>2.1f&&p.y>1&&p.y<4&&p.z<18||p.z<11&&p.y<0||p.z>29&&Mathf.Abs(p.x-20.85f)>1);
            bool cold=p.z>10&&p.z<17&&p.y<0||p.z>17&&p.x>2&&p.y>0&&p.y<4||Mathf.Abs(p.x)<2&&(p.z>6&&p.z<10||p.z>18);
            string mat=dome?cold?"Opal26_4":"Opal26_3":cold?"Opal26_2":"Altmetall26";
            var t=r.transform;
            Mesh26(t,dome?"Glocke26":"Schiffsarmatur26",mat);
            t.localScale=V.one;
            if(!upper){
                float ceiling=p.y>0?3f:0;
                t.position=P(p.x,ceiling,p.z);
            }
            t.rotation=Quaternion.Euler(0,Mathf.Abs(p.x)<2.13f?90:0,0);
            t.name=dome?"Gitterglocke":"Schiffsarmatur";
            n++;
        }
        Debug.Log("FB26 lighting fixtures "+n);
    }
    static void Upper26(){
        var t=Old26("Karteikasten").Single(r=>r.bounds.center.y>5&&r.bounds.center.x>23).transform;
        // Set the file chest beside the viewer, with its feet on the desktop.
        t.localScale=V.one*.448f;t.localRotation=Quaternion.Euler(0,-2,0);
        t.localPosition=P(-.942f,.9f,.518f);
        var rend=t.GetComponent<Renderer>();var viewer=t.parent.Find("Pauskasten23");
        t.position+=V.up*(t.parent.position.y+.9f-rend.bounds.min.y);
        if(rend.bounds.max.x+.015f>viewer.GetComponent<Renderer>().bounds.min.x)throw new Exception("Desk overlap");
        Debug.Log("FB26 desk gap "+(viewer.GetComponent<Renderer>().bounds.min.x-rend.bounds.max.x));
        // Bridge the 95 mm space between the edge of the landing and the first stair.
        Box(null,"Estrich",P(21.57f,4.957f,40.978f),P(1.528f,.146f,.218f),"Podest");
        Box(null,"Eisen",P(21.57f,5.033f,40.96f),P(1.427f,.01f,.142f));
        foreach(var dx in new[]{-.551f,0,.551f})Box(null,"Stahl",P(21.57f+dx,5.039f,40.96f),P(.022f,.005f,.023f));
        foreach(int s in new[]{-1,1}){
            // The sealing rebate is behind the moving leaf. Keep the rear corner clear of
            // the central post at the first 8 degrees, not just at the end of travel.
            var leaf=s<0?game.false22:game.exit22;
            leaf.localScale=P(.971f,1,1);
            leaf.localPosition=P(.708f*s,0,-.024f);
            var hit=leaf.GetComponentInChildren<BoxCollider>();
            hit.transform.localPosition=P(0,1.124f,-.0235f);hit.center=V.zero;hit.size=P(1.33f,2.22f,.161f);
            foreach(float edge in new[]{.055f,1.362f})
                Box(leaf.parent,"Schwarz",P(edge*s,1.127f,.058f),P(.044f,2.223f,.041f));
            var h=s<0?game.falseHandle24:game.exitHandle24;
            Hit(h,s<0?"TorA22":"TorB22",P(-.12f,0,-.108f),P(.307f,.079f,.139f));
            foreach(float y in new[]{.297f,1.117f,1.971f})
                Aged26(game.exit22.parent,"Torangel26",P(s*1.308f,y,-.147f));
        }
        var drawer=game.drawers24[4];
        foreach(var type in drawer.GetComponentsInChildren<TextMesh>())if(type.text=="Stückzahl")type.gameObject.SetActive(false);
        var lockBody=game.lock26=Aged26(drawer,"Sperrwerk26",P(0,.06f,-.052f));
        Sign(lockBody,"Stückzahl",P(0,.054f,-.108f),0,.0175f,.113f);
        Sign(lockBody,"Nr. 17    •    1943",P(0,-.055f,-.108f),0,.0096f,.103f,"CBBA8F");
        game.keys26=new Transform[2];
        foreach(var s in new[]{-1,1}){
            var key=game.keys26[s==1?1:0]=Aged26(lockBody,"Druecker26",P(s*.137f,0,0));
            Sign(key,s==1?"+":"−",P(0,0,-.118f),0,.042f,.052f,"3A2D1A");
        }
        foreach(float s in new[]{-1f,1f}){
            Box(lockBody,"Schwarz",P(0,.026f*s,-.104f),P(.126f,.015f,.005f));
            Box(lockBody,"Messing",P(0,.019f*s,-.1075f),P(.128f,.002f,.002f));
        }
        game.wheels26=new Transform[2];
        for(int j=0;j<2;j++){
            var drum=game.wheels26[j]=Model(lockBody,"Rolle26",P(j==0?-.03f:.03f,0,-.049f));
            for(int i=0;i<10;i++){
                var q=Quaternion.Euler(36*i,0,0);
                Sign(drum,i.ToString(),q*P(0,0,-.05145f),0,.026f,.036f,"221F19").localRotation=q;
            }
        }
    }
    static partial void Utilities26();
    static partial void Ward26();
    static partial void Hands26();
    static partial void Library26();
}
