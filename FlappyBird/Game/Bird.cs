using System;
using System.Drawing;

namespace FlappyBird.Game
{
    /// <summary>
    /// Oyuncunun kontrol ettiği kuş. Konum ve hızını kendisi tutar;
    /// yer çekimi her tick'te hıza, hız da konuma eklenir.
    /// </summary>
    public class Bird
    {
        public const int Width = 40;
        public const int Height = 30;

        private readonly float _gravity;
        private readonly float _flapVelocity;
        private readonly float _maxFallSpeed;

        public float X { get; private set; }
        public float Y { get; private set; }
        public float Velocity { get; private set; }

        public Bird(float x, float y, GameSettings settings)
        {
            if (settings == null)
                throw new ArgumentNullException("settings");

            X = x;
            Y = y;
            _gravity = settings.Gravity;
            _flapVelocity = settings.FlapVelocity;
            _maxFallSpeed = settings.MaxFallSpeed;
        }

        /// <summary>Kuşa yukarı doğru anlık hız verir.</summary>
        public void Flap()
        {
            Velocity = _flapVelocity;
        }

        /// <summary>Bir oyun adımı: yer çekimini uygular ve kuşu hareket ettirir.</summary>
        public void Update()
        {
            Velocity = Math.Min(Velocity + _gravity, _maxFallSpeed);
            Y += Velocity;

            // Tavanın dışına çıkmasın (tavana çarpmak oyunu bitirmez).
            if (Y < 0)
            {
                Y = 0;
                Velocity = 0;
            }
        }

        /// <summary>Ekrandaki konum ve boyut.</summary>
        public Rectangle Bounds
        {
            get { return new Rectangle((int)X, (int)Y, Width, Height); }
        }

        /// <summary>
        /// Çarpışma için biraz küçültülmüş dikdörtgen.
        /// Kuş resmi köşelerde boşluk içerdiğinden oyun daha adil hissettirir.
        /// </summary>
        public Rectangle HitBox
        {
            get
            {
                Rectangle r = Bounds;
                r.Inflate(-4, -4);
                return r;
            }
        }

        /// <summary>Hıza göre kuşun eğim açısı (çizim için).</summary>
        public float Angle
        {
            get { return Math.Max(-25f, Math.Min(60f, Velocity * 5f)); }
        }
    }
}
