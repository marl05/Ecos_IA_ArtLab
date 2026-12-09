using Godot;

namespace EcosIAArtLab.Shared
{
    public partial class AtmosFx : Node2D
    {
        [Export] public Color FogColor = new Color(0.6f,0.65f,0.7f,0.03f);
        [Export] public Color DustColor = new Color(0.8f,0.85f,0.9f,0.08f);
        [Export] public int DustCount = 50;
        [Export] public bool Scanlines = true;
        [Export] public float Speed = 1f;
        private float _t;
        public override void _Process(double delta){ _t += (float)delta * Speed; QueueRedraw(); }
        public override void _Draw()
        {
            for(int i=0;i<5;i++){
                float x=(i*320f + _t*10f)%1700f-220f;
                float y=80+i*110f;
                DrawColoredPolygon(new Vector2[]{new Vector2(x,y),new Vector2(x+420,y-30),new Vector2(x+460,y+50),new Vector2(x-20,y+60)}, new Color(FogColor.R,FogColor.G,FogColor.B,FogColor.A*(0.8f+(i%2)*0.4f)));
            }
            for(int i=0;i<DustCount;i++){
                float px=(i*97%1280)+Mathf.Sin(_t*0.35f+i)*22f;
                float py=(i*53%720)+Mathf.Cos(_t*0.25f+i*1.7f)*14f;
                float r=1f+(i%3)*0.7f;
                var c=(i%5==0)? new Color(1f,0.5f,0.4f,DustColor.A*0.7f):DustColor;
                DrawCircle(new Vector2(px,py),r,c);
            }
            if(Scanlines){
                for(int y=0;y<720;y+=5){ float a=(y%10==0)?0.035f:0.015f; DrawLine(new Vector2(0,y),new Vector2(1280,y),new Color(0,0,0,a),1f); }
            }
            DrawRect(new Rect2(0,0,1280,90), new Color(0,0,0,0.22f));
            DrawRect(new Rect2(0,620,1280,100), new Color(0,0,0,0.35f));
        }
    }
}
