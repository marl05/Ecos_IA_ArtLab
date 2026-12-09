using Godot;

namespace EcosIAArtLab.Prototypes
{
    public partial class P1_Carrion : Node2D
    {
        private float _t;
        public override void _Process(double delta){ _t+=(float)delta; QueueRedraw(); }
        public override void _Draw()
        {
            DrawRect(new Rect2(0,0,1280,720), new Color(0.05f,0.02f,0.03f));
            // fleshy cave background
            for(int i=0;i<8;i++){
                float y=80+i*80;
                DrawColoredPolygon(new Vector2[]{new Vector2(0,y),new Vector2(1280,y-30+Mathf.Sin(i)*20),new Vector2(1280,y+80),new Vector2(0,y+60)}, new Color(0.10f+i*0.01f,0.04f,0.05f,1f));
            }
            // organic ribs
            for(int i=0;i<14;i++){
                float x=40+i*95;
                DrawBezier(new Vector2(x,0), new Vector2(x+40,200), new Vector2(x-20,450), new Vector2(x+30,720), new Color(0.28f,0.08f,0.10f,0.7f), 5f);
                DrawBezier(new Vector2(x+10,0), new Vector2(x+50,220), new Vector2(x-10,470), new Vector2(x+40,720), new Color(0.45f,0.12f,0.14f,0.25f), 2f);
            }
            // meat masses
            DrawBlob(new Vector2(220,560), 220, 90, new Color(0.30f,0.08f,0.10f));
            DrawBlob(new Vector2(980,600), 260, 110, new Color(0.26f,0.07f,0.09f));
            DrawBlob(new Vector2(640,120), 180, 70, new Color(0.24f,0.06f,0.08f));
            // veins/pulses
            for(int i=0;i<10;i++){
                float a=_t*1.5f+i;
                Vector2 p=new Vector2(120+i*110, 220+Mathf.Sin(a)*50);
                Vector2 q=p+new Vector2(80, 100+Mathf.Cos(a*0.8f)*40);
                DrawLine(p,q,new Color(0.75f,0.18f,0.22f,0.35f),3f);
                DrawCircle(q,4+Mathf.Sin(_t*3f+i)*1.5f,new Color(0.9f,0.25f,0.25f,0.35f));
            }
            // wet highlights
            for(int i=0;i<50;i++){
                float px=(i*131%1280); float py=(i*73%720);
                DrawCircle(new Vector2(px,py),1.5f,new Color(1f,0.6f,0.6f,0.06f));
            }
            DrawRect(new Rect2(0,0,1280,720), new Color(0.2f,0.0f,0.02f,0.15f));
            DrawString(ThemeDB.FallbackFont, new Vector2(24,32), "P1: CARRION / ORGANICO HORROR", HorizontalAlignment.Left, -1, 18, new Color(0.95f,0.7f,0.7f,0.8f));
        }
        private void DrawBlob(Vector2 c, float rx, float ry, Color col)
        {
            int n=28; var pts=new Vector2[n];
            for(int i=0;i<n;i++){ float a=i/(float)n*Mathf.Tau; float wob=1f+Mathf.Sin(a*4+i)*0.12f+Mathf.Sin(_t+a*2)*0.03f; pts[i]=c+new Vector2(Mathf.Cos(a)*rx*wob, Mathf.Sin(a)*ry*wob); }
            DrawColoredPolygon(pts,col);
            var inner=new Vector2[n]; for(int i=0;i<n;i++){ float a=i/(float)n*Mathf.Tau; inner[i]=c+new Vector2(Mathf.Cos(a)*rx*0.65f, Mathf.Sin(a)*ry*0.6f); }
            DrawColoredPolygon(inner,new Color(col.R+0.08f,col.G+0.03f,col.B+0.03f,1f));
        }
        private void DrawBezier(Vector2 a, Vector2 c1, Vector2 c2, Vector2 b, Color color, float w)
        {
            Vector2 prev=a; for(int i=1;i<=24;i++){ float t=i/24f; float u=1-t; Vector2 p=u*u*u*a + 3*u*u*t*c1 + 3*u*t*t*c2 + t*t*t*b; DrawLine(prev,p,color,w); prev=p; }
        }
    }
}
