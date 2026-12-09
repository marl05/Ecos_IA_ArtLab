using Godot;

namespace EcosIAArtLab.Prototypes
{
    public partial class P3_Scorn : Node2D
    {
        private float _t;
        public override void _Process(double delta){ _t+=(float)delta; QueueRedraw(); }
        public override void _Draw()
        {
            DrawRect(new Rect2(0,0,1280,720), new Color(0.07f,0.06f,0.06f));
            // biomech architecture
            for(int y=0;y<720;y+=120) DrawRect(new Rect2(0,y,1280,60), new Color(0.09f,0.08f,0.08f));
            for(int x=0;x<1280;x+=160) DrawRect(new Rect2(x,0,80,720), new Color(0.08f,0.07f,0.07f,0.6f));
            // ribbed walls
            for(int i=0;i<18;i++){ float x=60+i*68; DrawRect(new Rect2(x,120,24,460), new Color(0.16f,0.13f,0.13f)); DrawRect(new Rect2(x,120,24,460), new Color(0.30f,0.24f,0.22f,0.3f), false,1f); }
            // central orifice/gate
            DrawEllipse(new Vector2(640,340), 150, 190, new Color(0.12f,0.09f,0.09f));
            DrawEllipse(new Vector2(640,340), 120, 160, new Color(0.22f,0.10f,0.10f));
            DrawEllipse(new Vector2(640,340), 80, 120, new Color(0.10f,0.05f,0.06f));
            for(int i=0;i<12;i++){ float a=i/12f*Mathf.Tau; DrawLine(new Vector2(640,340)+new Vector2(Mathf.Cos(a)*85,Mathf.Sin(a)*125), new Vector2(640,340)+new Vector2(Mathf.Cos(a)*145,Mathf.Sin(a)*185), new Color(0.40f,0.20f,0.18f,0.7f),4f); }
            // pipes
            for(int i=0;i<6;i++){ float y=160+i*90; DrawLine(new Vector2(0,y), new Vector2(430,y), new Color(0.28f,0.25f,0.24f),10f); DrawLine(new Vector2(850,y), new Vector2(1280,y), new Color(0.28f,0.25f,0.24f),10f); }
            // amber biomech lights
            float p=(Mathf.Sin(_t*1.2f)+1f)*0.5f;
            DrawCircle(new Vector2(640,340), 30+p*10, new Color(0.9f,0.35f,0.2f,0.15f+p*0.1f));
            DrawCircle(new Vector2(320,520), 60, new Color(0.8f,0.45f,0.25f,0.05f));
            DrawCircle(new Vector2(960,520), 60, new Color(0.8f,0.45f,0.25f,0.05f));
            DrawString(ThemeDB.FallbackFont, new Vector2(24,32), "P3: SCORN / BIOMECANICO RETROFUTURISTA", HorizontalAlignment.Left, -1, 18, new Color(0.95f,0.72f,0.62f,0.8f));
        }
        private void DrawEllipse(Vector2 c,float rx,float ry,Color col){ int n=32; var pts=new Vector2[n]; for(int i=0;i<n;i++){ float a=i/(float)n*Mathf.Tau; pts[i]=c+new Vector2(Mathf.Cos(a)*rx,Mathf.Sin(a)*ry);} DrawColoredPolygon(pts,col);}    }
}
