# YMH219 - Flappy Bird Benzeri Masaüstü Oyunu

Windows Forms üzerinde `Timer` ile oyun döngüsü ve klavye olayları kullanılarak geliştirilmiş Flappy Bird benzeri bir oyun. Oyun kuralları (`GameEngine`) arayüzden ayrılmış; kuş ve engeller ayrı sınıflar olarak modellenmiştir.

## Kullanılan Teknolojiler

- C# / .NET 8
- Windows Forms (`Panel` üzerinde GDI+ ile çizim, çift tamponlama)
- `System.Windows.Forms.Timer` (≈60 FPS oyun döngüsü)
- Harici NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma

1. Visual Studio 2022 (17.8 veya üstü) ve **.NET 8 SDK** kurulu olmalıdır ("Masaüstü .NET geliştirme" iş yükü).
2. Depoyu klonlayın:
   ```bash
   git clone https://github.com/MelihAhmetKocaman/YMH219-FlappyBird.git
   ```
3. `FlappyBird.sln` dosyasını Visual Studio ile açın.
4. `F5` ile derleyip çalıştırın. (Komut satırından: `dotnet run --project FlappyBird`)

## Temel Özellikler

- **SPACE / W / fare tıklaması:** kuş yukarı zıplar; yer çekimi ile aşağı iner (`KeyDown` / `KeyUp` olayları; tuş basılı tutulunca tekrar zıplamaz).
- Ekranda aynı anda **3 engel** sağdan sola hareket eder; ekrandan çıkan engel yeni rastgele boşlukla en sağa taşınır (nesne yeniden kullanımı).
- Engele veya zemine çarpınca oyun durur, **GAME OVER** ekranı skor ve en yüksek skorla gösterilir.
- Her geçilen engel **+1 skor**.
- **Yeni Oyun** butonu ve oyun bitince **R / Enter** ile yeniden başlatma.
- **P** ile duraklatma / devam.
- Skor, en yüksek skor, seviye, hız ve durum üst bilgi çubuğunda gösterilir.
- *İsteğe bağlı geliştirmeler:* en yüksek skor dosyada saklanır (`%LOCALAPPDATA%\YMH219-FlappyBird\highscore.txt`), her 5 puanda seviye ve hız artar, Kolay/Normal/Zor zorluk seçimi.

## Proje Yapısı (Sınıflar)

```
FlappyBird/
├── Program.cs              // Giriş noktası
├── MainForm.cs             // Form, Timer, klavye olayları, üst bilgi çubuğu
├── GamePanel.cs            // Oyun alanının çizimi (double buffered Panel)
├── Game/
│   ├── GameEngine.cs       // Oyun kuralları: hareket, çarpışma, skor, seviye, hız
│   ├── GameEnums.cs        // GameStatus, Difficulty
│   └── HighScoreStore.cs   // En yüksek skoru dosyaya yazma/okuma
└── Models/
    ├── Bird.cs             // Kuş: konum, hız, yer çekimi, Flap()
    └── Pipe.cs             // Engel çifti: hareket, yeniden konumlama, çarpışma
```

## Ekran Görüntüleri

| | |
|---|---|
| ![Ekran görüntüsü 1](docs/screenshots/ekran1.png) | ![Ekran görüntüsü 2](docs/screenshots/ekran2.png) |

*Ekran 1: oyun sırasında skor ve hareket eden engeller — Ekran 2: Game Over ekranı.*

## Bilinen Sınırlamalar / Geliştirme Notları

- Ses efekti eklenmemiştir.
- Oyun alanı sabit boyuttadır (480x640); pencere boyutlandırılamaz.
- Çarpışma kontrolü dikdörtgen tabanlıdır (kuşun çarpışma kutusu, çizimden 4 px küçük tutulmuştur).

## Öğrenci

- **Ad Soyad:** Melih Ahmet Kocaman
- **Öğrenci No:** 250541088
- **Ders:** Nesne Tabanlı Programlama (YMH 219) — Fırat Üniversitesi

