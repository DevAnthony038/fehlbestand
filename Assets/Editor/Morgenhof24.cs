using UnityEngine;
using UnityEditor;
using V=UnityEngine.Vector3;

public static partial class Production19 {
    static Material Atmosphere24(string id){
        string path=art+"Materials/"+id+".mat";
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){
            m=new Material(Asset<Shader>(art+id+".shader"));
            AssetDatabase.CreateAsset(m,path);
        }
        EditorUtility.SetDirty(m);
        stock[id]=m;
        return m;
    }
    static void Morning24(Transform upper){
        foreach(var r in inherited)
            if(r&&r.enabled&&r.transform.root.name=="Weather station boundary")Hide(r);
        var m=Atmosphere24("Morgen24");
        m.SetTexture("_Ground",Asset<Texture2D>(art+"Textures/Concrete028_Color.jpg"));
        m.SetTexture("_Plaster",Asset<Texture2D>(art+"Textures/Plaster001_Color.jpg"));
        m.SetTexture("_Bark",Asset<Texture2D>(art+"Textures/Wood035_Color.jpg"));
        m.SetTexture("_Paint",Asset<Texture2D>(art+"Textures/PaintedMetal006_Color.jpg"));
        game.dawn24=Atmosphere24("Luft24");
        Model(upper,"Schleusenleitung24",V.zero);
        Model(upper,"Treppengriff24",P(.744f,0,11.06f)).localScale=P(1.025f,1,1);
        var yard=Node("Morgenhof24",upper,P(.74f,1.8f,15.25f));
        Transform M(string id,float x,float z,float yaw=0,float y=0)=>Model(yard,id,P(x,y,z),yaw,null,"Morgen24");
        M("Hofplatten24",0,0,0,.002f);
        const float gapLeft=-.683f,gapRight=.624f,row=4.81f;
        for(int i=0;i<6;i++){
            M("Drahtfeld24",gapRight+i*2.72f,row);
            M("Drahtfeld24",gapLeft-(i+1)*2.72f,row);
        }
        // Pivot on the left jamb, ajar toward the yard. The cut path can be seen through the bars.
        var hinge=Node("Torangel",yard,P(gapLeft+.079f,.014f,row+.08f),-67);
        Model(hinge,"Gartentor24",P(.543f,0,-.031f),0,null,"Morgen24");
        M("Kesselhaus24",8.44f,10.43f,-15);
        M("Schlot24",5.66f,16.76f,-18).localScale=P(.835f,.841f,.835f);
        M("Kesselhaus24",-10.55f,13.07f,21).localScale=P(1.059f,.803f,1);
        M("Kesselhaus24",-2.06f,23.72f,-6).localScale=P(.911f,.713f,.883f);
        M("Schlot24",-12.01f,19.27f).localScale=V.one*.831f;
        M("Hofbaum240",-3.63f,7.44f,14);
        M("Hofbaum241",2.63f,8.77f,66).localScale=V.one*.839f;
        M("Hofbaum240",-.27f,17.1f,147).localScale=V.one*1.17f;
        M("Hofbaum241",-7.01f,5.3f,57).localScale=V.one*.923f;
        M("Hofbaum240",6.13f,5.56f,-73).localScale=V.one*.84f;
        for(int j=-1;j<3;j++){
            M("Freileitung24",-3.14f+14*j,4.07f);
            if(j<2)M("Kabelhang24",-3.14f+14*j,4.07f);
        }
        for(int s=-1;s<=1;s+=2){
            for(int j=0;j<13;j++){
                var g=M("Gras24",s*(.964f+j*.542f),row-.271f+.174f*Mathf.Cos(j*7+s),j*61);
                g.localScale=V.one*(.744f+.22f*Mathf.Sin(j*7+s));
            }
            for(int j=0;j<7;j++){
                var g=M("Gras24",s*(1.9f+.446f*Mathf.Sin(21*j)),.137f+.569f*j,j*43);
                g.localScale=V.one*(.825f+.34f*Mathf.Sin(10*j+s));
            }
        }
        // Only one shoe. Its mate remains on the blanket by the mangle.
        M("Kinderschuh24",.697f,1.817f,71,-.005f);
        Mark(yard,"Abdruck",P(.697f,.004f,1.817f),.353f,.192f,14);
        M("Emailletasse",-.93f,2.597f,162,.047f).localRotation=Quaternion.Euler(91,162,0);
        Mark(yard,"Dunkel",P(-.93f,.006f,2.599f),.38f,.294f);
        Mark(yard,"Feucht",P(.423f,.006f,3.686f),1.166f,.785f,21);
        Kit24(yard);
    }
}
