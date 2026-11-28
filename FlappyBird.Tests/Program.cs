using System;
using System.IO;
using FlappyBird.Game;

namespace FlappyBird.Tests
{
    /// <summary>GameEngine, Bird, PipePair ve HighScoreStore için basit test koşucusu.</summary>
    internal static class Program
    {
        private const int W = 480;
        private const int H = 520;

        private static int _passed;
        private static int _failed;

        private static int Main()
        {
            Run("Yeni oyun Ready durumunda başlar, en az 2 engel vardır", NewGame_IsReady);
            Run("Ready durumunda Tick hiçbir şeyi hareket ettirmez", Ready_TickDoesNothing);
            Run("İlk zıplama oyunu başlatır ve kuşu yukarı iter", Flap_StartsGameAndMovesUp);
            Run("Yer çekimi kuşu aşağı indirir", Gravity_PullsBirdDown);
            Run("Kuş tavanın dışına çıkamaz", Bird_ClampedAtCeiling);
            Run("Engeller sağdan sola hareket eder", Pipes_MoveLeft);
            Run("Ekrandan çıkan engel sağa yeniden konumlanır", Pipes_AreRecycled);
            Run("Zemine çarpınca Game Over", GroundCollision_EndsGame);
            Run("Boruya çarpınca Game Over", PipeCollision_EndsGame);
            Run("Engel geçilince skor artar (bir kez)", PassingPipe_IncreasesScore);
            Run("Seviye atlayınca hız artar ve sınırı aşmaz", LevelUp_IncreasesSpeed);
            Run("Ardışık boşluklar arasındaki fark sınırlıdır", GapShift_IsLimited);
            Run("Game Over sonrası zıplama/tick etkisizdir", GameOver_IgnoresInput);
            Run("Duraklatma oyunu dondurur", Pause_FreezesGame);
            Run("Reset skoru ve durumu sıfırlar", Reset_ClearsState);
            Run("Zorluk seviyeleri boşluğu değiştirir", Difficulty_ChangesGap);
            Run("Rekor dosyaya kaydedilip geri yüklenir", HighScore_RoundTrip);
            Run("Bozuk rekor dosyası oyunu durdurmaz", HighScore_CorruptFileIgnored);

            Console.WriteLine();
            Console.WriteLine("Sonuç: " + _passed + " başarılı, " + _failed + " başarısız");
            return _failed == 0 ? 0 : 1;
        }

        // ---------------- Testler ----------------

        private static void NewGame_IsReady()
        {
            GameEngine g = NewGame();
            Assert(g.State == GameState.Ready, "Ready olmalı");
            Assert(g.Pipes.Count >= 2, "En az 2 engel olmalı");
            Assert(g.Score == 0 && g.Level == 1, "Skor 0, seviye 1");
        }

        private static void Ready_TickDoesNothing()
        {
            GameEngine g = NewGame();
            float y = g.Bird.Y, x = g.Pipes[0].X;
            g.Tick();
            Assert(g.Bird.Y == y && g.Pipes[0].X == x, "Hiçbir şey hareket etmemeli");
        }

        private static void Flap_StartsGameAndMovesUp()
        {
            GameEngine g = NewGame();
            float y = g.Bird.Y;
            g.Flap();
            Assert(g.State == GameState.Playing, "Playing olmalı");
            g.Tick();
            Assert(g.Bird.Y < y, "Kuş yukarı çıkmalı");
        }

        private static void Gravity_PullsBirdDown()
        {
            GameEngine g = NewGame();
            g.Flap();
            for (int i = 0; i < 30; i++) g.Tick();
            float y = g.Bird.Y;
            g.Tick();
            Assert(g.Bird.Velocity > 0, "Hız aşağı yönlü olmalı");
            Assert(g.Bird.Y > y || g.State == GameState.GameOver, "Kuş aşağı inmeli");
        }

        private static void Bird_ClampedAtCeiling()
        {
            Bird b = new Bird(100, 5, GameSettings.For(Difficulty.Normal));
            b.Flap();
            for (int i = 0; i < 5; i++) b.Update();
            Assert(b.Y >= 0, "Y negatif olmamalı");
        }

        private static void Pipes_MoveLeft()
        {
            GameEngine g = NewGame();
            float x = g.Pipes[0].X;
            g.Flap();
            g.Tick();
            Assert(Math.Abs(g.Pipes[0].X - (x - g.Speed)) < 0.001f, "Engel hız kadar sola gitmeli");
        }

