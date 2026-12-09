using Godot;

namespace EcosIAArtLab.Prototypes
{
    public partial class P5_HybridFinal : Node2D
    {
        private float _t;
        public override void _Process(double delta){ _t+=(float)delta; QueueRedraw(); }
        public override void _Draw()
        {
            DrawRect(new Rect2(0,0,1280,720), new Color(0.03f,0.035f,0.045f));
            // deep parallax city/lab
            DrawLayer(0.0f, 90, new Color(0.06f,0.07f,0.09f), 220);
            DrawLayer(120f, 140, new Color(0.08f,0.09f,0.11f), 260);
            DrawLayer(260f, 90, new Color(0.10f,0.10f,0.13f), 320);
            // floor
            DrawRect(new Rect2(0,500,1280,220), new Color(0.05f,0.06f,0.07f));
            for(int x=0;x<1280;x+=64){ DrawLine(new Vector2(x,500), new Vector2(x-120,720), new Color(0.22f,0.26f,0.32f,0.08f),1f); }
            for(int y=500;y<=720;y+=28){ float k=(y-500)/220f; DrawLine(new Vector2(0,y), new Vector2(1280,y), new Color(0.25f,0.30f,0.36f,0.05f+k*0.05f),1f); }

            // danger wing right
            DrawRect(new Rect2(760,120,520,600), new Color(0.24f,0.06f,0.06f,0.10f));
            for(int i=0;i<10;i++){ float x=780+i*52; DrawLine(new Vector2(x,520), new Vector2(x+30,720), new Color(1f,0.35f,0.2f,0.06f),10f); }
            // safe lab left
            DrawRect(new Rect2(0,120,420,600), new Color(0.08f,0.18f,0.18f,0.06f));

            // structures
            DrawStructure(new Rect2(40,180,180,320), new Color(0.12f,0.14f,0.17f), true);
            DrawStructure(new Rect2(260,220,220,280), new Color(0.11f,0.13f,0.16f), false);
            DrawStructure(new Rect2(520,140,200,360), new Color(0.10f,0.12f,0.15f), false);
            DrawStructure(new Rect2(860,160,160,340), new Color(0.13f,0.10f,0.11f), false);
            DrawStructure(new Rect2(1060,200,180,300), new Color(0.14f,0.10f,0.10f), false);

            // volumetric lights
            LightCone(new Vector2(180,120), 420, new Color(0.45f,0.95f,0.85f,0.07f));
            LightCone(new Vector2(640,100), 500, new Color(0.75f,0.85f,1.0f,0.05f));
            LightCone(new Vector2(1020,120), 520, new Color(1.0f,0.45f,0.30f,0.07f));

            // organic infestation crossing mechanical
            DrawOrganic(new Vector2(0,360), 320, 1, new Color(0.42f,0.12f,0.16f,0.85f));
            DrawOrganic(new Vector2(760,430), 420, -1, new Color(0.48f,0.12f,0.16f,0.75f));
            DrawCable(new Vector2(520,140), new Vector2(620,200), new Vector2(860,190), new Color(0.45f,0.48f,0.54f,0.7f));
            DrawCable(new Vector2(260,220), new Vector2(320,300), new Vector2(520,280), new Color(0.45f,0.48f,0.54f,0.7f));
            DrawCable(new Vector2(900,420), new Vector2(980,480), new Vector2(1120,470), new Color(0.6f,0.2f,0.2f,0.55f));

            // center evolution chamber (hybrid focal point)
            DrawChamber(new Vector2(640,350));
            // gate to danger
            DrawGate(new Rect2(740,420,26,120));

            // foreground frames for depth
            DrawRect(new Rect2(0,0,60,720), new Color(0.01f,0.01f,0.02f,0.65f));
            DrawRect(new Rect2(1220,0,60,720), new Color(0.01f,0.01f,0.02f,0.65f));
            DrawRect(new Rect2(0,640,1280,80), new Color(0.01f,0.01f,0.02f,0.75f));
            DrawRect(new Rect2(0,0,1280,70), new Color(0.01f,0.01f,0.02f,0.55f));

            // labels
            Label(new Vector2(50, 40), "ECOS IA - PROTOTIPO HIBRIDO", new Color(0.85f,0.92f,0.9f,0.85f));
            Label(new Vector2(50, 62), "Carrion(org) + INSIDE(luz) + Scorn(biomec) + Blasphemous(drama) + Valley(escala)", new Color(0.75f,0.78f,0.82f,0.6f));
            Label(new Vector2(70, 150), "SECTOR LARVA", new Color(0.55f,0.95f,0.85f,0.6f));
            Label(new Vector2(980, 150), "ALA PELIGROSA", new Color(1f,0.45f,0.35f,0.7f));
        }

