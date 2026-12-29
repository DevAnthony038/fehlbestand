using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class Production19 {
    public static void Bezirk100()=>Pass29(()=>{
        var rack=game.fileRack;
        var room=game.gameObject.scene.GetRootGameObjects().Single(t=>t.name=="Registratur / 1944");
        var material=AssetDatabase.LoadAssetAtPath<Material>("Assets/R19/Materials/Werk.mat");
        if(!material||rack.Find("Bezirk73-Wagen")||rack.position!=V.zero)throw new InvalidDataException("Unexpected r13 base");
        Mesh Load(string name){
            string path="Assets/R19/Mesh/"+name+".asset";
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if(!mesh||AssetDatabase.GUIDToAssetPath(AssetDatabase.AssetPathToGUID(path))!=path)throw new InvalidDataException(path);
            return mesh;
        }
        Transform MeshAt(string name,Transform parent,V position){
            var t=new GameObject(name).transform;
            t.SetParent(parent,false);t.localPosition=position;t.gameObject.layer=parent.gameObject.layer;
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=Load(name);
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=material;
            return t;
        }
        var first=rack.GetChild(0);
        var numbers=rack.GetComponentsInChildren<TextMesh>().ToDictionary(t=>int.Parse(t.text));
        var hits=rack.GetComponentsInChildren<BoxCollider>();
        var old=rack.GetComponentsInChildren<MeshRenderer>().Where(m=>m.enabled&&!m.GetComponent<TextMesh>()).ToArray();
        var guides=room.GetComponentsInChildren<MeshRenderer>().Where(m=>m.enabled&&(m.name=="Eisen"||m.name=="Schwarz")&&m.bounds.center.y>-.59f&&Mathf.Abs(m.bounds.center.z-20.61f)<.2f).ToArray();
        if(old.Length!=110||numbers.Count!=15||hits.Length!=16||guides.Length!=6)
            throw new InvalidDataException($"archive base {old.Length} {numbers.Count} {hits.Length} {guides.Length}");
        foreach(var r in old.Concat(guides))r.enabled=false;
        var body=hits.Single(c=>c.bounds.size.x>1);
        body.size=V.Scale(body.size,new V(1.396f/body.bounds.size.x,2.394f/body.bounds.size.y,.47f/body.bounds.size.z));
        body.transform.position+=new V(14.96f,-1.8f,20.57f)-body.bounds.center;
        var frame=MeshAt("Bezirk73-Wagen",rack,new V(14.96f,-1.775f,20.56f));
        var rail=MeshAt("Bezirk73-Schiene",room.transform,V.zero);
        rail.SetPositionAndRotation(frame.position,Quaternion.identity);
        for(int i=-1;i<2;i+=2)MeshAt("Bezirk73-Rolle",frame,new V(.445f*i,1.316f,-.141f));
        for(int n=6;n<=20;n++){
            int j=(n-6)/3,k=(n-6)%3;
            var tray=MeshAt(n==13?"Bezirk73-Fach13":"Bezirk73-Fach",frame,new V((k-1)*.43f,(2-j)*.45f,-.210f));
            var number=numbers[n];number.text=n.ToString("00");
            number.transform.SetParent(tray,true);number.transform.localPosition=new V(0,.052f,-.0555f);
            if(n==13)hits.Single(c=>c.name=="File").transform.SetParent(tray,true);
        }
        if(rack.GetChild(0)!=first)throw new InvalidDataException("rack reference");
        foreach(var knife in game.knives26){
            var filter=knife.GetComponent<MeshFilter>();
            if(filter.sharedMesh.name!="Trenner26")throw new InvalidDataException("switch "+filter.sharedMesh.name);
            MeshAt("Schalt74-Welle",knife.parent,new V(0,1.170f,.911f));
            filter.sharedMesh=Load("Schalt74-Griff");
            knife.GetComponent<MeshRenderer>().sharedMaterial=material;
        }
        var rack75=new GameObject("Ausgabe 07-L").transform;
        rack75.position=new V(-10.018f,.791f,21.103f);
        MeshAt("Ausgabe75-Bett",rack75,V.zero);
        var tray75=MeshAt("Ausgabe75-Lade",rack75,V.zero);
        MeshAt("Ausgabe75-Schild",tray75,new V(-.158f,.049f,-.033f));
        MeshAt("Ausgabe75-Klinke",tray75,new V(-.184f,.069f,-.022f));
        Debug.Log("r13 15 drawers + 2 rollers, fixed rail. r14 4 grips + 4 fixed shafts.");
    });
}
