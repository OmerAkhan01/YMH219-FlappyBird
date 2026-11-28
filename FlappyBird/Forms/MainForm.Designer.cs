namespace FlappyBird.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.gameTimer = new System.Windows.Forms.Timer(this.components);
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblHighScore = new System.Windows.Forms.Label();
            this.lblLevel = new System.Windows.Forms.Label();
            this.lblDifficulty = new System.Windows.Forms.Label();
            this.cmbDifficulty = new System.Windows.Forms.ComboBox();
            this.btnNewGame = new System.Windows.Forms.Button();
            this.pnlGame = new FlappyBird.Forms.GamePanel();
            this.picBird = new System.Windows.Forms.PictureBox();
            this.picGround = new System.Windows.Forms.PictureBox();
            this.lblMessage = new System.Windows.Forms.Label();
            this.pnlGameOver = new System.Windows.Forms.Panel();
            this.lblGameOver = new System.Windows.Forms.Label();
            this.lblFinalScore = new System.Windows.Forms.Label();
            this.btnRestart = new System.Windows.Forms.Button();
            this.pnlTop.SuspendLayout();
            this.pnlGame.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBird)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picGround)).BeginInit();
            this.pnlGameOver.SuspendLayout();
            this.SuspendLayout();
            //
            // gameTimer
            //
            this.gameTimer.Interval = 20;
            this.gameTimer.Tick += new System.EventHandler(this.gameTimer_Tick);
            //
            // pnlTop
            //
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(40, 44, 52);
            this.pnlTop.Controls.Add(this.lblScore);
            this.pnlTop.Controls.Add(this.lblHighScore);
            this.pnlTop.Controls.Add(this.lblLevel);
            this.pnlTop.Controls.Add(this.lblDifficulty);
            this.pnlTop.Controls.Add(this.cmbDifficulty);
            this.pnlTop.Controls.Add(this.btnNewGame);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(480, 64);
            //
            // lblScore
            //
            this.lblScore.AutoSize = true;
            this.lblScore.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblScore.ForeColor = System.Drawing.Color.White;
            this.lblScore.Location = new System.Drawing.Point(10, 6);
            this.lblScore.Name = "lblScore";
            this.lblScore.Text = "Skor: 0";
            //
            // lblHighScore
            //
            this.lblHighScore.AutoSize = true;
            this.lblHighScore.ForeColor = System.Drawing.Color.Gold;
            this.lblHighScore.Location = new System.Drawing.Point(12, 38);
            this.lblHighScore.Name = "lblHighScore";
            this.lblHighScore.Text = "Rekor: 0";
            //
            // lblLevel
            //
            this.lblLevel.AutoSize = true;
            this.lblLevel.ForeColor = System.Drawing.Color.LightSkyBlue;
            this.lblLevel.Location = new System.Drawing.Point(110, 38);
            this.lblLevel.Name = "lblLevel";
            this.lblLevel.Text = "Seviye: 1";
            //
            // lblDifficulty
            //
            this.lblDifficulty.AutoSize = true;
            this.lblDifficulty.ForeColor = System.Drawing.Color.White;
            this.lblDifficulty.Location = new System.Drawing.Point(222, 10);
            this.lblDifficulty.Name = "lblDifficulty";
            this.lblDifficulty.Text = "Zorluk:";
            //
            // cmbDifficulty
            //
            this.cmbDifficulty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDifficulty.Location = new System.Drawing.Point(222, 30);
            this.cmbDifficulty.Name = "cmbDifficulty";
            this.cmbDifficulty.Size = new System.Drawing.Size(110, 23);
            this.cmbDifficulty.TabStop = false;
            this.cmbDifficulty.SelectedIndexChanged += new System.EventHandler(this.cmbDifficulty_SelectedIndexChanged);
            //
            // btnNewGame
            //
            this.btnNewGame.Location = new System.Drawing.Point(350, 18);
            this.btnNewGame.Name = "btnNewGame";
            this.btnNewGame.Size = new System.Drawing.Size(118, 32);
            this.btnNewGame.TabStop = false;
            this.btnNewGame.Text = "Yeni Oyun (R)";
            this.btnNewGame.UseVisualStyleBackColor = true;
            this.btnNewGame.Click += new System.EventHandler(this.btnNewGame_Click);
            //
            // pnlGame
            //
            this.pnlGame.BackColor = System.Drawing.Color.FromArgb(112, 197, 206);
            this.pnlGame.Controls.Add(this.pnlGameOver);
            this.pnlGame.Controls.Add(this.lblMessage);
            this.pnlGame.Controls.Add(this.picBird);
            this.pnlGame.Controls.Add(this.picGround);
            this.pnlGame.Location = new System.Drawing.Point(0, 64);
            this.pnlGame.Name = "pnlGame";
            this.pnlGame.Size = new System.Drawing.Size(480, 600);
            this.pnlGame.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pnlGame_MouseDown);
            //
            // picBird
            //
            this.picBird.BackColor = System.Drawing.Color.Transparent;
            this.picBird.Location = new System.Drawing.Point(120, 250);
            this.picBird.Name = "picBird";
            this.picBird.Size = new System.Drawing.Size(40, 30);
            this.picBird.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Normal;
            this.picBird.TabStop = false;
            //
            // picGround
            //
            this.picGround.BackColor = System.Drawing.Color.FromArgb(222, 216, 149);
            this.picGround.Location = new System.Drawing.Point(0, 520);
            this.picGround.Name = "picGround";
            this.picGround.Size = new System.Drawing.Size(480, 80);
            this.picGround.TabStop = false;
            this.picGround.Paint += new System.Windows.Forms.PaintEventHandler(this.picGround_Paint);
            //
            // lblMessage
            //
            this.lblMessage.BackColor = System.Drawing.Color.FromArgb(40, 44, 52);
            this.lblMessage.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblMessage.ForeColor = System.Drawing.Color.White;
            this.lblMessage.Location = new System.Drawing.Point(60, 140);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(360, 64);
            this.lblMessage.Text = "Başlamak için SPACE / ↑ / tıkla";
            this.lblMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // pnlGameOver
            //
            this.pnlGameOver.BackColor = System.Drawing.Color.FromArgb(40, 44, 52);
            this.pnlGameOver.Controls.Add(this.lblGameOver);
            this.pnlGameOver.Controls.Add(this.lblFinalScore);
            this.pnlGameOver.Controls.Add(this.btnRestart);
            this.pnlGameOver.Location = new System.Drawing.Point(70, 160);
            this.pnlGameOver.Name = "pnlGameOver";
            this.pnlGameOver.Size = new System.Drawing.Size(340, 200);
            this.pnlGameOver.Visible = false;
            //
            // lblGameOver
            //
            this.lblGameOver.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblGameOver.ForeColor = System.Drawing.Color.FromArgb(255, 99, 71);
            this.lblGameOver.Location = new System.Drawing.Point(0, 14);
            this.lblGameOver.Name = "lblGameOver";
            this.lblGameOver.Size = new System.Drawing.Size(340, 48);
            this.lblGameOver.Text = "GAME OVER";
            this.lblGameOver.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblFinalScore
            //
            this.lblFinalScore.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblFinalScore.ForeColor = System.Drawing.Color.White;
            this.lblFinalScore.Location = new System.Drawing.Point(0, 66);
            this.lblFinalScore.Name = "lblFinalScore";
            this.lblFinalScore.Size = new System.Drawing.Size(340, 60);
            this.lblFinalScore.Text = "Skor: 0";
            this.lblFinalScore.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnRestart
            //
            this.btnRestart.Location = new System.Drawing.Point(100, 140);
            this.btnRestart.Name = "btnRestart";
            this.btnRestart.Size = new System.Drawing.Size(140, 36);
            this.btnRestart.TabStop = false;
            this.btnRestart.Text = "Yeniden Başlat";
            this.btnRestart.UseVisualStyleBackColor = true;
            this.btnRestart.Click += new System.EventHandler(this.btnNewGame_Click);
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(480, 664);
            this.Controls.Add(this.pnlGame);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Flappy Bird — YMH219";
            this.Deactivate += new System.EventHandler(this.MainForm_Deactivate);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlGame.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picBird)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picGround)).EndInit();
            this.pnlGameOver.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Timer gameTimer;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblHighScore;
        private System.Windows.Forms.Label lblLevel;
        private System.Windows.Forms.Label lblDifficulty;
        private System.Windows.Forms.ComboBox cmbDifficulty;
        private System.Windows.Forms.Button btnNewGame;
        private FlappyBird.Forms.GamePanel pnlGame;
        private System.Windows.Forms.PictureBox picBird;
        private System.Windows.Forms.PictureBox picGround;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Panel pnlGameOver;
        private System.Windows.Forms.Label lblGameOver;
        private System.Windows.Forms.Label lblFinalScore;
        private System.Windows.Forms.Button btnRestart;
    }
}
