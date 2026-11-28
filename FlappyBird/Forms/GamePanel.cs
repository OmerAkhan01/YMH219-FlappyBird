using System.Windows.Forms;

namespace FlappyBird.Forms
{
    /// <summary>
    /// Titremeyi (flicker) azaltmak için çift tamponlama açık olan panel.
    /// Oyun alanı ve üzerindeki hareketli kontroller bunun içindedir.
    /// </summary>
    public class GamePanel : Panel
    {
        public GamePanel()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }
    }
}
