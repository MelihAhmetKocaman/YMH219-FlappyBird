using FlappyBird.Game;

namespace FlappyBird;

/// <summary>
/// Ana form: üst bilgi çubuğu, oyun paneli ve oyun döngüsünü çalıştıran Timer'ı içerir.
/// </summary>
public class MainForm : Form
{
    private const int GameWidth = 480;
    private const int GameHeight = 640;
    private const int TopBarHeight = 44;

    private readonly GameEngine _engine;
    private readonly GamePanel _gamePanel;
    private readonly System.Windows.Forms.Timer _gameTimer;

    private Button _newGameButton;
    private ComboBox _difficultyCombo;
    private Label _statusLabel;

    // Tuş basılı tutulduğunda sürekli zıplamayı engellemek için
    private bool _flapKeyHeld;

    public MainForm()
    {
        Text = "YMH219 - Flappy Bird";
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(GameWidth, GameHeight + TopBarHeight);
        KeyPreview = true; // Tuş olaylarını önce form yakalasın

        _engine = new GameEngine(GameWidth, GameHeight, new HighScoreStore());
        _engine.ScoreChanged += (s, e) => UpdateStatusLabel();
        _engine.GameOver += (s, e) => UpdateStatusLabel();

        BuildTopBar();

        _gamePanel = new GamePanel
        {
            Engine = _engine,
            Location = new Point(0, TopBarHeight),
            Size = new Size(GameWidth, GameHeight)
        };
        _gamePanel.MouseDown += (s, e) => _engine.Flap();
        Controls.Add(_gamePanel);

        // Oyun döngüsü: yaklaşık 60 FPS
        _gameTimer = new System.Windows.Forms.Timer { Interval = 16 };
        _gameTimer.Tick += GameTimer_Tick;
        _gameTimer.Start();

        KeyDown += MainForm_KeyDown;
        KeyUp += MainForm_KeyUp;

        UpdateStatusLabel();
    }

    private void BuildTopBar()
    {
        var topBar = new Panel
        {
            Location = new Point(0, 0),
            Size = new Size(GameWidth, TopBarHeight),
            BackColor = Color.FromArgb(40, 44, 52)
        };

        _newGameButton = new Button
        {
            Text = "Yeni Oyun",
            Location = new Point(8, 9),
            Size = new Size(90, 26),
            BackColor = Color.WhiteSmoke,
            TabStop = false
        };
        _newGameButton.Click += (s, e) => StartNewGame();

        _difficultyCombo = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Location = new Point(106, 10),
            Size = new Size(80, 24),
            TabStop = false
        };
        _difficultyCombo.Items.AddRange(new object[] { Difficulty.Kolay, Difficulty.Normal, Difficulty.Zor });
        _difficultyCombo.SelectedItem = Difficulty.Normal;
        _difficultyCombo.SelectedIndexChanged += DifficultyCombo_SelectedIndexChanged;

        _statusLabel = new Label
        {
            Location = new Point(194, 6),
            Size = new Size(GameWidth - 200, 34),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9, FontStyle.Regular),
            TextAlign = ContentAlignment.MiddleLeft
        };

        topBar.Controls.Add(_newGameButton);
        topBar.Controls.Add(_difficultyCombo);
        topBar.Controls.Add(_statusLabel);
        Controls.Add(topBar);
    }

    private void GameTimer_Tick(object sender, EventArgs e)
    {
        _engine.Update();
        _gamePanel.Invalidate();
        UpdateStatusLabel();
    }

    private void MainForm_KeyDown(object sender, KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            case Keys.Space:
            case Keys.W:
                if (!_flapKeyHeld)
                {
                    _flapKeyHeld = true;
                    _engine.Flap();
                }
                e.SuppressKeyPress = true; // Odaktaki buton/combobox tuşu almasın
                break;

            case Keys.P:
                _engine.TogglePause();
                UpdateStatusLabel();
                e.SuppressKeyPress = true;
                break;

            case Keys.R:
            case Keys.Enter:
                if (_engine.Status == GameStatus.GameOver)
                    StartNewGame();
                e.SuppressKeyPress = true;
                break;
        }
    }

    private void MainForm_KeyUp(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Space || e.KeyCode == Keys.W)
            _flapKeyHeld = false;
    }

    private void DifficultyCombo_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_difficultyCombo.SelectedItem is Difficulty difficulty)
        {
            _engine.Difficulty = difficulty;
            StartNewGame();
        }
    }

    private void StartNewGame()
    {
        _engine.Reset();
        UpdateStatusLabel();
        ActiveControl = null; // Odağı butondan al ki SPACE butona basmasın
        _gamePanel.Invalidate();
    }

    private void UpdateStatusLabel()
    {
        string state = _engine.Status switch
        {
            GameStatus.Ready => "Hazır",
            GameStatus.Running => "Oynanıyor",
            GameStatus.Paused => "Duraklatıldı",
            GameStatus.GameOver => "Oyun bitti",
            _ => ""
        };

        string text =
            $"Skor: {_engine.Score}   En Yüksek: {_engine.HighScore}   Seviye: {_engine.Level}\n" +
            $"Hız: {_engine.Speed:0.0}   Durum: {state}";

        // Metin değişmediyse etiketi yeniden çizdirme
        if (_statusLabel.Text != text)
            _statusLabel.Text = text;
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _gameTimer.Stop();
        base.OnFormClosing(e);
    }
}
