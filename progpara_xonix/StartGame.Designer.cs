namespace progpara_xonix {
    partial class StartGame {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.components = new System.ComponentModel.Container();
            this.playerTimer = new System.Windows.Forms.Timer(this.components);
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.enemyTimer = new System.Windows.Forms.Timer(this.components);
            this.pauseScreenPanel = new System.Windows.Forms.Panel();
            this.pauseScreenMenuPanel = new System.Windows.Forms.Panel();
            this.exitButton = new System.Windows.Forms.PictureBox();
            this.resumeButton = new System.Windows.Forms.PictureBox();
            this.restartButton = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.score = new System.Windows.Forms.PictureBox();
            this.time = new System.Windows.Forms.PictureBox();
            this.pauseScreenPanel.SuspendLayout();
            this.pauseScreenMenuPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.exitButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.resumeButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.restartButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.score)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.time)).BeginInit();
            this.SuspendLayout();
            // 
            // playerTimer
            // 
            this.playerTimer.Enabled = true;
            this.playerTimer.Interval = 1;
            this.playerTimer.Tick += new System.EventHandler(this.playerTimer_Tick);
            // 
            // textBox1
            // 
            this.textBox1.Enabled = false;
            this.textBox1.Location = new System.Drawing.Point(1780, 1014);
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(100, 20);
            this.textBox1.TabIndex = 0;
            // 
            // textBox2
            // 
            this.textBox2.Enabled = false;
            this.textBox2.Location = new System.Drawing.Point(1780, 1051);
            this.textBox2.Name = "textBox2";
            this.textBox2.ReadOnly = true;
            this.textBox2.Size = new System.Drawing.Size(100, 20);
            this.textBox2.TabIndex = 1;
            // 
            // textBox3
            // 
            this.textBox3.Enabled = false;
            this.textBox3.Location = new System.Drawing.Point(1635, 1051);
            this.textBox3.Name = "textBox3";
            this.textBox3.ReadOnly = true;
            this.textBox3.Size = new System.Drawing.Size(100, 20);
            this.textBox3.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Comic Sans MS", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(1443, 1020);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(163, 51);
            this.label1.TabIndex = 3;
            this.label1.Text = "DEBUG:";
            // 
            // enemyTimer
            // 
            this.enemyTimer.Enabled = true;
            this.enemyTimer.Interval = 1;
            this.enemyTimer.Tick += new System.EventHandler(this.enemyTimer_Tick);
            // 
            // pauseScreenPanel
            // 
            this.pauseScreenPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.pauseScreenPanel.Controls.Add(this.pauseScreenMenuPanel);
            this.pauseScreenPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pauseScreenPanel.Location = new System.Drawing.Point(0, 0);
            this.pauseScreenPanel.Name = "pauseScreenPanel";
            this.pauseScreenPanel.Size = new System.Drawing.Size(1920, 1000);
            this.pauseScreenPanel.TabIndex = 8;
            this.pauseScreenPanel.Visible = false;
            // 
            // pauseScreenMenuPanel
            // 
            this.pauseScreenMenuPanel.Controls.Add(this.time);
            this.pauseScreenMenuPanel.Controls.Add(this.score);
            this.pauseScreenMenuPanel.Controls.Add(this.exitButton);
            this.pauseScreenMenuPanel.Controls.Add(this.resumeButton);
            this.pauseScreenMenuPanel.Controls.Add(this.restartButton);
            this.pauseScreenMenuPanel.Location = new System.Drawing.Point(832, 424);
            this.pauseScreenMenuPanel.Name = "pauseScreenMenuPanel";
            this.pauseScreenMenuPanel.Size = new System.Drawing.Size(233, 257);
            this.pauseScreenMenuPanel.TabIndex = 0;
            // 
            // exitButton
            // 
            this.exitButton.BackColor = System.Drawing.Color.Transparent;
            this.exitButton.Image = global::progpara_xonix.Properties.Resources.PauseScreen_exit;
            this.exitButton.Location = new System.Drawing.Point(90, 173);
            this.exitButton.Name = "exitButton";
            this.exitButton.Size = new System.Drawing.Size(53, 22);
            this.exitButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.exitButton.TabIndex = 7;
            this.exitButton.TabStop = false;
            this.exitButton.Visible = false;
            this.exitButton.Click += new System.EventHandler(this.exitButton_Click);
            this.exitButton.MouseEnter += new System.EventHandler(this.exitButton_MouseEnter);
            this.exitButton.MouseLeave += new System.EventHandler(this.exitButton_MouseLeave);
            // 
            // resumeButton
            // 
            this.resumeButton.BackColor = System.Drawing.Color.Transparent;
            this.resumeButton.Image = global::progpara_xonix.Properties.Resources.PauseScreen_resume;
            this.resumeButton.Location = new System.Drawing.Point(69, 62);
            this.resumeButton.Name = "resumeButton";
            this.resumeButton.Size = new System.Drawing.Size(96, 23);
            this.resumeButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.resumeButton.TabIndex = 5;
            this.resumeButton.TabStop = false;
            this.resumeButton.Visible = false;
            this.resumeButton.Click += new System.EventHandler(this.resume_Click_1);
            this.resumeButton.MouseEnter += new System.EventHandler(this.resumeButton_MouseEnter);
            this.resumeButton.MouseLeave += new System.EventHandler(this.resumeButton_MouseLeave);
            // 
            // restartButton
            // 
            this.restartButton.BackColor = System.Drawing.Color.Transparent;
            this.restartButton.Image = global::progpara_xonix.Properties.Resources.PauseScreen_restart;
            this.restartButton.Location = new System.Drawing.Point(61, 118);
            this.restartButton.Name = "restartButton";
            this.restartButton.Size = new System.Drawing.Size(111, 22);
            this.restartButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.restartButton.TabIndex = 6;
            this.restartButton.TabStop = false;
            this.restartButton.Visible = false;
            this.restartButton.Click += new System.EventHandler(this.restartButton_Click);
            this.restartButton.MouseEnter += new System.EventHandler(this.restartButton_MouseEnter);
            this.restartButton.MouseLeave += new System.EventHandler(this.restartButton_MouseLeave);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pictureBox1.Image = global::progpara_xonix.Properties.Resources.StartGame_bottomPanel;
            this.pictureBox1.Location = new System.Drawing.Point(0, 1000);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1920, 80);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // score
            // 
            this.score.BackColor = System.Drawing.Color.Transparent;
            this.score.Image = global::progpara_xonix.Properties.Resources.PauseScreen_score;
            this.score.Location = new System.Drawing.Point(17, 202);
            this.score.Name = "score";
            this.score.Size = new System.Drawing.Size(70, 18);
            this.score.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.score.TabIndex = 8;
            this.score.TabStop = false;
            this.score.Visible = false;
            // 
            // time
            // 
            this.time.BackColor = System.Drawing.Color.Transparent;
            this.time.Image = global::progpara_xonix.Properties.Resources.PauseScreen_time;
            this.time.Location = new System.Drawing.Point(37, 225);
            this.time.Name = "time";
            this.time.Size = new System.Drawing.Size(50, 19);
            this.time.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.time.TabIndex = 9;
            this.time.TabStop = false;
            this.time.Visible = false;
            // 
            // StartGame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.pauseScreenPanel);
            this.Controls.Add(this.pictureBox1);
            this.DoubleBuffered = true;
            this.Name = "StartGame";
            this.Size = new System.Drawing.Size(1920, 1080);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.StartGame_Paint);
            this.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.StartGame_PreviewKeyDown);
            this.pauseScreenPanel.ResumeLayout(false);
            this.pauseScreenMenuPanel.ResumeLayout(false);
            this.pauseScreenMenuPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.exitButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.resumeButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.restartButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.score)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.time)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Timer playerTimer;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Timer enemyTimer;
        private System.Windows.Forms.PictureBox resumeButton;
        private System.Windows.Forms.PictureBox restartButton;
        private System.Windows.Forms.PictureBox exitButton;
        private System.Windows.Forms.Panel pauseScreenPanel;
        private System.Windows.Forms.Panel pauseScreenMenuPanel;
        private System.Windows.Forms.PictureBox score;
        private System.Windows.Forms.PictureBox time;
    }
}
