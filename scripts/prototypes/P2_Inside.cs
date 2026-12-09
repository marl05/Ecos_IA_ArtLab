using Godot;

namespace EcosIAArtLab.Prototypes
{
    public partial class P2_Inside : Node2D
    {
        private float _t;
        public override void _Process(double delta){ _t+=(float)delta; QueueRedraw(); }
        public override void _Draw()
        {
            DrawRect(new Rect2(0,0,1280,720), new Color(0.04f,0.05f,0.06f));
            // far silhouettes
            for(int i=0;i<12;i++){ float x=i*140; float h=200+(i%4)*80; DrawRect(new Rect2(x,260-h,120,h), new Color(0.06f,0.07f,0.08f)); }
            // ground
            DrawRect(new Rect2(0,420,1280,300), new Color(0.07f,0.08f,0.09f));
            DrawRect(new Rect2(0,420,1280,4), new Color(0.18f,0.2f,0.22f,0.3f));
            // spotlight cones (INSIDE-like)
            DrawLightCone(new Vector2(260,20), 420, new Color(0.85f,0.92f,1.0f,0.08f));
            DrawLightCone(new Vector2(760,20), 520, new Color(0.85f,0.92f,1.0f,0.06f));
            DrawLightCone(new Vector2(1080,20), 360, new Color(1.0f,0.75f,0.55f,0.05f));
            // structures
            DrawRect(new Rect2(0,120,160,300), new Color(0.08f,0.09f,0.1f));
            DrawRect(new Rect2(430,160,60,260), new Color(0.08f,0.09f,0.1f));
            DrawRect(new Rect2(900,100,200,320), new Color(0.08f,0.09f,0.1f));
            // cables
            DrawLine(new Vector2(160,160), new Vector2(430,200), new Color(0.15f,0.16f,0.18f),2f);
            DrawLine(new Vector2(490,180), new Vector2(900,150), new Color(0.15f,0.16f,0.18f),2f);
            // foreground posts
            DrawRect(new Rect2(180,0,20,720), new Color(0.02f,0.02f,0.03f));
            DrawRect(new Rect2(1180,0,24,720), new Color(0.02f,0.02f,0.03f));
            // particles in light
            for(int i=0;i<30;i++){ float px=220+Mathf.Sin(_t*0.2f+i)*140 + (i*17%260); float py=(i*37%420)+60; DrawCircle(new Vector2(px,py),1.5f,new Color(0.9f,0.95f,1f,0.08f)); }
            // danger red eye in distance
            float pulse=(Mathf.Sin(_t*2f)+1f)*0.5f;
            DrawCircle(new Vector2(1040,280), 18+ pulse*6, new Color(1f,0.25f,0.2f,0.06f+pulse*0.05f));
            DrawCircle(new Vector2(1040,280), 5, new Color(1f,0.35f,0.25f,0.5f+pulse*0.3f));
            DrawRect(new Rect2(0,0,1280,720), new Color(0,0,0,0.20f));
            DrawString(ThemeDB.FallbackFont, new Vector2(24,32), "P2: INSIDE / CINEMATICO SILUETAS", HorizontalAlignment.Left, -1, 18, new Color(0.8f,0.86f,0.95f,0.8f));
        }
        private void DrawLightCone(Vector2 top, float h, Color c)
        {
            DrawColoredPolygon(new Vector2[]{ top+new Vector2(-30,0), top+new Vector2(30,0), top+new Vector2(180,h), top+new Vector2(-180,h)}, c);
        }
    }
}