        private static void Pipes_AreRecycled()
        {
            GameEngine g = NewGame();
            g.Flap();
            bool recycled = false;
            float lastX = g.Pipes[0].X;
            for (int i = 0; i < 2000 && g.State == GameState.Playing; i++)
            {
                KeepBirdInGap(g);
                g.Tick();
                if (g.Pipes[0].X > lastX) { recycled = true; break; }
                lastX = g.Pipes[0].X;
            }
            Assert(recycled, "Engel ekran dışına çıkınca sağa taşınmalı");
            Assert(g.Pipes[0].X >= W - PipePair.Width, "Yeni konum sağda olmalı");
        }

        private static void GroundCollision_EndsGame()
        {
            GameEngine g = NewGame();
            bool raised = false;
            g.GameOver += delegate { raised = true; };
            g.Flap();
            for (int i = 0; i < 500 && g.State == GameState.Playing; i++) g.Tick();
            Assert(g.State == GameState.GameOver, "Game Over olmalı");
            Assert(raised, "GameOver olayı tetiklenmeli");
        }

        private static void PipeCollision_EndsGame()
        {
            GameEngine g = NewGame();
            g.Flap();
            PipePair p = g.Pipes[0];
            // Kuşu ilk engelin tam önüne, üst borunun hizasına yerleştir.
            p.Reset(g.Bird.X + 10, 200, g.Settings.GapSize);
            SetBirdY(g, 50);
            g.Tick();
            Assert(g.State == GameState.GameOver, "Boru çarpışmasında Game Over olmalı");
        }

        private static void PassingPipe_IncreasesScore()
        {
            GameEngine g = NewGame();
            int changes = 0;
            g.ScoreChanged += delegate { changes++; };
            g.Flap();
            for (int i = 0; i < 3000 && g.Score < 1 && g.State == GameState.Playing; i++)
            {
                KeepBirdInGap(g);
                g.Tick();
            }
            Assert(g.Score == 1, "Skor 1 olmalı, durum: " + g.State);
            Assert(changes == 1, "ScoreChanged bir kez tetiklenmeli");
        }

        private static void LevelUp_IncreasesSpeed()
        {
            GameEngine g = NewGame();
            float startSpeed = g.Speed;
            g.Flap();
            int target = g.Settings.PointsPerLevel * 8;   // en yüksek hıza ulaşılan seviye
            for (int i = 0; i < 200000 && g.Score < target && g.State == GameState.Playing; i++)
            {
                KeepBirdInGap(g);
                g.Tick();
            }
            Assert(g.State == GameState.Playing, "Oto-pilot çarpmamalı (skor " + g.Score + ")");
            Assert(g.Level > 1, "Seviye artmalı");
            Assert(g.Speed > startSpeed, "Hız artmalı");
            Assert(g.Speed <= g.Settings.MaxSpeed + 0.001f, "Hız sınırı aşılmamalı");
        }

        private static void GapShift_IsLimited()
        {
            foreach (Difficulty d in Enum.GetValues(typeof(Difficulty)))
            {
                GameEngine g = new GameEngine(W, H, d, new Random(7));
                g.Flap();
                int lastGap = -1;
                PipePair lastPipe = null;
                for (int i = 0; i < 20000 && g.State == GameState.Playing; i++)
                {
                    KeepBirdInGap(g);
                    g.Tick();
                    PipePair newest = g.Pipes[0].X > g.Pipes[1].X ? g.Pipes[0] : g.Pipes[1];
                    if (newest != lastPipe)
                    {
                        if (lastGap >= 0)
                            Assert(Math.Abs(newest.GapY - lastGap) <= GameEngine.MaxGapShift, "Fark çok büyük");
                        Assert(newest.GapY >= 50 && newest.GapY + newest.GapSize <= H - 50, "Boşluk alan içinde olmalı");
                        lastGap = newest.GapY;
                        lastPipe = newest;
                    }
                }
            }
        }

        private static void GameOver_IgnoresInput()
        {
            GameEngine g = NewGame();
            g.Flap();
            for (int i = 0; i < 500 && g.State == GameState.Playing; i++) g.Tick();
            float y = g.Bird.Y;
            g.Flap();
            g.Tick();
            Assert(g.State == GameState.GameOver && g.Bird.Y == y, "Game Over sonrası değişiklik olmamalı");
        }

