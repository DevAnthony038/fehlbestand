using UnityEngine;
using UnityEditor;
using System.IO;
public static partial class Construct {
 public static void InstallI(Survey survey){
  game=survey;
  foreach(var p in Directory.GetFiles("Assets","*.mat"))mats[Path.GetFileNameWithoutExtension(p)]=AssetDatabase.LoadAssetAtPath<Material>(p);
  var heat=GameObject.Find("Heizung").transform;
  heat.localScale=new Vector3(1.31f,3,.54f);
  Group("Transportliste");
  B("Paper",18.1f,-1.45f,6.04f,.6f,.76f,.025f,true,"Schein");
  Label("KRANKENSCHEIN",18.1f,-1.32f,6.058f,180,.061f,"612F24",.54f);
  Label("Station U 1",18.1f,-1.52f,6.058f,180,.052f,"392C24");
  B("Iron",20,-1.45f,6.12f,.78f,.72f,.24f);
  Label("ABTRANSPORT",20,-1.25f,6.245f,180,.061f);
  for(int i=0;i<4;i++){
   float x=20.25f-i*.17f;
   game.tagsI[i]=B("Bronze",x,-1.48f,6.27f,.105f,.16f,.053f,true,"Trage"+i);
   Label("ABCD"[i].ToString(),x,-1.48f,6.301f,180,.075f);
  }
  game.patrol=Group("Nachtwache");
  game.patrol.gameObject.SetActive(false);
  Group("Rohrdurchführungen");
  Mesh ReadMesh(string id){
  using var reader=new BinaryReader(File.OpenRead("../../work/I/"+id+".bin"));
  int n=reader.ReadInt32(),k=reader.ReadInt32();
  var v=new Vector3[n];var normals=new Vector3[n];var uv=new Vector2[n];var colors=new Color32[n];var indices=new int[k];
  Vector3 Read()=>new Vector3(reader.ReadSingle(),reader.ReadSingle(),reader.ReadSingle());
  for(int i=0;i<n;i++){
   v[i]=Read();normals[i]=Read();uv[i]=new Vector2(reader.ReadSingle(),reader.ReadSingle());
   colors[i]=new Color32(reader.ReadByte(),reader.ReadByte(),reader.ReadByte(),reader.ReadByte());
  }
  for(int i=0;i<k;i++)indices[i]=reader.ReadInt32();
  var mesh=new Mesh{name=id,vertices=v,normals=normals,uv=uv,colors32=colors,triangles=indices};
  AssetDatabase.CreateAsset(mesh,"Assets/H/"+id+".asset");
  return mesh;
  }
  var casting=GameObject.Find("Casting").transform;
  casting.localScale=new Vector3(2.31f,1.19f,.22f);
  var bird=GameObject.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include);
  foreach(var mf in bird)if(mf.name=="1943 / damaged wall casting")mf.sharedMesh=ReadMesh("Adler");
  var body=ReadMesh("Wache");var arm=ReadMesh("Arm");var leg=ReadMesh("Schritt");
  Transform Limb(Mesh model,float x,float y){
   var o=new GameObject(model.name);o.transform.SetParent(game.patrol,false);
   o.transform.localPosition=new Vector3(x,y,0);
   o.AddComponent<MeshFilter>().sharedMesh=model;
   o.AddComponent<MeshRenderer>().sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/G/Werk.mat");
   return o.transform;
  }
  Limb(body,0,0).localScale=new Vector3(1,1,.71f);
  game.limbs=new Transform[]{Limb(leg,-.097f,.851f),Limb(leg,.097f,.851f),Limb(arm,-.211f,1.402f),Limb(arm,.211f,1.402f)};
  var socket=ReadMesh("Rosette");
  Transform Held(Mesh m){
   var o=new GameObject(m.name);o.transform.SetParent(game.cam.transform,false);
   o.AddComponent<MeshFilter>().sharedMesh=m;
   o.AddComponent<MeshRenderer>().sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/G/Werk.mat");
   o.SetActive(false);return o.transform;
  }
  var hand=ReadMesh("Handschuh");
  game.glove=Held(hand);game.support=Held(ReadMesh("Stuetzhand"));game.otherHand=Held(game.support.GetComponent<MeshFilter>().sharedMesh);game.otherHand.localScale=new Vector3(-1,1,1);
  game.torchBody=Held(ReadMesh("Stablampe"));
  for(int i=0;i<3;i++){
   var o=new GameObject("Bodenrosette");o.transform.SetParent(root);o.transform.position=P(20.52f+i*.49f,-3,6.42f);
   o.AddComponent<MeshFilter>().sharedMesh=socket;
   o.AddComponent<MeshRenderer>().sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/G/Werk.mat");
  }
  EditorUtility.SetDirty(game);
 }
}
