using Godot;

namespace EcosIAArtLab.Shared
{
    public partial class ProceduralPlayer : Node2D
    {
        [Export] public int Phase = 0; // 0 larva 1 fusion 2 biomech
        [Export] public Color Flesh = new Color(0.78f, 0.24f, 0.28f);
        [Export] public Color FleshDark = new Color(0.34f, 0.10f, 0.14f);
        [Export] public Color Glow = new Color(0.35f, 0.95f, 0.82f);
        [Export] public bool Silhouette = false;
        private float _t;

        public override void _Process(double delta) { _t += (float)delta; QueueRedraw(); }

        public override void _Draw()
        {
            float t = _t;
            Color f = Silhouette ? new Color(0.02f,0.02f,0.03f) : Flesh;
            Color fd = Silhouette ? new Color(0.01f,0.01f,0.02f) : FleshDark;
            Color g = Silhouette ? new Color(0,0,0,0) : Glow;
            DrawEllipse(new Vector2(0, 18), 18, 5, new Color(0,0,0,0.25f));
            if (Phase == 0) DrawLarva(f, fd, t);
            else if (Phase == 1) DrawFusion(f, fd, g, t);
            else DrawBiomech(f, fd, g, t);
        }

        private void DrawLarva(Color f, Color fd, float t)
        {
            Vector2 c = new Vector2(0, 6);
            float s = 1f + Mathf.Sin(t*6f)*0.04f;
            DrawEllipse(c, 18*s, 11/s, fd);
            DrawEllipse(c+new Vector2(-2,-2), 14*s, 8/s, f);
            DrawEllipse(c+new Vector2(-5,-4), 5, 3, new Color(1,0.7f,0.7f, Silhouette?0f:0.18f));
            for(int i=0;i<6;i++){
                float a=Mathf.Pi*0.4f + i*0.25f; float w=Mathf.Sin(t*7f+i)*6f;
                Vector2 r=c+new Vector2(Mathf.Cos(a)*10, Mathf.Sin(a)*5);
                Vector2 tip=r+new Vector2(Mathf.Cos(a)*(18+i*2)+w, Mathf.Sin(a)*(14+i*2));
                DrawLine(r,tip,fd,2.4f-i*0.2f);
            }
            if(!Silhouette){
                DrawCircle(c+new Vector2(6, -1), 3.2f, new Color(0.15f,0.07f,0.08f));
                DrawCircle(c+new Vector2(6.8f,-1.3f), 1.8f, new Color(0.98f,0.86f,0.45f));
                DrawCircle(c+new Vector2(7.2f,-1.5f),0.7f,new Color(0.1f,0.05f,0.05f));
                DrawCircle(c+new Vector2(-3,2),2.2f,new Color(1f,0.35f,0.35f,0.35f));
            }
        }

        private void DrawFusion(Color f, Color fd, Color glow, float t)
        {
            float sway=Mathf.Sin(t*2.2f)*2.5f;
            Vector2 hip=new Vector2(sway,8);
            Limb(hip+new Vector2(-5,4), hip+new Vector2(-8,14), hip+new Vector2(-7,24), fd,f,4.5f);
            Limb(hip+new Vector2(5,4), hip+new Vector2(8,14), hip+new Vector2(7,24), fd,f,4.5f);
            DrawEllipse(hip+new Vector2(0,-8), 11, 15, fd);
            DrawEllipse(hip+new Vector2(-1,-9), 8.5f, 12, f);
            for(int i=0;i<4;i++) DrawLine(hip+new Vector2(-6,-15+i*4), hip+new Vector2(4,-14+i*4), new Color(0.9f,0.84f,0.74f, Silhouette?0f:0.8f),1.4f);
            if(!Silhouette){ DrawCircle(hip+new Vector2(1,-4),3.2f,new Color(0.95f,0.28f,0.3f,0.85f)); DrawCircle(hip+new Vector2(1,-4),1.3f,new Color(1f,0.7f,0.6f,0.8f)); }
            Limb(hip+new Vector2(-9,-12), hip+new Vector2(-16,-3), hip+new Vector2(-20,6), fd,f,3.8f);
            Limb(hip+new Vector2(9,-12), hip+new Vector2(16,-4), hip+new Vector2(22,2), fd,f,3.8f);
            Vector2 head=hip+new Vector2(sway*0.3f,-28);
            DrawEllipse(head, 9, 10, fd); DrawEllipse(head+new Vector2(-1,-1),7,8,f);
            if(!Silhouette){ DrawCircle(head+new Vector2(3,-2),2.4f,new Color(0.98f,0.86f,0.42f)); DrawCircle(head+new Vector2(3.5f,-2),0.9f,new Color(0.1f,0.05f,0.05f)); DrawCircle(head+new Vector2(-3,2),1.6f,new Color(0.95f,0.45f,0.25f,0.8f)); }
            DrawRect(new Rect2(hip.X+4, hip.Y-14, 5, 8), new Color(0.55f,0.58f,0.62f, Silhouette?0f:0.9f));
            if(!Silhouette) DrawArc(hip+new Vector2(0,-8), 20, 0, Mathf.Tau, 28, new Color(1f,0.4f,0.3f,0.08f), 1.5f);
        }

        private void DrawBiomech(Color f, Color fd, Color glow, float t)
        {
            DrawFusion(f,fd,glow,t);
            if(Silhouette) return;
            Vector2 hip=new Vector2(Mathf.Sin(t*2.2f)*2.5f,8);
            DrawRect(new Rect2(hip.X-12, hip.Y-18, 24, 20), new Color(0.24f,0.27f,0.32f,0.82f));
            DrawRect(new Rect2(hip.X+12, hip.Y-16, 10, 22), new Color(0.62f,0.66f,0.72f,0.95f));
            DrawLine(hip+new Vector2(17,-8), hip+new Vector2(30,0), glow, 2.4f);
            DrawCircle(hip+new Vector2(30,0),2.2f,glow);
            DrawRect(new Rect2(hip.X-12, hip.Y+10, 8, 14), new Color(0.56f,0.6f,0.66f,0.95f));
            DrawRect(new Rect2(hip.X+4, hip.Y+10, 8, 14), new Color(0.56f,0.6f,0.66f,0.95f));
            DrawCircle(hip+new Vector2(0,-6), 5f, new Color(0.08f,0.18f,0.18f,0.95f));
            DrawCircle(hip+new Vector2(0,-6), 2.8f, glow);
            DrawCircle(hip+new Vector2(3,-30), 4.2f, new Color(0.2f,0.24f,0.28f,0.95f));
            DrawCircle(hip+new Vector2(3,-30), 2f, glow);
            DrawLine(hip+new Vector2(-18,2), hip+new Vector2(-34,10+Mathf.Sin(t*8f)*4f), glow, 2.2f);
        }

        private void Limb(Vector2 a, Vector2 b, Vector2 c, Color dark, Color mid, float w)
        { DrawLine(a,b,dark,w); DrawLine(b,c,dark,w-0.8f); DrawLine(a,b,mid,Mathf.Max(1f,w-1.8f)); DrawLine(b,c,mid,Mathf.Max(1f,w-2.4f)); }

        private void DrawEllipse(Vector2 center, float rx, float ry, Color color)
        {
            int steps=22; var pts=new Vector2[steps];
            for(int i=0;i<steps;i++){ float a=i/(float)steps*Mathf.Tau; pts[i]=center+new Vector2(Mathf.Cos(a)*rx, Mathf.Sin(a)*ry); }
            DrawColoredPolygon(pts, color);
        }
    }
}
