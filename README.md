# YMH219-FlappyBird — Flappy Bird Benzeri Masaüstü Oyunu

Windows Forms ile geliştirilmiş, Flappy Bird benzeri bir masaüstü oyunu. Kuş klavye veya fare ile
zıplatılır ve yer çekimiyle aşağı düşer. Sağdan sola gelen boruların arasından geçtikçe skor artar.
Boruya veya zemine çarpınca oyun biter.

Projede `Timer` ile oyun döngüsü kurulur ve `PictureBox` kontrolleri çalışma zamanında hareket ettirilir.
Çarpışma kontrolü ve oyun durumu nesne tabanlı bir yapıyla yönetilir.

> **Ders:** Nesne Tabanlı Programlama (YMH 219) · Ek Uygulama Ödevi
> **Öğrenci:** Ömer Akhan — 250541123

---

## Kullanılan Teknolojiler

| Teknoloji | Kullanım amacı |
|---|---|
| C# / .NET 8 (`net8.0-windows`) | Uygulama dili ve çalışma ortamı |
| Windows Forms | Form, `PictureBox`, `Panel`, `Label`, `ComboBox`, `Button` |
| `System.Windows.Forms.Timer` | 20 ms aralıklı oyun döngüsü (~50 FPS) |
| `KeyDown` / `ProcessCmdKey`, `MouseDown` | Klavye ve fare olayları |
| `System.Drawing` (GDI+) | Kuş, boru ve zemin görsellerinin kodla çizilmesi |
| `System.IO` (`StreamReader` / `StreamWriter`) | En yüksek skorun dosyada saklanması |

**Harici NuGet paketi veya resim dosyası kullanılmamıştır.** Görsellerin hepsi kodla çizilir.

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11, [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).
Visual Studio 2022 veya VS Code kullanılabilir.

**Visual Studio ile:**
1. `git clone https://github.com/omerakhan01/YMH219-FlappyBird.git`
2. `FlappyBird.sln` dosyasını açın, başlangıç projesi **FlappyBird** olsun ve **F5** ile çalıştırın.

**Komut satırı ile:**
```bash
dotnet run --project FlappyBird
```

**Testler** (oyun mantığı testleri Windows gerektirmez):
```bash
dotnet run --project FlappyBird.Tests
```

## Nasıl Oynanır

| Tuş | İşlev |
|---|---|
| `SPACE`, `↑`, `W` veya sol tık | Zıpla / oyunu başlat |
| `P` veya `ESC` | Duraklat / devam et |
| `R` | Yeni oyun |
| `ENTER` | Game Over ekranında yeniden başlat |

## Uygulamanın Temel Özellikleri

- **Yer çekimi ve zıplama.** Her tick'te yer çekimi kuşun hızına, hız da konumuna eklenir. Zıplama kuşa yukarı yönlü anlık hız verir. Kuşun kanadı zıplarken yukarı kalkar.
- **İki engel (boru çifti).** Engeller sağdan sola hareket eder. Ekrandan çıkan engel en sağdaki engelin arkasına, yeni ve rastgele bir boşluk yüksekliğiyle yeniden konumlandırılır.
- **Adil engel üretimi.** Ardışık iki engelin boşlukları arasındaki fark sınırlandırılmıştır (`MaxGapShift`). Bu sayede yüksek hızda geçilmesi imkânsız engel dizileri oluşmaz.
- **Çarpışma kontrolü.** Kuşun biraz küçültülmüş çarpışma kutusu (`HitBox`) borularla `Rectangle.IntersectsWith` ile karşılaştırılır. Zemine çarpmak da oyunu bitirir.
- **Skor.** Kuş bir engelin sağ kenarını geçince skor bir artar. Her engel yalnızca bir kez sayılır.
- **Game Over ekranı.** Skor, seviye ve rekor bilgisiyle gösterilir. "Yeniden Başlat" butonu veya `ENTER`/`R` ile yeni oyun başlar.
- **Durum yönetimi.** `GameState` (Ready, Playing, Paused, GameOver) ile oyunun hangi aşamada olduğu takip edilir. Pencere odağı kaybedince oyun otomatik duraklar.
- **İsteğe bağlı geliştirmeler:**
  - **En yüksek skor dosyada saklanır.** `%AppData%\YMH219-FlappyBird\highscore.txt` dosyasında her zorluk için ayrı tutulur.
  - **Seviye ilerledikçe hız artar.** Belirli sayıda puanda bir seviye atlanır, engeller hızlanır ve üst bir hız sınırı vardır.
  - **Farklı zorluk seviyeleri.** Kolay, Normal ve Zor seçenekleri yer çekimini, hızı ve boşluk genişliğini değiştirir.

