namespace FlappyBird.Models;

/// <summary>
/// Oyuncunun kontrol ettiği kuş. Konum, hız ve yer çekimi bilgisini kendi içinde tutar.
/// </summary>
public class Bird
{
    public float X { get; private set; }
    public float Y { get; private set; }

    /// <summary>Dikey hız (pozitif değer aşağı doğru hareket demektir).</summary>
    public float Velocity { get; private set; }

    public int Size { get; }

    public float Gravity { get; set; } = 0.55f;
    public float FlapStrength { get; set; } = -8.5f;
    public float MaxFallSpeed { get; set; } = 11f;

    public Bird(float x, float y, int size = 34)
    {
        Size = size;
        Reset(x, y);
    }

    /// <summary>Kuşun çizim alanı.</summary>
    public RectangleF Bounds => new RectangleF(X, Y, Size, Size);

    /// <summary>
    /// Çarpışma kontrolünde kullanılan, çizim alanından biraz küçük kutu.
    /// Böylece oyun "kenara değdi" durumlarında daha adil davranır.
    /// </summary>
    public RectangleF HitBox
    {
        get
        {
            RectangleF box = Bounds;
            box.Inflate(-4, -4);
            return box;
        }
    }

    /// <summary>Kuşun çizimde döndürüleceği açı (yükselirken yukarı, düşerken aşağı bakar).</summary>
    public float RotationAngle => Math.Clamp(Velocity * 4f, -30f, 70f);

    public void Reset(float x, float y)
    {
        X = x;
        Y = y;
        Velocity = 0;
    }

    /// <summary>Kanat çırpma: kuşa yukarı doğru anlık hız verir.</summary>
    public void Flap()
    {
        Velocity = FlapStrength;
    }

    /// <summary>Her oyun karesinde çağrılır; yer çekimini uygular ve konumu günceller.</summary>
    public void Update()
    {
        Velocity = Math.Min(Velocity + Gravity, MaxFallSpeed);
        Y += Velocity;

        // Ekranın üstünden çıkmasını engelle
        if (Y < 0)
        {
            Y = 0;
            Velocity = 0;
        }
    }
}
