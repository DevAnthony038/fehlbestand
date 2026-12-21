using UnityEngine;
using System.IO;

public partial class Survey {
    // Measured frame groups finish with a synchronous read so queued draws cannot pass as completed frames.
    void MeasureScene(int width) {
        var dst=RenderTexture.GetTemporary(width,width*9/16,24,RenderTextureFormat.Default,RenderTextureReadWrite.Default,2);
        var prev=RenderTexture.active;
        var pixel=new Texture2D(8,8,TextureFormat.RGB24,false);
        var image=new Texture2D(dst.width,dst.height,TextureFormat.RGB24,false);
        var oldTarget=cam.targetTexture;
        int renders=0;
        void DrawGroup() {
            for(int j=0;j<8;j++){
                cam.Render();
                renders++;
            }
            RenderTexture.active=dst;
            pixel.ReadPixels(new Rect(dst.width/2,dst.height/2,8,8),0,0,false);
            RenderTexture.active=prev;
        }
        try {
            cam.targetTexture=dst;
            DrawGroup();DrawGroup();DrawGroup();renders=0;
            var t=System.Diagnostics.Stopwatch.StartNew();
            while(t.Elapsed.TotalSeconds<8) DrawGroup();
            t.Stop();
            RenderTexture.active=dst;
            image.ReadPixels(new Rect(0,0,dst.width,dst.height),0,0,false);
            var pix=image.GetPixels32();
            int lo=255,hi=0;
            for(int i=0;i<pix.Length;i+=101){
                lo=Mathf.Min(lo,pix[i].g);hi=Mathf.Max(hi,pix[i].g);
            }
            if(hi-lo<12)throw new System.Exception("Blank benchmark frame");
            File.WriteAllBytes(Path.Combine(folder,"camera-"+width+".png"),image.EncodeToPNG());
            Debug.Log(System.FormattableString.Invariant($"BENCH render {dst.width}x{dst.height} AA{dst.antiAliasing} {renders} draws {t.Elapsed.TotalSeconds:F3}s {renders/t.Elapsed.TotalSeconds:F2} frames/s range {lo}-{hi} graphics {SystemInfo.graphicsDeviceType}"));
        } finally {
            cam.targetTexture=oldTarget;RenderTexture.active=prev;
            RenderTexture.ReleaseTemporary(dst);Destroy(pixel);Destroy(image);
        }
    }
}
