using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Survey{
    static readonly string[] binNumbers38={"I","II","III"};
    bool clueLabels38;
    void SetupClueUV38(){
        if(clueLabels38||bins19==null||bins19.Length!=3)return;
        var aliases=new[]{"Mull","Schienen","Decken"};
        var labels=new TextMesh[3];
        for(int i=0;i<3;i++){
            if(!bins19[i])return;
            foreach(var text in bins19[i].GetComponentsInChildren<TextMesh>())
                if(text.text==aliases[i]){labels[i]=text;break;}
            if(!labels[i]){
                Debug.LogWarning("Materialausgabe: UV label not found "+aliases[i]);
                return;
            }
        }
        var uvInk=new MaterialPropertyBlock();
        uvInk.SetFloat("_UVOnly38",1);
        for(int i=0;i<3;i++){
            var original=labels[i];
            var number=Instantiate(original,original.transform.parent);
            number.name="Ausgabefach "+binNumbers38[i];
            number.text=binNumbers38[i];
            number.transform.localPosition=original.transform.localPosition+V.up*.039f;
            number.characterSize*=.8f;
            original.name="Historische UV-Fachmarke";
            original.color=new Color(.79f,.69f,1);
            original.GetComponent<MeshRenderer>().SetPropertyBlock(uvInk);
        }
        AddClueCard38();
        MarkEvidence38(uvInk);
        clueLabels38=true;
        if(running)Debug.Log("FB38 three UV drawer marks installed");
    }

    void MarkEvidence38(MaterialPropertyBlock uvInk){
        if(!phoneCard19)return;
        var station=phoneCard19.parent;
        for(int i=0;i<2;i++){
            var document=station.Find(i==0?"Ausgabe":"Kohlepapier");
            if(!document)continue;
            foreach(var line in document.GetComponentsInChildren<TextMesh>()){
                if(!line.text.StartsWith("U 1"))continue;
                var seal=Instantiate(line,line.transform.parent);
                seal.name="Verdeckte Kontrollmarke";
                seal.text=i==0?"U I / 7   ·   ERSTFASSUNG":"U I / 7   ·   NACHTRAG";
                seal.transform.localPosition=line.transform.localPosition+V.up*.075f;
                seal.color=new Color(.79f,.69f,1);
                seal.GetComponent<MeshRenderer>().SetPropertyBlock(uvInk);
                break;
            }
        }
    }

    void AddClueCard38(){
        if(!phoneCard19)return;
        foreach(var line in phoneCard19.GetComponentsInChildren<TextMesh>(true)){
            if(!line.text.StartsWith("Lagerbuch"))continue;
            var hint=Instantiate(line,line.transform.parent);
            hint.name="Prüfkarte – Hinweis auf UV-Fachmarken";
            hint.text="Alte Fachmarken nur im Schwarzlicht lesbar.";
            hint.transform.localPosition=line.transform.localPosition+V.up*.047f;
            hint.characterSize*=.94f;
            break;
        }
    }
}
