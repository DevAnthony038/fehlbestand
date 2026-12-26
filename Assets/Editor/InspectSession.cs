#if FEHLBESTAND_MCP
using UnityEditor;
using UnityEditor.SceneManagement;
using MCPForUnity.Editor.Services;
using UnityEngine;
public static class InspectSession {
 public static async void Run(){
  if(!Application.isBatchMode)return;
  var s=EditorSceneManager.OpenScene("Assets/Intake.unity");
  double until=EditorApplication.timeSinceStartup+150;
  EditorApplication.update+=()=>{if(EditorApplication.timeSinceStartup>until)EditorApplication.Exit(0);};
  EditorConfigurationCache.Instance.PinStdioForSession();
  bool ok=await MCPServiceLocator.Bridge.StartAsync();
  Debug.Log("FEHLBESTAND inspection "+s.path+" root count "+s.rootCount+" bridge "+ok);
 }
}

#endif
