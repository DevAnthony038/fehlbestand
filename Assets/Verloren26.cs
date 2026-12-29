using UnityEngine;
using V=UnityEngine.Vector3;
public partial class Survey {
    float defeat26;
    const float alarmTime99=6.72f,retryAt86=13.1f+alarmTime99;
    void Epilogue86(float dt,bool accept){
        float prev=defeat26;defeat26+=dt;
        if(prev<=.84f)Move86(0);
        if(defeat26<=3.55f)Closure122(defeat26);
        if(prev<.82f&&defeat26>=.82f)Foley26("Anschlag",panel86.position,.79f);
        if(prev<1.08f&&defeat26>=1.08f)Foley26("Klinke",panel86.position,.61f);
        Shader.SetGlobalFloat("_Red99",Red99(defeat26));
        float t=defeat26-alarmTime99;prev-=alarmTime99;
        if(prev<1.38f&&t>=1.38f){
            torch=uvOn=false;Years79(true);
        }
        if(t>=1.38f){
            Dolly79(Mathf.Clamp01((t-2.26f)/8.96f));
            if(prev<3.51f&&t>=3.51f||prev<6.8f&&t>=6.8f||prev<9.21f&&t>=9.21f)Sound(14,new V(21.53f,5.08f,39.31f));
        }
        float dying=Ease24(t,10.58f,12.06f);
        if(flicker&&!reduced19&&t>9.26f&&t<10.58f){
            dying+=.42f*Ease24(t,9.26f,9.39f)*(1-Ease24(t,9.42f,9.64f));
            dying+=.27f*Ease24(t,9.89f,10.07f)*(1-Ease24(t,10.15f,10.49f));
        }
        Shader.SetGlobalFloat("_Black86",Ease24(defeat26,2.67f,3.48f)*(1-Ease24(t,1.72f,3.04f))+dying);
        Shader.SetGlobalFloat("_Loss26",Ease24(t,1.38f,2.57f)*.38f);
        if(accept&&defeat26>=retryAt86)Retry23();
    }
    void Retry23(){
        if(defeat26<retryAt86)return;
        Load19();
        if(page=="Verloren")return;
        Debug.Log("FB86 restored before closure "+transform.position);
    }
    void Defeat26(){
        Card122();
        if(defeat26<retryAt86)return;
        Text(heading122,640,251,50,ivory,false,true,690);
        Text(cause122,640,346,23,ivory,false,true,900);
        Text(effect122,640,380,23,ivory,false,true,900);
        var button=new Rect(407,531,466,57);
        Text("Zurück zur Hofstiege   ·   Eingabe",640,543,23,button.Contains(Event.current.mousePosition)?paleGold25:ivory,false,true,460);
        if(GUI.Button(button,"",GUIStyle.none))Retry23();
    }
    Quaternion horizon114;
    V top116;
    Transform file114;
    void Evidence114(){
        file114=Werk61.Part(cam.transform,"Transportakte");
        void Leaf(Transform original,V offset,float turn){
            var page=Instantiate(original,file114,false);
            page.localScale=V.one;
            page.SetLocalPositionAndRotation(offset,Quaternion.Euler(0,0,turn));
            page.gameObject.SetActive(true);
        }
        Leaf(order85,V.zero,0);
        Leaf(original85,new V(.052f,.076f,.004f),11);
        Leaf(decoy85,new V(.075f,.036f,.008f),-9);
        var leather=rest25[0].GetComponent<Renderer>().sharedMaterial;
        var wrist=new V(-.192f,-.104f,-.081f);
        Werk61.Cast(file114,"Handschuh",wrist,Palm112(tuch91[1],V.forward,-.016f),leather);
        var axis=new V(.56f,.71f,.58f).normalized;
        var arm=Werk61.Cast(file114,"Feldjacke",wrist-axis*.236f,cuff25[0].GetComponent<MeshFilter>().sharedMesh,leather);
        arm.localRotation=Quaternion.FromToRotation(V.down,axis);
        arm.localScale=new V(1,.25f/.267f,1);
    }
    void Ending86(float dt,bool enter){
        float before=ending86;
        ending86+=dt;
        float read=Ease24(ending86,1.34f,2.52f)*(1-Ease24(ending86,4.52f,5.72f));
        float aim=Ease24(ending86,0,reduced19?1.85f:1.28f);
        // Cross the open gate after the papers are lowered. Keep the saved motor on the landing.
        float stride=Ease24(ending86,4.96f,7.13f);
        var mouth=new V(21.704f,8.41f,49.34f);
        var gaze=V.Lerp(top116,mouth,aim)+V.forward*(2.49f*stride);
        if(!reduced19)gaze.y+=.014f*Mathf.Sin(22*stride)*Mathf.Sin(Mathf.PI*stride);
        cam.transform.position=gaze;
        var target=Quaternion.Euler(-4+(reduced19?0:14*read),Mathf.Lerp(-2,-18,stride),0);
        if(before<5.55f&&ending86>=5.55f||before<6.1f&&ending86>=6.1f||before<6.68f&&ending86>=6.68f)Sound(1,gaze-V.up*1.55f);
        cam.transform.rotation=Quaternion.Slerp(horizon114,target,aim);
        if(read>0){
            if(!file114)Evidence114();
            file114.gameObject.SetActive(true);
            file114.SetLocalPositionAndRotation(new V(-.088f+.042f*read,-.485f+.447f*read,.397f+.038f*read),
                Quaternion.Euler(35-24*read,13-5*read,12-7*read));
        }else if(file114)file114.gameObject.SetActive(false);
        if(before<4.66f&&ending86>=4.66f)Foley26("FunkAus",eye,.38f,true);
        if(enter&&ending86>=7.14f)Start89();
    }
    void Dawn86(){
        float t=ending86;
        if(t<7.14f){
            string line=t<4.66f?"Bau 17 an Leitstelle. Akten gesichert.":"Bin auf dem R\u00fcckweg.";
            if(t<.32f||t>=4.66f&&t<5.07f)return;
            Text(line,641,614,26,Color.black,false,true,1104);
            Text(line,640,612,26,ivory,false,true,1104);
            return;
        }
        Curtain();
        Letterhead19("Beweise gesichert",104,132,51,656,ivory);
        Text("Zwölf Kisten, elf Marken.\nUnd eine Karte, die mich herlocken sollte.",107,235,23,ivory,false,false,525);
        Text("Die beiden Pläne und der Durchschlag\nsind bei mir. Zurück zur Einheit.",107,333,23,ivory,false,false,525);
        if(Button("Neu beginnen",107,561,209))Start89();
        if(Button("Beenden",331,561,152))Quit();
    }
}