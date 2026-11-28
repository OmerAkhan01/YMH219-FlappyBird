using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using FlappyBird.Game;

namespace FlappyBird.Forms
{
    /// <summary>
    /// Oyun penceresi. Oyun kuralları GameEngine'dedir; bu form yalnızca
    /// klavye/fare girişini motora iletir ve kontrollerin (PictureBox)
    /// konumlarını motorun durumuna göre çalışma zamanında günceller.
    /// </summary>
    public partial class MainForm : Form
    {
        private const int GroundTop = 520;   // zeminin üst kenarı = oyun alanı yüksekliği

        private GameEngine _engine;
        private HighScoreStore _highScores;
        private Bitmap _birdWingUp;
        private Bitmap _birdWingDown;

        // Her engel çifti için üst ve alt boru kontrolleri.
        private readonly List<PictureBox> _topPipes = new List<PictureBox>();
        private readonly List<PictureBox> _bottomPipes = new List<PictureBox>();

        private float _groundOffset;          // zeminin kayma animasyonu

        public MainForm()
        {
            InitializeComponent();
        }

        // ------------------------------------------------------------------
        //  Kurulum
        // ------------------------------------------------------------------

        private void MainForm_Load(object sender, EventArgs e)
        {
            _birdWingUp = Sprites.CreateBird(Bird.Width, Bird.Height, true);
            _birdWingDown = Sprites.CreateBird(Bird.Width, Bird.Height, false);
            picBird.Image = _birdWingDown;

            _highScores = new HighScoreStore(HighScoreStore.GetDefaultPath());
            _highScores.Load();
            if (_highScores.LastError != null)
                MessageBox.Show(this, _highScores.LastError, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            _engine = new GameEngine(pnlGame.Width, GroundTop, Difficulty.Normal);
            _engine.ScoreChanged += Engine_ScoreChanged;
            _engine.LevelChanged += Engine_LevelChanged;
            _engine.GameOver += Engine_GameOver;

            CreatePipeControls();

            // Zorluk listesini enum'dan doldur; SelectedIndexChanged oyunu sıfırlar.
            foreach (Difficulty d in Enum.GetValues(typeof(Difficulty)))
                cmbDifficulty.Items.Add(d);
            cmbDifficulty.SelectedItem = Difficulty.Normal;

            gameTimer.Start();
        }

        private void CreatePipeControls()
        {
            for (int i = 0; i < GameEngine.PipeCount; i++)
            {
                PictureBox top = CreatePipeBox("picPipeTop" + i, true);
                PictureBox bottom = CreatePipeBox("picPipeBottom" + i, false);
                _topPipes.Add(top);
                _bottomPipes.Add(bottom);
                pnlGame.Controls.Add(top);
                pnlGame.Controls.Add(bottom);
            }

            // Çizim sırası: zemin ve kuş boruların, mesajlar her şeyin önünde.
            picGround.BringToFront();
            picBird.BringToFront();
            lblMessage.BringToFront();
            pnlGameOver.BringToFront();
        }

        private PictureBox CreatePipeBox(string name, bool isTop)
        {
            PictureBox box = new PictureBox();
            box.Name = name;
            box.Width = PipePair.Width;
            box.BackColor = Color.FromArgb(90, 170, 60);
            box.TabStop = false;
            box.Paint += delegate (object s, PaintEventArgs pe)
            {
                Sprites.PaintPipe(pe.Graphics, ((Control)s).ClientRectangle, isTop);
            };
            return box;
        }

        // ------------------------------------------------------------------
        //  Oyun döngüsü
        // ------------------------------------------------------------------

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            _engine.Tick();

            if (_engine.State == GameState.Playing)
            {
                _groundOffset = (_groundOffset + _engine.Speed) % 24;
                picGround.Invalidate();
            }

            SyncControls();
        }

        /// <summary>Motorun durumunu ekrandaki kontrollere yansıtır.</summary>
        private void SyncControls()
        {
            Bird bird = _engine.Bird;
            picBird.Location = new Point((int)bird.X, (int)bird.Y);
            picBird.Image = bird.Velocity < 0 ? _birdWingUp : _birdWingDown;

            for (int i = 0; i < _engine.Pipes.Count; i++)
            {
                PipePair pipe = _engine.Pipes[i];
                SetBounds(_topPipes[i], pipe.TopRect);
                SetBounds(_bottomPipes[i], pipe.BottomRect);
            }
        }

        private static void SetBounds(Control control, Rectangle rect)
        {
            if (control.Bounds != rect)
            {
                bool sizeChanged = control.Size != rect.Size;
                control.Bounds = rect;
                if (sizeChanged)
                    control.Invalidate();
            }
        }

