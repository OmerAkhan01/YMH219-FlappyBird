using System.Drawing;

namespace FlappyBird.Game
{
    /// <summary>
    /// Üst ve alt borudan oluşan tek bir engel. Sağdan sola hareket eder;
    /// ekrandan çıktığında GameEngine tarafından sağa yeniden konumlandırılır.
    /// </summary>
    public class PipePair
    {
        public const int Width = 70;

        public float X { get; private set; }
        public int GapY { get; private set; }      // boşluğun üst kenarı
        public int GapSize { get; private set; }
        public bool Passed { get; set; }           // kuş bu engeli geçti mi (skor için)

        private readonly int _fieldHeight;         // oyun alanının (zemin hariç) yüksekliği

        public PipePair(float x, int gapY, int gapSize, int fieldHeight)
        {
            _fieldHeight = fieldHeight;
            Reset(x, gapY, gapSize);
        }

        public void Move(float speed)
        {
            X -= speed;
        }

        /// <summary>Engeli yeni bir konuma taşır ve skor bayrağını sıfırlar.</summary>
        public void Reset(float x, int gapY, int gapSize)
        {
            X = x;
            GapY = gapY;
            GapSize = gapSize;
            Passed = false;
        }

        public bool IsOffScreen
        {
            get { return X + Width < 0; }
        }

        public Rectangle TopRect
        {
            get { return new Rectangle((int)X, 0, Width, GapY); }
        }

        public Rectangle BottomRect
        {
            get
            {
                int top = GapY + GapSize;
                return new Rectangle((int)X, top, Width, _fieldHeight - top);
            }
        }

        public bool Collides(Rectangle box)
        {
            return box.IntersectsWith(TopRect) || box.IntersectsWith(BottomRect);
        }
    }
}
