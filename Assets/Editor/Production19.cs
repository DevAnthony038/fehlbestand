using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using U=UnityEngine.Object;

public static partial class Production19 {
    const string baseline="Assets/DispatchL.unity";
    const string scenePath="Assets/Nachtschicht24.unity";
    const string work="../../work/R19";
    static string Destination() {
        var args=Environment.GetCommandLineArgs();
        int i=Array.IndexOf(args,"-fbTarget");
        if(i<0)throw new Exception("Specify a new player folder with -fbTarget");
        string target=Path.GetFullPath(args[i+1]);
        if(Directory.Exists(target))throw new IOException("Preserving existing folder "+target);
        return target;
    }
    static string Line(Transform t,Bounds b,string kind,string asset,string material) {
        string path=t.name;
        for(var p=t.parent;p!=null;p=p.parent)path=p.name+"/"+path;
        string Flat(string s)=>s.Replace("\t"," ").Replace("\n"," ");
        return FormattableString.Invariant($"{Flat(t.root.name)}\t{Flat(t.name)}\t{Flat(path)}\t{kind}\t{asset}\t{material}\t{b.center.x:F4}\t{b.center.y:F4}\t{b.center.z:F4}\t{b.size.x:F4}\t{b.size.y:F4}\t{b.size.z:F4}\t{t.eulerAngles.y:F3}\t{t.gameObject.activeInHierarchy}");
    }
    static void Inventory(string id, string parent=null) {
        Physics.SyncTransforms();
        var rows=new List<string>{"Root\tName\tPath\tKind\tAsset\tMaterial\tX\tY\tZ\tW\tH\tD\tYaw\tActive"};
        foreach(var r in U.FindObjectsByType<Renderer>(FindObjectsInactive.Include)) {
            var mf=r.GetComponent<MeshFilter>();
            rows.Add(Line(r.transform,r.bounds,r.enabled?"render":"invisible",mf?AssetDatabase.GetAssetPath(mf.sharedMesh):"",AssetDatabase.GetAssetPath(r.sharedMaterial)));
        }
        foreach(var c in U.FindObjectsByType<Collider>(FindObjectsInactive.Include))rows.Add(Line(c.transform,c.bounds,c.enabled?"hit":"off",c.GetType().Name,""));
        File.WriteAllLines(Path.Combine(parent??work+"/tests",id+"-scene.tsv"),rows);
        Debug.Log($"FB19 {id} scene rows {rows.Count-1}");
    }
    public static void OpenScene19() {
        if(!File.Exists(scenePath))throw new FileNotFoundException(scenePath);
        EditorSceneManager.OpenScene(scenePath);
        var previous=new List<EditorBuildSettingsScene>();
        previous.Add(new EditorBuildSettingsScene(scenePath,true));
        foreach(var old in EditorBuildSettings.scenes)if(old.path!=scenePath)previous.Add(new EditorBuildSettingsScene(old.path,false));
        EditorBuildSettings.scenes=previous.ToArray();
        Debug.Log("FB19 active "+scenePath);
    }
    public static void Layout() {
        var scene=EditorSceneManager.OpenScene(baseline);
        Inventory("baseline");
        Install();
        if(!EditorSceneManager.SaveScene(scene,scenePath))throw new IOException("Scene not saved");
        AssetDatabase.SaveAssets();
        Player();
    }
    static partial void Install();
    public static void Player() {
        string target=Destination();
        string path=File.Exists(scene26)?scene26:File.Exists(scenePath)?scenePath:baseline;
        EditorSceneManager.OpenScene(path);
        Inventory(Path.GetFileName(target),Path.GetDirectoryName(target));
        var icon=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/FEHLBESTAND-Programm.png");
        if(!icon)throw new IOException("FEHLBESTAND program icon is missing");
        foreach(var group in new[]{BuildTargetGroup.Unknown,BuildTargetGroup.Standalone}){
            int count=PlayerSettings.GetIconSizesForTargetGroup(group).Length;
            if(count>0)PlayerSettings.SetIconsForTargetGroup(group,Enumerable.Repeat(icon,count).ToArray());
        }
        AssetDatabase.SaveAssets();
        PlayerSettings.SplashScreen.show=false;
        PlayerSettings.SplashScreen.showUnityLogo=false;
        Debug.Log("FB25 splash="+PlayerSettings.SplashScreen.show+" logo="+PlayerSettings.SplashScreen.showUnityLogo);
        var report=BuildPipeline.BuildPlayer(new[]{path},Path.Combine(target,"FEHLBESTAND.exe"),BuildTarget.StandaloneWindows64,BuildOptions.None);
        Debug.Log($"FB19 {report.summary.result} {path} {report.summary.outputPath} {report.summary.totalSize} bytes {report.summary.totalTime}");
        if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Windows build failed");
    }
}

