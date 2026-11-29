namespace FlappyBird.Models;

/// <summary>
/// Üst ve alt borudan oluşan bir engel çifti. Aradaki boşluktan kuşun geçmesi gerekir.
/// </summary>
public class Pipe
{
    public float X { get; private set; }
    public int Width { get; }

    /// <summary>Boşluğun üst kenarının Y koordinatı.</summary>
    public int GapY { get; private set; }

    /// <summary>Boşluğun yüksekliği.</summary>
    public int GapHeight { get; private set; }

    /// <summary>Kuş bu engeli geçti mi? (Skorun bir kez artması için kullanılır.)</summary>
    public bool Passed { get; set; }

    public Pipe(float x, int width, int gapY, int gapHeight)
    {
        Width = width;
        Reposition(x, gapY, gapHeight);
    }

    public bool IsOffScreen => X + Width < 0;

    public RectangleF TopRect => new RectangleF(X, 0, Width, GapY);

    public RectangleF GetBottomRect(int groundY)
    {
        int top = GapY + GapHeight;
        return new RectangleF(X, top, Width, groundY - top);
    }

    /// <summary>Engeli sola doğru hareket ettirir.</summary>
    public void Move(float speed)
    {
        X -= speed;
    }

    /// <summary>Ekrandan çıkan engeli yeni bir konuma taşır (nesne yeniden kullanılır).</summary>
    public void Reposition(float newX, int gapY, int gapHeight)
    {
        X = newX;
        GapY = gapY;
        GapHeight = gapHeight;
        Passed = false;
    }

    public bool CollidesWith(RectangleF box, int groundY)
    {
        return box.IntersectsWith(TopRect) || box.IntersectsWith(GetBottomRect(groundY));
    }
}
