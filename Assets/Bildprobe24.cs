using UnityEngine;
using System.IO;

public partial class Survey {
    // Optional -surveyQA stills only. Hidden Windows surfaces provide a black swap chain.
    // Headless Unity omits its normal repaint. Use an isolated IMGUI container for the same
    // ReadFrame19 drawing code in -surveyQA only. Resolve the matching Unity 6 signatures at runtime.
    bool proof24;
    string pendingFrame24;
    RenderTexture still24;
    int proofCount24;
    void BeginStill24(string file){
        if(pendingFrame24!=null){
            if(pendingFrame24==file)return;
            Debug.LogWarning("FB24 Repaint missing "+Path.GetFileName(pendingFrame24));
            FreeStill24();
        }
        pendingFrame24=file;
        var old=cam.targetTexture;var active=RenderTexture.active;
        var w=Mathf.Max(640,Screen.width);
        var h=Mathf.Max(360,Screen.height);
        still24=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.Default,RenderTextureReadWrite.Default,1);
        try{cam.targetTexture=still24;cam.Render();}
        finally{cam.targetTexture=old;RenderTexture.active=active;}
        Debug.Log($"FB24 camera {w}x{h} {Path.GetFileName(file)} {page}");
        try{PaintQA24();}catch(System.Exception ex){proof24=false;Debug.LogException(ex);FreeStill24();}
    }
    void PaintQA24(){
        var gui=typeof(GUIUtility);
        const System.Reflection.BindingFlags lookup=System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic;
        var state=gui.Assembly.GetType("UnityEngine.ObjectGUIState");
        var begin=gui.GetMethod("BeginContainer",lookup);var end=gui.GetMethod("EndContainer",lookup);
        if(state==null||begin==null||end==null){Debug.Log("FB24 waiting for ordinary repaint");return;}
        var context=System.Activator.CreateInstance(state,true);
        var prior=Event.current;
        var paint=new Event{type=EventType.Repaint,mousePosition=new Vector2(26,41)};
        var display=RenderTexture.active;
        bool entered=false;
        try{
            RenderTexture.active=still24;
            begin.Invoke(null,new object[]{context});entered=true;
            Event.current=paint;
            if(!GUI.skin)GUI.skin=ScriptableObject.CreateInstance<GUISkin>();
            if(style==null)style=new GUIStyle{font=printFace,padding=new RectOffset()};
            Debug.Log("FB24 event "+(Event.current==null?"none":Event.current.type.ToString()));
            GUI.matrix=Matrix4x4.identity; GUI.color=Color.white;
            GUI.BeginClip(new Rect(0,0,still24.width,still24.height));
            try{ReadStill24();}finally{GUI.EndClip();}
        }finally{
            if(entered)end.Invoke(null,null);
            RenderTexture.active=display;FreeStill24();if(prior!=null)Event.current=prior;
            (context as System.IDisposable)?.Dispose();
        }
    }
    void FreeStill24(){
        if(still24)RenderTexture.ReleaseTemporary(still24);
        still24=null;pendingFrame24=null;
    }
    bool ReadStill24(){
        if(!proof24||pendingFrame24==null||Event.current.type!=EventType.Repaint)return false;
        var old=RenderTexture.active;var matrix=GUI.matrix;var tint=GUI.color;
        Texture2D img=null;
        GL.PushMatrix();
        try{
            RenderTexture.active=still24;GL.LoadPixelMatrix(0,still24.width,still24.height,0);
            Debug.Log("FB24 drawing "+page);ReadFrame19();if(style!=null&&!clean)Pointer19();
            img=new Texture2D(still24.width,still24.height,TextureFormat.RGB24,false);
            img.ReadPixels(new Rect(0,0,img.width,img.height),0,0,false);
            File.WriteAllBytes(pendingFrame24,img.EncodeToPNG());proofCount24++;
            Debug.Log($"FB24 UI {proofCount24} {page} {Path.GetFileName(pendingFrame24)}");
        }finally{
            GUI.matrix=matrix;GUI.color=tint;
            RenderTexture.active=old;GL.PopMatrix();
            if(img)DestroyImmediate(img);
        }
        return true;
    }
}
