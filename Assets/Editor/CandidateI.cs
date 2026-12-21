using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;
public static class CandidateI {
 [MenuItem("FEHLBESTAND/Build L")] public static void Build(){
  string dest="../Windows-R18-L/FEHLBESTAND.exe";
  if(File.Exists(dest))throw new IOException("Existing build");
  var scene=EditorSceneManager.OpenScene("Assets/Dispatch18.unity");
  var game=Object.FindAnyObjectByType<Survey>();
  var plug=game.plugH;
  plug.name="Stecker";
  plug.gameObject.SetActive(true);
  plug.position=new Vector3(19,-1.99f,16.09f);
  plug.gameObject.AddComponent<BoxCollider>().size=new Vector3(.26f,.17f,.22f);
  foreach(string id in new[]{"Blackout","Coal","Words","Luftschutz"}){
   string path="Assets/H/"+id+".jpg";
   var imp=(TextureImporter)AssetImporter.GetAtPath(path);
   imp.GetSourceTextureWidthAndHeight(out int w,out int h);
   imp.npotScale=TextureImporterNPOTScale.None;
   imp.SaveAndReimport();
   var t=GameObject.Find(id).transform;
   var f=t.GetComponent<MeshFilter>();
   var mesh=Object.Instantiate(f.sharedMesh);
   float scale=mesh.bounds.size.y*w/h/mesh.bounds.size.x;
   var v=mesh.vertices;
   for(int i=0;i<v.Length;i++)v[i].x*=scale;
   mesh.vertices=v;mesh.RecalculateBounds();mesh.RecalculateNormals();
   foreach(Transform pin in t){var p=pin.localPosition;p.x=Mathf.Sign(p.x)*(mesh.bounds.extents.x-.021f);pin.localPosition=p;}
   AssetDatabase.CreateAsset(mesh,"Assets/H/"+id+"I.asset");f.sharedMesh=mesh;
   Debug.Log(id+" source "+w+"x"+h+" mesh "+mesh.bounds.size.x/mesh.bounds.size.y);
  }
  Construct.InstallI(game);var rows=new List<string>{"Root\tObject\tMesh\tMaterial\tPosition"};
  foreach(var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include)){
   var mf=r.GetComponent<MeshFilter>();
   rows.Add($"{r.transform.root.name}\t{r.name}\t{(mf?AssetDatabase.GetAssetPath(mf.sharedMesh):"")}\t{AssetDatabase.GetAssetPath(r.sharedMaterial)}\t{r.transform.position}");
  }
  File.WriteAllLines("../../work/I/renderers.tsv",rows);
  string pathI="Assets/DispatchL.unity";
  if(!EditorSceneManager.SaveScene(scene,pathI))throw new IOException();
  if(BuildPipeline.BuildPlayer(new[]{pathI},dest,BuildTarget.StandaloneWindows64,BuildOptions.None).summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new IOException();
 }
}

