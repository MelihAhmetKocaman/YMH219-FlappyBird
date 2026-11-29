using System.Drawing.Drawing2D;
using FlappyBird.Game;
using FlappyBird.Models;

namespace FlappyBird;

/// <summary>
/// Oyun alanını çizen panel. Titreşimi önlemek için çift tamponlama (double buffering) kullanır.
/// Çizim yalnızca GameEngine içindeki verilere bakılarak yapılır.
/// </summary>
public class GamePanel : Panel
{
    private readonly Font _scoreFont = new Font("Segoe UI", 36, FontStyle.Bold);
    private readonly Font _titleFont = new Font("Segoe UI", 28, FontStyle.Bold);
    private readonly Font _infoFont = new Font("Segoe UI", 12, FontStyle.Regular);

    private readonly SolidBrush _pipeBrush = new SolidBrush(Color.FromArgb(76, 175, 80));
    private readonly SolidBrush _pipeCapBrush = new SolidBrush(Color.FromArgb(56, 142, 60));
    private readonly Pen _pipeBorder = new Pen(Color.FromArgb(27, 94, 32), 3);
    private readonly SolidBrush _groundBrush = new SolidBrush(Color.FromArgb(222, 184, 135));
    private readonly SolidBrush _grassBrush = new SolidBrush(Color.FromArgb(124, 179, 66));
    private readonly SolidBrush _overlayBrush = new SolidBrush(Color.FromArgb(150, 0, 0, 0));

    public GameEngine Engine { get; set; }

    public GamePanel()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.UserPaint |
                 ControlStyles.OptimizedDoubleBuffer, true);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Engine == null)
            return;

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        DrawSky(g);
        foreach (Pipe pipe in Engine.Pipes)
            DrawPipe(g, pipe);
        DrawGround(g);
        DrawBird(g, Engine.Bird);
        DrawScore(g);
        DrawOverlay(g);
    }

    private void DrawSky(Graphics g)
    {
        using var sky = new LinearGradientBrush(ClientRectangle,
            Color.FromArgb(112, 197, 206), Color.FromArgb(200, 236, 240), LinearGradientMode.Vertical);
        g.FillRectangle(sky, ClientRectangle);
    }

    private void DrawPipe(Graphics g, Pipe pipe)
    {
        RectangleF top = pipe.TopRect;
        RectangleF bottom = pipe.GetBottomRect(Engine.GroundY);

        g.FillRectangle(_pipeBrush, top);
        g.DrawRectangle(_pipeBorder, top.X, top.Y, top.Width, top.Height);
        g.FillRectangle(_pipeBrush, bottom);
        g.DrawRectangle(_pipeBorder, bottom.X, bottom.Y, bottom.Width, bottom.Height);

        // Boru ağızları (biraz daha geniş kapaklar)
        const int capHeight = 22;
        var topCap = new RectangleF(top.X - 5, top.Bottom - capHeight, top.Width + 10, capHeight);
        var bottomCap = new RectangleF(bottom.X - 5, bottom.Y, bottom.Width + 10, capHeight);
        g.FillRectangle(_pipeCapBrush, topCap);
        g.DrawRectangle(_pipeBorder, topCap.X, topCap.Y, topCap.Width, topCap.Height);
        g.FillRectangle(_pipeCapBrush, bottomCap);
        g.DrawRectangle(_pipeBorder, bottomCap.X, bottomCap.Y, bottomCap.Width, bottomCap.Height);
    }

    private void DrawGround(Graphics g)
    {
        g.FillRectangle(_groundBrush, 0, Engine.GroundY, Width, Engine.GroundHeight);
        g.FillRectangle(_grassBrush, 0, Engine.GroundY, Width, 14);
    }

    private static void DrawBird(Graphics g, Bird bird)
    {
        RectangleF b = bird.Bounds;
        GraphicsState state = g.Save();

        // Kuşu kendi merkezi etrafında döndür
        g.TranslateTransform(b.X + b.Width / 2, b.Y + b.Height / 2);
        g.RotateTransform(bird.RotationAngle);

        float half = bird.Size / 2f;
        var body = new RectangleF(-half, -half, bird.Size, bird.Size);
        g.FillEllipse(Brushes.Gold, body);
        g.DrawEllipse(Pens.DarkOrange, body);

        // Kanat
        g.FillEllipse(Brushes.Orange, -half + 3, 0, half, half * 0.7f);
        // Göz
        g.FillEllipse(Brushes.White, half * 0.15f, -half * 0.7f, half * 0.7f, half * 0.7f);
        g.FillEllipse(Brushes.Black, half * 0.45f, -half * 0.5f, half * 0.3f, half * 0.3f);
        // Gaga
        PointF[] beak =
        {
            new PointF(half * 0.6f, -half * 0.05f),
            new PointF(half * 1.35f, half * 0.15f),
            new PointF(half * 0.6f, half * 0.4f)
        };
        g.FillPolygon(Brushes.OrangeRed, beak);

        g.Restore(state);
    }

    private void DrawScore(Graphics g)
    {
        if (Engine.Status == GameStatus.Ready)
            return;

        string text = Engine.Score.ToString();
        SizeF size = g.MeasureString(text, _scoreFont);
        float x = (Width - size.Width) / 2;
        g.DrawString(text, _scoreFont, Brushes.Black, x + 2, 32);
        g.DrawString(text, _scoreFont, Brushes.White, x, 30);
    }

    private void DrawOverlay(Graphics g)
    {
        switch (Engine.Status)
        {
            case GameStatus.Ready:
                DrawCenteredBox(g, "FLAPPY BIRD",
                    "Başlamak ve zıplamak için SPACE / W / fare tıklaması\nDuraklatmak için P");
                break;
            case GameStatus.Paused:
                DrawCenteredBox(g, "DURAKLATILDI", "Devam etmek için P");
                break;
            case GameStatus.GameOver:
                string info = $"Skor: {Engine.Score}    En Yüksek: {Engine.HighScore}";
                if (Engine.IsNewHighScore)
                    info += "\nYENİ REKOR!";
                info += "\n\nYeniden başlamak için R / Enter veya 'Yeni Oyun'";
                DrawCenteredBox(g, "GAME OVER", info);
                break;
        }
    }

    private void DrawCenteredBox(Graphics g, string title, string info)
    {
        var box = new RectangleF(30, Height / 2f - 120, Width - 60, 220);
        g.FillRectangle(_overlayBrush, box);

        using var format = new StringFormat { Alignment = StringAlignment.Center };
        g.DrawString(title, _titleFont, Brushes.White, new RectangleF(box.X, box.Y + 20, box.Width, 50), format);
        g.DrawString(info, _infoFont, Brushes.White, new RectangleF(box.X + 10, box.Y + 85, box.Width - 20, 130), format);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _scoreFont.Dispose();
            _titleFont.Dispose();
            _infoFont.Dispose();
            _pipeBrush.Dispose();
            _pipeCapBrush.Dispose();
            _pipeBorder.Dispose();
            _groundBrush.Dispose();
            _grassBrush.Dispose();
            _overlayBrush.Dispose();
        }
        base.Dispose(disposing);
    }
}