        private void DrawLayer(float xoff, float h, Color c, float ybase)
        {
            for(int i=0;i<9;i++){ float x=xoff+i*150; float bh=h + (i%3)*40; DrawRect(new Rect2(x,ybase-bh,120,bh), c);
                for(int w=0;w<3;w++) for(int r=0;r<5;r++) if(((i+w+r)%3)==0) DrawRect(new Rect2(x+12+w*30,ybase-bh+12+r*28,10,12), new Color(0.8f,0.6f,0.4f,0.04f)); }
        }
        private void DrawStructure(Rect2 r, Color c, bool pods)
        {
            DrawRect(r,c); DrawRect(r,new Color(0.5f,0.58f,0.66f,0.22f),false,1.5f);
            DrawRect(new Rect2(r.Position.X,r.Position.Y,r.Size.X,4), new Color(0.35f,0.4f,0.48f,0.3f));
            if(pods){ for(int i=0;i<2;i++){ var pr=new Rect2(r.Position.X+25+i*70,r.Position.Y+40,50,90); DrawRect(pr,new Color(0.12f,0.2f,0.24f)); DrawRect(pr,new Color(0.45f,0.95f,0.85f,0.25f),false,1.5f);} }
            else { for(int row=0;row<4;row++) for(int col=0;col<3;col++) DrawRect(new Rect2(r.Position.X+14+col*28,r.Position.Y+20+row*34,16,20), new Color(0.2f,0.35f,0.4f,0.08f)); }
        }
        private void LightCone(Vector2 top, float h, Color c){ DrawColoredPolygon(new Vector2[]{top+new Vector2(-30,0),top+new Vector2(30,0),top+new Vector2(180,h),top+new Vector2(-180,h)}, c); }
        private void DrawOrganic(Vector2 start, float len, int dir, Color color){ Vector2 a=start; for(int i=0;i<9;i++){ Vector2 b=a+new Vector2(len/9f, Mathf.Sin(i*0.7f+_t*0.4f)*24f*dir); DrawLine(a,b,color,6f-i*0.4f); DrawCircle(b,4f-i*0.25f,new Color(color,0.7f)); a=b; } }
        private void DrawCable(Vector2 a, Vector2 b, Vector2 c, Color color){ DrawLine(a,b,color,2.5f); DrawLine(b,c,color,2.5f); DrawCircle(b,3,color); }
        private void DrawChamber(Vector2 c)
        {
            DrawEllipse(c, 70, 95, new Color(0.10f,0.14f,0.16f,0.95f));
            DrawEllipse(c, 58, 82, new Color(0.16f,0.28f,0.30f,0.25f));
            DrawArc(c, 72, 0, Mathf.Tau, 40, new Color(0.45f,0.95f,0.85f,0.35f),2f);
            DrawArc(c, 40, 0, Mathf.Tau, 32, new Color(0.45f,0.95f,0.85f,0.18f),1.5f);
            DrawLine(c+new Vector2(-70,0), c+new Vector2(70,0), new Color(0.45f,0.95f,0.85f,0.12f),1f);
            DrawString(ThemeDB.FallbackFont, c+new Vector2(-34,-112), "CAMARA DE FUSION", HorizontalAlignment.Left, -1, 10, new Color(0.6f,0.95f,0.9f,0.8f));
        }
        private void DrawGate(Rect2 r)
        {
            DrawRect(r,new Color(0.10f,0.05f,0.06f,0.98f)); DrawRect(r,new Color(1f,0.35f,0.25f,0.8f),false,2f);
            for(int i=0;i<5;i++){ float y=r.Position.Y+16+i*22; DrawLine(new Vector2(r.Position.X+3,y), new Vector2(r.End.X-3,y), new Color(1f,0.35f,0.25f,0.45f),2f); }
            float p=(Mathf.Sin(_t*2f)+1f)*0.5f; DrawCircle(new Vector2(r.Position.X+13,r.Position.Y+14),4+p*2,new Color(1f,0.25f,0.2f,0.2f+p*0.2f));
            DrawString(ThemeDB.FallbackFont, new Vector2(r.Position.X-22,r.Position.Y-10), "UMBRAL", HorizontalAlignment.Left,-1,9,new Color(1f,0.5f,0.4f,0.9f));
        }
        private void DrawEllipse(Vector2 c,float rx,float ry,Color col){ int n=36; var pts=new Vector2[n]; for(int i=0;i<n;i++){ float a=i/(float)n*Mathf.Tau; pts[i]=c+new Vector2(Mathf.Cos(a)*rx,Mathf.Sin(a)*ry);} DrawColoredPolygon(pts,col);}        private void Label(Vector2 p,string t,Color c){ DrawString(ThemeDB.FallbackFont,p+new Vector2(1,1),t,HorizontalAlignment.Left,-1,12,new Color(0,0,0,0.5f)); DrawString(ThemeDB.FallbackFont,p,t,HorizontalAlignment.Left,-1,12,c);}    }
}
