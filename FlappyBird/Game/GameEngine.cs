using FlappyBird.Models;

namespace FlappyBird.Game;

/// <summary>
/// Oyunun tüm kurallarını ve durumunu yöneten sınıf.
/// Arayüzden bağımsızdır: form yalnızca Update() çağırır ve sonucu çizer.
/// </summary>
public class GameEngine
{
    public const int PipeCount = 3;
    public const int PipeWidth = 70;
    public const int PipeSpacing = 240;
    public const int ScorePerLevel = 5;

    private readonly Random _random = new Random();
    private readonly List<Pipe> _pipes = new List<Pipe>();
    private readonly HighScoreStore _highScoreStore;

    public int Width { get; }
    public int Height { get; }
    public int GroundHeight { get; } = 70;
    public int GroundY => Height - GroundHeight;

    public Bird Bird { get; }
    public IReadOnlyList<Pipe> Pipes => _pipes;

    public GameStatus Status { get; private set; }
    public Difficulty Difficulty { get; set; } = Difficulty.Normal;

    public int Score { get; private set; }
    public int HighScore { get; private set; }
    public bool IsNewHighScore { get; private set; }

    /// <summary>Her 5 puanda bir seviye artar.</summary>
    public int Level => 1 + Score / ScorePerLevel;

    /// <summary>Engellerin kare başına hareket ettiği piksel miktarı.</summary>
    public float Speed { get; private set; }

    public event EventHandler ScoreChanged;
    public event EventHandler GameOver;

    public GameEngine(int width, int height, HighScoreStore highScoreStore)
    {
        Width = width;
        Height = height;
        _highScoreStore = highScoreStore;
        HighScore = _highScoreStore.Load();
        Bird = new Bird(width / 4f, height / 2f);
        Reset();
    }

    private float BaseSpeed => Difficulty switch
    {
        Difficulty.Kolay => 3.0f,
        Difficulty.Zor => 5.0f,
        _ => 4.0f
    };

    private int GapHeight => Difficulty switch
    {
        Difficulty.Kolay => 190,
        Difficulty.Zor => 135,
        _ => 160
    };

    /// <summary>Oyunu başlangıç durumuna getirir (Yeni Oyun).</summary>
    public void Reset()
    {
        Status = GameStatus.Ready;
        Score = 0;
        IsNewHighScore = false;
        Speed = BaseSpeed;
        Bird.Reset(Width / 4f, GroundY / 2f - Bird.Size / 2f);

        _pipes.Clear();
        for (int i = 0; i < PipeCount; i++)
        {
            float x = Width + 100 + i * PipeSpacing;
            _pipes.Add(new Pipe(x, PipeWidth, RandomGapY(), GapHeight));
        }

        ScoreChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Kanat çırpma komutu. Hazır durumdaysa oyunu da başlatır.</summary>
    public void Flap()
    {
        if (Status == GameStatus.GameOver || Status == GameStatus.Paused)
            return;

        if (Status == GameStatus.Ready)
            Status = GameStatus.Running;

        Bird.Flap();
    }

    public void TogglePause()
    {
        if (Status == GameStatus.Running)
            Status = GameStatus.Paused;
        else if (Status == GameStatus.Paused)
            Status = GameStatus.Running;
    }

    /// <summary>Oyun döngüsünün bir adımı. Timer her tetiklendiğinde çağrılır.</summary>
    public void Update()
    {
        if (Status != GameStatus.Running)
            return;

        Bird.Update();

        float rightMostX = _pipes.Max(p => p.X);
        foreach (Pipe pipe in _pipes)
        {
            pipe.Move(Speed);

            // Kuş borunun sağ kenarını geçtiyse skor artar
            if (!pipe.Passed && pipe.X + pipe.Width < Bird.X)
            {
                pipe.Passed = true;
                Score++;
                UpdateSpeed();
                ScoreChanged?.Invoke(this, EventArgs.Empty);
            }

            // Ekrandan çıkan boru en sağdaki borunun arkasına taşınır
            if (pipe.IsOffScreen)
            {
                pipe.Reposition(rightMostX + PipeSpacing, RandomGapY(), GapHeight);
                rightMostX = pipe.X;
            }
        }

        if (CheckCollision())
            EndGame();
    }

    private bool CheckCollision()
    {
        RectangleF box = Bird.HitBox;

        if (box.Bottom >= GroundY)
            return true;

        foreach (Pipe pipe in _pipes)
        {
            if (pipe.CollidesWith(box, GroundY))
                return true;
        }

        return false;
    }

    private void UpdateSpeed()
    {
        // Seviye arttıkça hız artar, ama sınırsız artmaz
        Speed = Math.Min(BaseSpeed + (Level - 1) * 0.5f, BaseSpeed + 4f);
    }

    private void EndGame()
    {
        Status = GameStatus.GameOver;

        if (Score > HighScore)
        {
            HighScore = Score;
            IsNewHighScore = true;
            _highScoreStore.Save(HighScore);
        }

        GameOver?.Invoke(this, EventArgs.Empty);
    }

    private int RandomGapY()
    {
        const int margin = 60;
        int max = GroundY - GapHeight - margin;
        return _random.Next(margin, Math.Max(margin + 1, max));
    }
}
