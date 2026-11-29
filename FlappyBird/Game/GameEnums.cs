namespace FlappyBird.Game;

/// <summary>Oyunun o anki durumu.</summary>
public enum GameStatus
{
    Ready,      // Başlamayı bekliyor
    Running,    // Oynanıyor
    Paused,     // Duraklatıldı
    GameOver    // Oyun bitti
}

/// <summary>Zorluk seviyesi: başlangıç hızını ve boru boşluğunu belirler.</summary>
public enum Difficulty
{
    Kolay,
    Normal,
    Zor
}
