using System.Linq;
using UnityEngine;

public static partial class Production19 {
    static void Laundry37Assets(){
        var room=Root("Waeschekammer24");
        var mangle=room.Find("Mangel24");
        var cloth=game.laundryCloth37=mangle.Find("Mangeltuch24");
        foreach(Transform child in game.upperRoll24)
            if(child.name.StartsWith("Saum "))child.gameObject.SetActive(false);

        // A sewn-in strip travels with the cloth as the rollers feed it forward.
        var stamp=game.stamp24;
        stamp.SetParent(cloth,false);
        stamp.localPosition=P(0,1.060f,.285f);
        stamp.localScale=P(.79f,1,.60f);
        stamp.GetComponentInChildren<TextMesh>(true).text="07   /   L";
        stamp.gameObject.SetActive(false);

        var card=room.Find("Abgangsrahmen");
        var instruction=card.GetComponentsInChildren<TextMesh>(true).Single(t=>t.name.Contains("Blauer Saum"));
        instruction.text="Tuch herauskurbeln.\nStempel lesen.\nGleiches Zeichen\nam Fach suchen.";

        // Match the exact, pre-existing 07 / L bundle in this room, not the other linen racks.
        var rack=room.Find("Leinenregal24");
        var seven=rack.GetComponentsInChildren<TextMesh>().Single(t=>t.name.Replace(" ","").EndsWith("07/L"));
        var marked=seven.transform.position;marked.z-=.063f;
        Hit(rack,"Leinen37",rack.InverseTransformPoint(marked),P(.236f,.184f,.068f));
    }
}
