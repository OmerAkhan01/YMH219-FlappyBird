using System.Drawing;
using System.Drawing.Drawing2D;

namespace FlappyBird.Forms
{
    /// <summary>
    /// Oyun görsellerini kodla çizer. Böylece projede harici resim dosyası
    /// gerekmez ve depo her bilgisayarda doğrudan derlenir.
    /// </summary>
    public static class Sprites
    {
        /// <summary>Kuş resmi. wingUp: kanat yukarıda mı (zıplarken).</summary>
        public static Bitmap CreateBird(int width, int height, bool wingUp)
        {
            Bitmap bmp = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                // Gövde
                Rectangle body = new Rectangle(2, 3, width - 10, height - 6);
                using (Brush b = new SolidBrush(Color.FromArgb(255, 214, 51)))
                    g.FillEllipse(b, body);
                using (Pen p = new Pen(Color.FromArgb(120, 80, 20), 2))
                    g.DrawEllipse(p, body);

                // Kanat
                Rectangle wing = wingUp
                    ? new Rectangle(5, 5, 16, 10)
                    : new Rectangle(5, height / 2, 16, 10);
                using (Brush b = new SolidBrush(Color.FromArgb(255, 240, 180)))
                    g.FillEllipse(b, wing);
                using (Pen p = new Pen(Color.FromArgb(120, 80, 20), 1.5f))
                    g.DrawEllipse(p, wing);

                // Göz
                Rectangle eye = new Rectangle(width - 20, 5, 11, 11);
                g.FillEllipse(Brushes.White, eye);
                g.DrawEllipse(Pens.Black, eye);
                g.FillEllipse(Brushes.Black, width - 14, 8, 4, 5);

                // Gaga
                Point[] beak =
                {
                    new Point(width - 12, height / 2 - 1),
                    new Point(width - 1, height / 2 + 3),
                    new Point(width - 12, height / 2 + 7)
                };
                using (Brush b = new SolidBrush(Color.FromArgb(245, 110, 40)))
                    g.FillPolygon(b, beak);
            }
            return bmp;
        }

        /// <summary>Boru kontrolünün Paint olayında çağrılır: gövde gölgesi ve ağız kısmı.</summary>
        public static void PaintPipe(Graphics g, Rectangle bounds, bool capAtBottom)
        {
            Color light = Color.FromArgb(115, 200, 70);
            Color dark = Color.FromArgb(60, 130, 40);

            using (LinearGradientBrush body = new LinearGradientBrush(bounds, light, dark, LinearGradientMode.Horizontal))
                g.FillRectangle(body, bounds);

            const int capHeight = 24;
            Rectangle cap = capAtBottom
                ? new Rectangle(0, bounds.Height - capHeight, bounds.Width, capHeight)
                : new Rectangle(0, 0, bounds.Width, capHeight);

            if (cap.Height > 0 && bounds.Height > 0)
            {
                using (LinearGradientBrush b = new LinearGradientBrush(cap, light, dark, LinearGradientMode.Horizontal))
                    g.FillRectangle(b, cap);
                using (Pen p = new Pen(Color.FromArgb(40, 90, 25), 2))
                {
                    g.DrawRectangle(p, 1, cap.Y + 1, cap.Width - 2, cap.Height - 2);
                    g.DrawLine(p, 1, 0, 1, bounds.Height);
                    g.DrawLine(p, bounds.Width - 1, 0, bounds.Width - 1, bounds.Height);
                }
            }
        }
    }
}