        // ------------------------------------------------------------------
        //  Giriş (klavye / fare)
        // ------------------------------------------------------------------

        /// <summary>
        /// Tuşları butonlar ve ComboBox yakalamadan önce burada işleriz.
        /// Böylece SPACE bir butona basmak yerine her zaman kuşu zıplatır.
        /// </summary>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Space:
                case Keys.Up:
                case Keys.W:
                    Flap();
                    return true;

                case Keys.P:
                case Keys.Escape:
                    TogglePause();
                    return true;

                case Keys.R:
                case Keys.Enter:
                    if (_engine.State == GameState.GameOver || keyData == Keys.R)
                    {
                        StartNewGame();
                        return true;
                    }
                    break;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void pnlGame_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
                Flap();
        }

        private void Flap()
        {
            if (_engine.State == GameState.GameOver)
                return;

            _engine.Flap();
            if (_engine.State == GameState.Playing)
                lblMessage.Visible = false;
        }

        private void TogglePause()
        {
            _engine.TogglePause();
            if (_engine.State == GameState.Paused)
                ShowMessage("DURAKLATILDI\nDevam etmek için P");
            else if (_engine.State == GameState.Playing)
                lblMessage.Visible = false;
        }

        /// <summary>Pencere odağı kaybedince oyunu otomatik duraklat.</summary>
        private void MainForm_Deactivate(object sender, EventArgs e)
        {
            if (_engine != null && _engine.State == GameState.Playing)
                TogglePause();
        }

        private void btnNewGame_Click(object sender, EventArgs e)
        {
            StartNewGame();
        }

        private void cmbDifficulty_SelectedIndexChanged(object sender, EventArgs e)
        {
            StartNewGame();
            ActiveControl = null;   // SPACE ComboBox'a gitmesin
        }

        private void StartNewGame()
        {
            Difficulty difficulty = cmbDifficulty.SelectedItem is Difficulty
                ? (Difficulty)cmbDifficulty.SelectedItem
                : Difficulty.Normal;

            _engine.Reset(difficulty);
            pnlGameOver.Visible = false;
            ShowMessage("Başlamak için SPACE / ↑ / tıkla\nDuraklat: P   Yeniden: R");
            UpdateHighScoreLabel();
            SyncControls();
        }

        // ------------------------------------------------------------------
        //  Motor olayları
        // ------------------------------------------------------------------

        private void Engine_ScoreChanged(object sender, EventArgs e)
        {
            lblScore.Text = "Skor: " + _engine.Score;
        }

        private void Engine_LevelChanged(object sender, EventArgs e)
        {
            lblLevel.Text = "Seviye: " + _engine.Level + "  (hız " + _engine.Speed.ToString("0.0") + ")";
        }

        private void Engine_GameOver(object sender, EventArgs e)
        {
            bool newRecord = _highScores.TrySetRecord(_engine.Difficulty, _engine.Score);

            lblFinalScore.Text = "Skor: " + _engine.Score + "     Seviye: " + _engine.Level +
                                 "\n" + (newRecord ? "★ YENİ REKOR! ★" : "Rekor: " + _highScores.Get(_engine.Difficulty)) +
                                 "\nYeniden başlatmak için ENTER / R";
            lblMessage.Visible = false;
            pnlGameOver.Visible = true;
            UpdateHighScoreLabel();

            if (_highScores.LastError != null)
                MessageBox.Show(this, _highScores.LastError, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // ------------------------------------------------------------------
        //  Yardımcılar
        // ------------------------------------------------------------------

        private void UpdateHighScoreLabel()
        {
            lblHighScore.Text = "Rekor: " + _highScores.Get(_engine.Difficulty);
        }

        private void ShowMessage(string text)
        {
            lblMessage.Text = text;
            lblMessage.Visible = true;
        }

        private void picGround_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int w = picGround.Width;

            // Üstte çim şeridi ve kayan çizgiler: hareket hissi verir.
            using (Brush grass = new SolidBrush(Color.FromArgb(115, 191, 46)))
                g.FillRectangle(grass, 0, 0, w, 14);
            using (Pen stripe = new Pen(Color.FromArgb(90, 160, 35), 4))
            {
                for (float x = -_groundOffset; x < w; x += 24)
                    g.DrawLine(stripe, x, 14, x + 12, 0);
            }
            using (Pen edge = new Pen(Color.FromArgb(84, 56, 71), 2))
                g.DrawLine(edge, 0, 15, w, 15);
        }
    }
}
