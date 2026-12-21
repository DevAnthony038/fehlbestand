using UnityEngine;
public partial class Survey{
    bool comparingProof39;
    int proofOffset39;
    bool ProofPage39=>page=="Bestand"||page=="Abzug";
    void ResetProof39()=>comparingProof39=false;
    void OpenProof39(){
        comparingProof39=true;proofOffset39=events19.Contains("aktenvergleich39")?0:2;
    }
    bool EvidenceKeys39(bool enter,bool escape){
        if(!ProofPage39)return false;
        if(!comparingProof39){
            if(!running&&Input.GetKeyDown(KeyCode.V)){OpenProof39();return true;}
            return false;
        }
        if(escape){comparingProof39=false;return true;}
        if(!running){
            if(Input.GetKeyDown(KeyCode.UpArrow)||Input.GetKeyDown(KeyCode.W))proofOffset39=Mathf.Max(-3,proofOffset39-1);
            if(Input.GetKeyDown(KeyCode.DownArrow)||Input.GetKeyDown(KeyCode.S))proofOffset39=Mathf.Min(3,proofOffset39+1);
        }
        if(enter)CompareProof39();
        return true;
    }
    void CompareProof39(){
        if(proofOffset39!=0)return;
        if(events19.Add("aktenvergleich39")){Sound(12,eye);needSave19=true;}
    }
    bool EvidenceHud39(){
        if(!ProofPage39)return false;
        if(!comparingProof39){

            return false;
        }
        Box(-2000,-2000,5300,5000,new Color(.012f,.016f,.013f,.88f));
        GUI.DrawTexture(new Rect(304,85,672,522),folio);
        Letterhead19("Belegvergleich",640,108,38,580,ink,true);
        Text("Lagerbuch · 18. IV. 45",422,191,21,ink,false,true,288);
        Text("Durchschrift · 19. IV. 45",857,191,21,ink,false,true,300);
        var dark=new Color(.28f,.22f,.13f,.72f);
        var pale=new Color(.2f,.34f,.27f,.33f);
        float shift=proofOffset39*34;
        Box(374,226,503,283,pale);
        Box(490,226+shift,416,283,new Color(.77f,.68f,.47f,.18f));
        foreach(float y in new[]{320,444}){
            Box(405,y,452,2,dark);
            Box(455,y+shift,432,2,new Color(.43f,.23f,.14f,.65f));
        }
        Box(437,315,11,11,dark);Box(437,439,11,11,dark);
        Box(877,315+shift,11,11,dark);Box(877,439+shift,11,11,dark);
        string[] labels={"Mull","Schienen","Decken"};
        string[] original={"14","6","11"},copy38={"17","6","8"};
        for(int i=0;i<3;i++){
            int y=338+i*34;
            Text(labels[i],497,y,20,ink,false,false,170);
            Text(original[i],685,y,20,ink,false,true,56);
            Text(copy38[i],788,y+shift,20,ink,false,true,56);
        }
        string line=events19.Contains("aktenvergleich39")?"Drei Decken wurden aus der Durchschrift gestrichen.":
            proofOffset39==0?"Die Lochungen liegen auf einer Höhe. Eingabe zum Vergleichen.":"Mit W/S oder ↑/↓ die Lochungen auf eine Höhe schieben.";
        Text(line,640,551,20,ink,false,true,606);
        Text("Esc    Zurück zum Aushang",640,668,19,ivory,false,true,410);
        if(GUI.Button(new Rect(592,665,98,33),"",GUIStyle.none))comparingProof39=false;
        return true;
    }
}