## Ekran Görüntüleri

**Oyun sırasında.** Skor 8, seviye 2'ye geçilmiş ve hız 3.5'ten 4.0'a çıkmış.

![Oyun](docs/screenshots/01-oyun.png)

**Game Over.** Kuş zemine çarptı, yeni rekor dosyaya kaydedildi.

![Game Over](docs/screenshots/02-game-over.png)

**Başlangıç ekranı.**

![Başlangıç](docs/screenshots/03-baslangic.png)

## Proje Yapısı ve Sınıf Tasarımı

```
YMH219-FlappyBird/
├── FlappyBird.sln
├── FlappyBird/                     # Windows Forms uygulaması
│   ├── Program.cs
│   ├── Game/                       # Arayüzden bağımsız oyun mantığı
│   │   ├── GameEngine.cs           # Oyun döngüsü adımı, skor, seviye, çarpışma, durum
│   │   ├── Bird.cs                 # Kuş: konum, hız, yer çekimi, zıplama
│   │   ├── PipePair.cs             # Üst + alt boru, hareket ve çarpışma dikdörtgenleri
│   │   ├── Difficulty.cs           # Zorluk enum'ı ve GameSettings (oyun ayarları)
│   │   └── HighScoreStore.cs       # Rekorların dosyaya kaydı / okunması
│   └── Forms/
│       ├── MainForm.cs             # Timer, tuş/fare olayları, kontrolleri hareket ettirme
│       ├── MainForm.Designer.cs
│       ├── GamePanel.cs            # Titremeyi azaltan çift tamponlu panel
│       └── Sprites.cs              # Kuş/boru/zemin çizimleri
├── FlappyBird.Tests/               # Oyun mantığı testleri (18 test)
└── docs/screenshots/
```

- **`GameEngine`.** Oyunun tüm kurallarını içerir. Form her `Timer.Tick`'te yalnızca `Tick()` çağırır ve sonucu ekrana yansıtır. `ScoreChanged`, `LevelChanged` ve `GameOver` olaylarıyla arayüzü bilgilendirir.
- **`Bird` / `PipePair`.** Her nesne kendi konumunu ve hareketini yönetir (kapsülleme). Konum ve hız gibi özellikler dışarıdan yalnızca okunabilir.
- **`GameSettings`.** Hız, yer çekimi ve boşluk gibi değerler tek bir yerde toplanmıştır. Zorluk seviyesi bu sınıfla belirlenir.
- **`MainForm`.** Arayüz katmanıdır. Oyun kuralı içermez ve motorun durumunu `PictureBox` konumlarına aktarır.

## Bilinen Sınırlamalar / Geliştirme Notları

- Windows Forms kullandığı için oyun yalnızca **Windows**'ta çalışır. Test projesi her platformda çalışır.
- Ses efekti eklenmemiştir.
- Kuşun eğilme (dönme) animasyonu yoktur. Yalnızca kanat hareketi vardır.
- Ekran görüntüleri Mono WinForms ile alınmıştır. Windows'ta yazı tipi ve buton görünümü biraz farklıdır.

---

**Ömer Akhan** · 250541123 · YMH 219 Nesne Tabanlı Programlama
