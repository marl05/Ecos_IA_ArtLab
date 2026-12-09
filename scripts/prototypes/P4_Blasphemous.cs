using Godot;

namespace EcosIAArtLab.Prototypes
{
    public partial class P4_Blasphemous : Node2D
    {
        private float _t;
        public override void _Process(double delta){ _t+=(float)delta; QueueRedraw(); }
        public override void _Draw()
        {
            DrawRect(new Rect2(0,0,1280,720), new Color(0.05f,0.04f,0.05f));
            // gothic vertical background
            for(int i=0;i<7;i++){
                float x=80+i*170;
                DrawRect(new Rect2(x,80,90,520), new Color(0.09f,0.08f,0.1f));
                DrawPolygon(new Vector2[]{new Vector2(x,80),new Vector2(x+45,20),new Vector2(x+90,80)}, new Color[]{new Color(0.12f,0.1f,0.12f),new Color(0.12f,0.1f,0.12f),new Color(0.12f,0.1f,0.12f)});
                DrawRect(new Rect2(x+25,180,40,120), new Color(0.16f,0.06f,0.08f,0.6f));
                DrawArc(new Vector2(x+45,180), 20, Mathf.Pi, Mathf.Tau, 16, new Color(0.6f,0.2f,0.2f,0.4f),2f);
            }
            // floor
            DrawRect(new Rect2(0,560,1280,160), new Color(0.08f,0.07f,0.08f));
            for(int x=0;x<1280;x+=80){ DrawLine(new Vector2(x,560), new Vector2(x-40,720), new Color(0.18f,0.16f,0.18f,0.4f),2f); }
            // organic banners/membranes
            for(int i=0;i<5;i++){
                float x=180+i*220; float sway=Mathf.Sin(_t*1.2f+i)*8f;
                DrawColoredPolygon(new Vector2[]{new Vector2(x,120),new Vector2(x+50,120),new Vector2(x+40+sway,320),new Vector2(x+10+sway,320)}, new Color(0.38f,0.08f,0.1f,0.85f));
                DrawLine(new Vector2(x+25,120), new Vector2(x+25+sway,320), new Color(0.7f,0.2f,0.2f,0.3f),1.5f);
            }
            // altar/machine hybrid
            DrawRect(new Rect2(540,380,200,180), new Color(0.12f,0.11f,0.12f));
            DrawRect(new Rect2(560,340,160,40), new Color(0.16f,0.14f,0.15f));
            DrawCircle(new Vector2(640,300), 46, new Color(0.14f,0.06f,0.08f));
            DrawCircle(new Vector2(640,300), 34, new Color(0.55f,0.12f,0.14f,0.8f));
            DrawCircle(new Vector2(640,300), 18, new Color(0.95f,0.35f,0.25f,0.5f+Mathf.Sin(_t*2f)*0.1f));
            // candles/lights
            for(int i=0;i<8;i++){ float x=120+i*150; float f=(Mathf.Sin(_t*4f+i*2f)+1f)*0.5f; DrawRect(new Rect2(x,520,6,40), new Color(0.25f,0.22f,0.2f)); DrawCircle(new Vector2(x+3,515), 6+f*3, new Color(1f,0.55f,0.2f,0.08f)); DrawCircle(new Vector2(x+3,515), 3, new Color(1f,0.75f,0.35f,0.8f)); }
            // gold accents
            DrawRect(new Rect2(0,555,1280,5), new Color(0.55f,0.42f,0.18f,0.35f));
            DrawString(ThemeDB.FallbackFont, new Vector2(24,32), "P4: BLASPHEMOUS / GOTICO BIOMECANICO", HorizontalAlignment.Left, -1, 18, new Color(0.95f,0.78f,0.55f,0.8f));
        }
    }
}