        private static void Pause_FreezesGame()
        {
            GameEngine g = NewGame();
            g.Flap();
            g.TogglePause();
            float y = g.Bird.Y;
            g.Tick();
            Assert(g.State == GameState.Paused && g.Bird.Y == y, "Duraklatınca hareket olmamalı");
            g.TogglePause();
            Assert(g.State == GameState.Playing, "Devam edebilmeli");
        }

        private static void Reset_ClearsState()
        {
            GameEngine g = NewGame();
            g.Flap();
            for (int i = 0; i < 500 && g.State == GameState.Playing; i++) g.Tick();
            g.Reset(Difficulty.Zor);
            Assert(g.State == GameState.Ready && g.Score == 0 && g.Level == 1, "Sıfırlanmalı");
            Assert(g.Difficulty == Difficulty.Zor, "Zorluk değişmeli");
            Assert(g.Speed == GameSettings.For(Difficulty.Zor).StartSpeed, "Hız başlangıca dönmeli");
        }

        private static void Difficulty_ChangesGap()
        {
            Assert(GameSettings.For(Difficulty.Kolay).GapSize > GameSettings.For(Difficulty.Normal).GapSize, "Kolay daha geniş");
            Assert(GameSettings.For(Difficulty.Zor).GapSize < GameSettings.For(Difficulty.Normal).GapSize, "Zor daha dar");
        }

        private static void HighScore_RoundTrip()
        {
            string path = Path.Combine(Path.GetTempPath(), "fb-test-" + Guid.NewGuid().ToString("N"), "hs.txt");
            HighScoreStore s = new HighScoreStore(path);
            Assert(s.TrySetRecord(Difficulty.Normal, 12), "İlk skor rekor olmalı");
            Assert(!s.TrySetRecord(Difficulty.Normal, 5), "Düşük skor rekor değil");
            s.TrySetRecord(Difficulty.Zor, 3);

            HighScoreStore s2 = new HighScoreStore(path);
            s2.Load();
            Assert(s2.Get(Difficulty.Normal) == 12 && s2.Get(Difficulty.Zor) == 3, "Rekorlar yüklenmeli");
            Assert(s2.Get(Difficulty.Kolay) == 0, "Olmayan seviye 0");
            Directory.Delete(Path.GetDirectoryName(path), true);
        }

        private static void HighScore_CorruptFileIgnored()
        {
            string path = Path.GetTempFileName();
            File.WriteAllText(path, "çöp veri\nNormal=abc\nZor=7\n=\n");
            HighScoreStore s = new HighScoreStore(path);
            s.Load();
            Assert(s.Get(Difficulty.Zor) == 7, "Geçerli satır okunmalı");
            Assert(s.Get(Difficulty.Normal) == 0, "Bozuk satır atlanmalı");
            File.Delete(path);
        }

        // ---------------- Yardımcılar ----------------

        private static GameEngine NewGame()
        {
            return new GameEngine(W, H, Difficulty.Normal, new Random(42));
        }

        /// <summary>Basit oto-pilot: kuş sıradaki boşluğun ortasının altına düşünce zıplar.</summary>
        private static void KeepBirdInGap(GameEngine g)
        {
            PipePair next = null;
            foreach (PipePair p in g.Pipes)
            {
                if (p.X + PipePair.Width >= g.Bird.X - 2 && (next == null || p.X < next.X))
                    next = p;
            }
            float target = next.GapY + next.GapSize * 0.6f;
            if (g.Bird.Y + Bird.Height > target && g.Bird.Velocity >= 0)
                g.Flap();
        }

        private static void SetBirdY(GameEngine g, float y)
        {
            // Test amaçlı: kuşu istenen yüksekliğe getirmek için yansıma kullanılır.
            typeof(Bird).GetProperty("Y").SetValue(g.Bird, y);
        }

        private static void Run(string name, Action test)
        {
            try
            {
                test();
                _passed++;
                Console.WriteLine("  [OK]   " + name);
            }
            catch (Exception ex)
            {
                _failed++;
                Console.WriteLine("  [HATA] " + name + " -> " + ex.Message);
            }
        }

        private static void Assert(bool condition, string message)
        {
            if (!condition)
                throw new Exception(message);
        }
    }
}
