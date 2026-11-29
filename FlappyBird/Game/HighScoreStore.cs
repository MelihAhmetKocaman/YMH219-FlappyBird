namespace FlappyBird.Game;

/// <summary>
/// En yüksek skoru yerel bir metin dosyasında saklar.
/// Dosya: %LOCALAPPDATA%\YMH219-FlappyBird\highscore.txt
/// </summary>
public class HighScoreStore
{
    private readonly string _filePath;

    public HighScoreStore()
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "YMH219-FlappyBird");
        _filePath = Path.Combine(folder, "highscore.txt");
    }

    public string FilePath => _filePath;

    public int Load()
    {
        try
        {
            if (!File.Exists(_filePath))
                return 0;

            string text = File.ReadAllText(_filePath).Trim();
            return int.TryParse(text, out int score) && score >= 0 ? score : 0;
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            // Dosya okunamazsa oyun yine de çalışmalı
            return 0;
        }
    }

    public bool Save(int score)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_filePath));
            File.WriteAllText(_filePath, score.ToString());
            return true;
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            return false;
        }
    }
}
