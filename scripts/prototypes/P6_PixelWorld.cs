using Godot;

namespace EcosIAArtLab.Prototypes
{
    public partial class P6_PixelWorld : Node2D
    {
        private Texture2D _bg;
        private Texture2D _larva;
        private Texture2D _fusion;
        private Texture2D _biomech;
        private float _t;
        private Vector2 _pLarva = new Vector2(90, 132);
        private Vector2 _pFusion = new Vector2(190, 128);
        private Vector2 _pBiomech = new Vector2(285, 128);

        public override void _Ready()
        {
            TextureFilter = TextureFilterEnum.Nearest;
            _bg = GD.Load<Texture2D>("res://assets/pixel/bg_lab.png");
            _larva = GD.Load<Texture2D>("res://assets/pixel/larva.png");
            _fusion = GD.Load<Texture2D>("res://assets/pixel/fusion.png");
            _biomech = GD.Load<Texture2D>("res://assets/pixel/biomech.png");
        }

        public override void _Process(double delta)
        {
            _t += (float)delta;
            float spd = 25f * (float)delta;
            if (Input.IsKeyPressed(Key.A)) { _pLarva.X -= spd; _pFusion.X -= spd; _pBiomech.X -= spd; }
            if (Input.IsKeyPressed(Key.D)) { _pLarva.X += spd; _pFusion.X += spd; _pBiomech.X += spd; }
            QueueRedraw();
        }

        public override void _Draw()
        {
            DrawTextureRect(_bg, new Rect2(0, 0, 320, 180), false);
            // parallax foreground grime
            for (int i = 0; i < 40; i++)
            {
                float x = (i * 37 % 320);
                float y = 150 + (i % 5) * 4;
                DrawRect(new Rect2(x, y, 2, 2), new Color(0.08f, 0.04f, 0.05f, 0.8f));
            }
            // hazard glow
            float pulse = (Mathf.Sin(_t * 2f) + 1f) * 0.5f;
            DrawRect(new Rect2(240, 110, 80, 40), new Color(0.6f, 0.1f, 0.1f, 0.08f + pulse * 0.06f));
            // gate
            DrawRect(new Rect2(238, 78, 4, 58), new Color(0.25f, 0.08f, 0.1f));
            DrawRect(new Rect2(238, 78, 4, 58), new Color(1f, 0.35f, 0.25f, 0.5f), false, 1f);

            // labels
            DrawPixelLabel(new Vector2(8, 8), "ECOS IA - MUNDO PIXEL (PROTOTIPO ARTE)", new Color(0.85f, 0.75f, 0.75f));
            DrawPixelLabel(new Vector2(8, 18), "A/D mover  |  3 fases visibles", new Color(0.6f, 0.65f, 0.65f));

            // entities
            DrawActor(_larva, _pLarva, 1.0f, "LARVA");
            DrawActor(_fusion, _pFusion, 1.0f, "FUSION");
            DrawActor(_biomech, _pBiomech, 1.0f, "BIOMEC");
            // organic veins overlay
            DrawLine(new Vector2(0, 120), new Vector2(60, 118), new Color(0.55f, 0.12f, 0.15f, 0.7f), 1f);
            DrawLine(new Vector2(60, 118), new Vector2(120, 126), new Color(0.55f, 0.12f, 0.15f, 0.7f), 1f);
            DrawCircle(new Vector2(120, 126), 2, new Color(0.8f, 0.2f, 0.2f, 0.5f));
            // scanlines subtle
            for (int y = 0; y < 180; y += 3) DrawLine(new Vector2(0, y), new Vector2(320, y), new Color(0, 0, 0, 0.08f), 1f);
        }

        private void DrawActor(Texture2D tex, Vector2 pos, float scale, string name)
        {
            float bob = Mathf.Sin(_t * 4f + pos.X * 0.05f) * 1.5f;
            Vector2 p = new Vector2(Mathf.Round(pos.X), Mathf.Round(pos.Y + bob));
            DrawTextureRect(tex, new Rect2(p.X - 16, p.Y - 28, 32, 32), false);
            DrawPixelLabel(new Vector2(p.X - 14, p.Y - 34), name, new Color(0.9f, 0.85f,0.8f,0.8f));
        }

        private void DrawPixelLabel(Vector2 pos, string text, Color color)
        {
            DrawString(ThemeDB.FallbackFont, pos + new Vector2(1,1), text, HorizontalAlignment.Left, -1, 8, new Color(0,0,0,0.8f));
            DrawString(ThemeDB.FallbackFont, pos, text, HorizontalAlignment.Left, -1, 8, color);
        }
    }
}
