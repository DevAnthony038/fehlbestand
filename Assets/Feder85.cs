using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
static partial class Werk61 {
    // Cubic nib strokes lie on the sheet. Keep the originals sharp when the reader zooms in.
    public static void Pen85(Transform leaf,string text,V position,float width,float tilt,bool red){
        var line=Part(leaf,text,position,Q.Euler(0,0,tilt));
        int units=0;
        foreach(char ch in text)units+=ch==' '?8:ink85[ch].width;
        float scale=width/units;
        var points=new List<V>();var tri=new List<int>();
        float x=-units*.5f;
        foreach(char ch in text){
            if(ch==' '){x+=8;continue;}
            var glyph=ink85[ch];
            float wander=.54f*Mathf.Sin(x*.251f);
            foreach(string stroke in glyph.lines.Split(';')){
                var raw=stroke.Trim().Split(' ',System.StringSplitOptions.RemoveEmptyEntries);
                float N(int k)=>float.Parse(raw[k],System.Globalization.CultureInfo.InvariantCulture);
                V Read(int k)=>new V((x+N(k)-N(k+1)*.119f)*scale,(wander-N(k+1))*scale,0);
                V a=Read(0),p=a;
                for(int j=2;j+5<raw.Length;j+=6){
                    V b=Read(j),c=Read(j+2),d=Read(j+4);
                    for(int k=1;k<=10;k++){
                        float t=k*.1f,u=1-t;
                        V next=u*u*u*a+3*u*u*t*b+3*u*t*t*c+t*t*t*d;
                        V v=(next-p).normalized;
                        if(v.sqrMagnitude<.5f)continue;
                        V normal=new V(v.y,-v.x,0)*((.64f-.16f*v.y)*scale);
                        V run=v*(.26f*scale);
                        int i=points.Count;
                        points.Add(p+normal-run);points.Add(p-normal-run);points.Add(next+normal+run);points.Add(next-normal+run);
                        tri.Add(i);tri.Add(i+1);tri.Add(i+2);tri.Add(i+2);tri.Add(i+1);tri.Add(i+3);
                        p=next;
                    }
                    a=d;
                }
            }
            x+=glyph.width;
        }
        Finish(line,red?Red:Black,points,tri);
    }
}