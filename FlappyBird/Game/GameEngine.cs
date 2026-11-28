using System;
using System.Collections.Generic;

namespace FlappyBird.Game
{
    /// <summary>Oyunun hangi aşamada olduğu.</summary>
    public enum GameState
    {
        Ready,      // başlamayı bekliyor
        Playing,
        Paused,
        GameOver
    }

    /// <summary>
    /// Oyun kurallarının tamamı: kuş, engeller, skor, seviye ve çarpışma.
    /// Arayüzden (Windows Forms) bağımsızdır; form yalnızca Tick() çağırır
    /// ve sonuçları ekrana çizer. Bu sayede oyun mantığı test edilebilir.
    /// </summary>
    public class GameEngine
    {
        public const int PipeCount = 2;

        /// <summary>
        /// Ardışık iki engelin boşlukları arasındaki en büyük dikey fark.
        /// Yüksek hızda kuşun yetişemeyeceği (imkânsız) engel dizilerini önler.
        /// </summary>
        public const int MaxGapShift = 110;

        private readonly Random _random;
        private readonly List<PipePair> _pipes = new List<PipePair>();
        private GameSettings _settings;

        public int FieldWidth { get; private set; }
        public int FieldHeight { get; private set; }   // zeminin üst kenarı
        public Difficulty Difficulty { get; private set; }
        public GameSettings Settings { get { return _settings; } }

        public Bird Bird { get; private set; }
        public GameState State { get; private set; }
        public int Score { get; private set; }
        public int Level { get; private set; }
        public float Speed { get; private set; }

        public IReadOnlyList<PipePair> Pipes
        {
            get { return _pipes.AsReadOnly(); }
        }

        /// <summary>İki engel arasındaki yatay mesafe; engeller ekrana eşit aralıkla gelir.</summary>
        public float PipeSpacing
        {
            get { return (FieldWidth + PipePair.Width) / (float)PipeCount; }
        }

        public event EventHandler ScoreChanged;
        public event EventHandler LevelChanged;
        public event EventHandler GameOver;

        public GameEngine(int fieldWidth, int fieldHeight, Difficulty difficulty)
            : this(fieldWidth, fieldHeight, difficulty, new Random()) { }

        public GameEngine(int fieldWidth, int fieldHeight, Difficulty difficulty, Random random)
        {
            if (fieldWidth < 200 || fieldHeight < 300)
                throw new ArgumentException("Oyun alanı çok küçük.");
            if (random == null)
                throw new ArgumentNullException("random");

            FieldWidth = fieldWidth;
            FieldHeight = fieldHeight;
            _random = random;
            Reset(difficulty);
        }

        /// <summary>Yeni oyun: kuşu ortaya, engelleri sağa yerleştirir.</summary>
        public void Reset(Difficulty difficulty)
        {
            Difficulty = difficulty;
            _settings = GameSettings.For(difficulty);

            Bird = new Bird(FieldWidth / 4f, FieldHeight / 2f - Bird.Height / 2f, _settings);
            Score = 0;
            Level = 1;
            Speed = _settings.StartSpeed;
            State = GameState.Ready;

            _pipes.Clear();
            int previousGap = (FieldHeight - _settings.GapSize) / 2;
            for (int i = 0; i < PipeCount; i++)
            {
                float x = FieldWidth + 60 + i * PipeSpacing;
                previousGap = RandomGapY(previousGap);
                _pipes.Add(new PipePair(x, previousGap, _settings.GapSize, FieldHeight));
            }

            Raise(ScoreChanged);
            Raise(LevelChanged);
        }

        /// <summary>Zıplama tuşu: oyun başlamadıysa başlatır, oynanıyorsa kuşu zıplatır.</summary>
        public void Flap()
        {
            if (State == GameState.Ready)
                State = GameState.Playing;

            if (State == GameState.Playing)
                Bird.Flap();
        }

        public void TogglePause()
        {
            if (State == GameState.Playing)
                State = GameState.Paused;
            else if (State == GameState.Paused)
                State = GameState.Playing;
        }

        /// <summary>Timer her tetiklendiğinde çağrılan tek oyun adımı.</summary>
        public void Tick()
        {
            if (State != GameState.Playing)
                return;

            Bird.Update();

            foreach (PipePair pipe in _pipes)
            {
                pipe.Move(Speed);

                // Ekrandan çıkan engeli en sağdaki engelin arkasına taşı.
                if (pipe.IsOffScreen)
                {
                    PipePair last = RightmostPipe();
                    pipe.Reset(last.X + PipeSpacing, RandomGapY(last.GapY), _settings.GapSize);
                }

                // Kuş engelin sağ kenarını geçtiyse puan ver.
                if (!pipe.Passed && pipe.X + PipePair.Width < Bird.X)
                {
                    pipe.Passed = true;
                    AddPoint();
                }
            }

            if (CheckCollision())
                EndGame();
        }

        /// <summary>Kuş zemine veya herhangi bir boruya çarptı mı?</summary>
        public bool CheckCollision()
        {
            if (Bird.Bounds.Bottom >= FieldHeight)
                return true;

            foreach (PipePair pipe in _pipes)
            {
                if (pipe.Collides(Bird.HitBox))
                    return true;
            }
            return false;
        }

        private void AddPoint()
        {
            Score++;
            Raise(ScoreChanged);

            int newLevel = 1 + Score / _settings.PointsPerLevel;
            if (newLevel != Level)
            {
                Level = newLevel;
                Speed = Math.Min(_settings.StartSpeed + (Level - 1) * _settings.SpeedIncrement, _settings.MaxSpeed);
                Raise(LevelChanged);
            }
        }

        private void EndGame()
        {
            State = GameState.GameOver;
            Raise(GameOver);
        }

        private PipePair RightmostPipe()
        {
            PipePair rightmost = _pipes[0];
            foreach (PipePair p in _pipes)
            {
                if (p.X > rightmost.X)
                    rightmost = p;
            }
            return rightmost;
        }

        /// <summary>
        /// Boşluğun üst kenarı için rastgele değer: ekranın üstünden ve zeminden pay bırakır,
        /// önceki engelin boşluğundan en fazla MaxGapShift kadar uzaklaşır.
        /// </summary>
        private int RandomGapY(int previousGapY)
        {
            const int margin = 50;
            int min = Math.Max(margin, previousGapY - MaxGapShift);
            int max = Math.Min(FieldHeight - _settings.GapSize - margin, previousGapY + MaxGapShift);
            if (max <= min)
                return min;
            return _random.Next(min, max + 1);
        }

        private void Raise(EventHandler handler)
        {
            if (handler != null)
                handler(this, EventArgs.Empty);
        }
    }
}
