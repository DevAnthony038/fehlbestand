using UnityEngine;
using System.Collections.Generic;
using V=UnityEngine.Vector3;

public partial class Survey {
    const string PaperPath61="Lesebogen61/";
    readonly Dictionary<string,Material> papers61=new();
    Mesh paperGrid61;
    // Subdivision follows Bogen26 on the reverse of the turning leaf.
    Mesh PageGrid61(){
        if(paperGrid61)return paperGrid61;
        const int cols=40,rows=10,stride=cols+1;
        V[] vertices=new V[stride*(rows+1)];
        Vector2[] uv=new Vector2[vertices.Length];
        int[] tris=new int[6*cols*rows];
        int k=0;
        for(int z=0;z<=rows;z++)for(int x=0;x<=cols;x++){
            int i=z*stride+x;
            uv[i]=new Vector2((float)x/cols,(float)z/rows);
            vertices[i]=new V(uv[i].x-.5f,0,uv[i].y-.5f);
            if(x==cols||z==rows)continue;
            tris[k++]=i;tris[k++]=i+stride;tris[k++]=i+stride+1;
            tris[k++]=i;tris[k++]=i+stride+1;tris[k++]=i+1;
        }
        paperGrid61=new Mesh{name="Schreibbogen",vertices=vertices,uv=uv,triangles=tris};
        paperGrid61.RecalculateBounds();
        return paperGrid61;
    }
    Material Ink61(string key){
        if(papers61.TryGetValue(key,out var result))return result;
        var tex=Resources.Load<Texture2D>(PaperPath61+key);
        if(!tex)return null;
        var shader=Resources.Load<Shader>(PaperPath61+"Blatt");
        if(!shader||!shader.isSupported){Debug.LogError("Buchshader fehlt: "+key);return null;}
        tex.wrapMode=TextureWrapMode.Clamp;tex.anisoLevel=4;
        return papers61[key]=new Material(shader){name=key,mainTexture=tex};
    }
    void Paper61(Transform root,Material mat,V center,float width,float height){
        var face=new GameObject(mat.name).transform;
        face.SetParent(root,false);
        face.localPosition=center;face.localScale=new V(width,1,height);
        face.gameObject.AddComponent<MeshFilter>().sharedMesh=PageGrid61();
        var r=face.gameObject.AddComponent<MeshRenderer>();
        r.sharedMaterial=mat;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
    }
    bool Spread61(string id){
        var rear=Page26.Find("Rückseite");
        var body=Cover26.parent;
        var left=Ink61(id+"L");var right=Ink61(id+"R");
        if(!rear)return false;
        foreach(var side in new[]{body,rear})
            foreach(Transform row in side)
                if(row.TryGetComponent<TextMesh>(out var label))label.gameObject.SetActive(false);
        if(!left||!right)return false;
        Paper61(rear,left,new V(-.1136f,.00077f,0),.218f,.313f);
        Paper61(body,right,new V(.1136f,.04053f,0),.218f,.313f);
        if(running)Debug.Log("FB61 handgeschrieben "+id);
        return true;
    }
    void Card61(){
        var card=Ink61("Abzug");
        if(card)Paper61(carbonSlip26,card,new V(0,.61f,0),.998f,.998f);
    }

    string[] transcript61;
    void Transcript61(string id){
        var file=Resources.Load<TextAsset>(PaperPath61+id);
        transcript61=file?file.text.Replace("\r","").Trim().Split(new[]{'\n'},2):null;
    }
    void DrawTranscript61(){
        if(transcript61==null||transcript61.Length!=2){
            Text("Esc    Zurück",640,677,19,ivory,false,true);
            return;
        }
        Box(-3000,-3000,7200,7200,new Color(.01f,.018f,.015f,.69f));
        GUI.DrawTexture(new Rect(140,32,1000,640),folio);
        Text(transcript61[0],216,88,26,ink,true,false,840);
        Box(214,135,853,1.5f,ink);
        Text(transcript61[1],217,171,24,ink,false,false,840);
        string hint=paperReady61?"Loslassen    Zurück zum Buch":
            page=="Carbon"&&!copy||page=="Ledger"?"E    Mitnehmen        Esc    Zurück":"E    Zurück";
        Text(hint,640,677,19,ivory,false,true);
    }
}
