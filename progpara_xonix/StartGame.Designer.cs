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
            this.enemyTimer = new System.Windows.Forms.Timer(this.components);
            this.pauseScreenPanel = new System.Windows.Forms.Panel();
            this.pauseScreenMenuPanel = new System.Windows.Forms.Panel();
            this.timeLabel = new System.Windows.Forms.Label();
            this.scoreLabel = new System.Windows.Forms.Label();
            this.mapCoverageLabel = new System.Windows.Forms.Label();
            this.remainingTime = new System.Windows.Forms.Timer(this.components);
            this.totalScoreLabel = new System.Windows.Forms.Label();
            this.remainingTimeLabel = new System.Windows.Forms.Label();
            this.time = new System.Windows.Forms.PictureBox();
            this.score = new System.Windows.Forms.PictureBox();
            this.exitButton = new System.Windows.Forms.PictureBox();
            this.resumeButton = new System.Windows.Forms.PictureBox();
            this.restartButton = new System.Windows.Forms.PictureBox();
            this.bottomPanelBox = new System.Windows.Forms.PictureBox();
            this.pauseScreenPanel.SuspendLayout();
            this.pauseScreenMenuPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.time)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.score)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.exitButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.resumeButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.restartButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bottomPanelBox)).BeginInit();
            this.SuspendLayout();
            // 
            // playerTimer
            // 
            this.playerTimer.Enabled = true;
            this.playerTimer.Interval = 1;
            this.playerTimer.Tick += new System.EventHandler(this.playerTimer_Tick);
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
            this.pauseScreenMenuPanel.Controls.Add(this.timeLabel);
            this.pauseScreenMenuPanel.Controls.Add(this.scoreLabel);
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
            // timeLabel
            // 
            this.timeLabel.AutoSize = true;
            this.timeLabel.BackColor = System.Drawing.Color.Transparent;
            this.timeLabel.Font = new System.Drawing.Font("Montel", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel, ((byte)(238)));
            this.timeLabel.Location = new System.Drawing.Point(93, 225);
            this.timeLabel.Name = "timeLabel";
            this.timeLabel.Size = new System.Drawing.Size(0, 18);
            this.timeLabel.TabIndex = 11;
            this.timeLabel.Visible = false;
            // 
            // scoreLabel
            // 
            this.scoreLabel.AutoSize = true;
            this.scoreLabel.BackColor = System.Drawing.Color.Transparent;
            this.scoreLabel.Font = new System.Drawing.Font("Montel", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel, ((byte)(238)));
            this.scoreLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(174)))), ((int)(((byte)(174)))), ((int)(((byte)(174)))));
            this.scoreLabel.Location = new System.Drawing.Point(89, 203);
            this.scoreLabel.Name = "scoreLabel";
            this.scoreLabel.Size = new System.Drawing.Size(0, 18);
            this.scoreLabel.TabIndex = 10;
            this.scoreLabel.Visible = false;
            // 
            // mapCoverageLabel
            // 
            this.mapCoverageLabel.AutoSize = true;
            this.mapCoverageLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(139)))), ((int)(((byte)(139)))));
            this.mapCoverageLabel.Font = new System.Drawing.Font("Montel", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel, ((byte)(238)));
            this.mapCoverageLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.mapCoverageLabel.Location = new System.Drawing.Point(894, 1029);
            this.mapCoverageLabel.Name = "mapCoverageLabel";
            this.mapCoverageLabel.Size = new System.Drawing.Size(185, 30);
            this.mapCoverageLabel.TabIndex = 12;
            this.mapCoverageLabel.Text = "mapCoverage";
            this.mapCoverageLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // remainingTime
            // 
            this.remainingTime.Enabled = true;
            this.remainingTime.Interval = 1;
            this.remainingTime.Tick += new System.EventHandler(this.remainingTime_Tick);
            // 
            // totalScoreLabel
            // 
            this.totalScoreLabel.AutoSize = true;
            this.totalScoreLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(112)))), ((int)(((byte)(112)))));
            this.totalScoreLabel.Font = new System.Drawing.Font("Montel", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel, ((byte)(238)));
            this.totalScoreLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.totalScoreLabel.Location = new System.Drawing.Point(180, 1029);
            this.totalScoreLabel.Name = "totalScoreLabel";
            this.totalScoreLabel.Size = new System.Drawing.Size(140, 30);
            this.totalScoreLabel.TabIndex = 13;
            this.totalScoreLabel.Text = "totalScore";
            this.totalScoreLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // remainingTimeLabel
            // 
            this.remainingTimeLabel.AutoSize = true;
            this.remainingTimeLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(107)))), ((int)(((byte)(107)))));
            this.remainingTimeLabel.Font = new System.Drawing.Font("Montel", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel, ((byte)(238)));
            this.remainingTimeLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.remainingTimeLabel.Location = new System.Drawing.Point(1792, 1029);
            this.remainingTimeLabel.Name = "remainingTimeLabel";
            this.remainingTimeLabel.Size = new System.Drawing.Size(201, 30);
            this.remainingTimeLabel.TabIndex = 14;
            this.remainingTimeLabel.Text = "remainingTime";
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
            this.restartButton.Click += new System.EventHandler(this.restartButton_Click);
            this.restartButton.MouseEnter += new System.EventHandler(this.restartButton_MouseEnter);
            this.restartButton.MouseLeave += new System.EventHandler(this.restartButton_MouseLeave);
            // 
            // bottomPanelBox
            // 
            this.bottomPanelBox.BackColor = System.Drawing.Color.Black;
            this.bottomPanelBox.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bottomPanelBox.Image = global::progpara_xonix.Properties.Resources.StartGame_bottomPanel;
            this.bottomPanelBox.Location = new System.Drawing.Point(0, 1000);
            this.bottomPanelBox.Name = "bottomPanelBox";
            this.bottomPanelBox.Size = new System.Drawing.Size(1920, 80);
            this.bottomPanelBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.bottomPanelBox.TabIndex = 4;
            this.bottomPanelBox.TabStop = false;
            // 
            // StartGame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.Controls.Add(this.remainingTimeLabel);
            this.Controls.Add(this.totalScoreLabel);
            this.Controls.Add(this.mapCoverageLabel);
            this.Controls.Add(this.pauseScreenPanel);
            this.Controls.Add(this.bottomPanelBox);
            this.DoubleBuffered = true;
            this.Name = "StartGame";
            this.Size = new System.Drawing.Size(1920, 1080);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.StartGame_Paint);
            this.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.StartGame_PreviewKeyDown);
            this.pauseScreenPanel.ResumeLayout(false);
            this.pauseScreenMenuPanel.ResumeLayout(false);
            this.pauseScreenMenuPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.time)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.score)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.exitButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.resumeButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.restartButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bottomPanelBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Timer playerTimer;
        private System.Windows.Forms.PictureBox bottomPanelBox;
        private System.Windows.Forms.Timer enemyTimer;
        private System.Windows.Forms.Panel pauseScreenPanel;
        private System.Windows.Forms.Timer remainingTime;
        private System.Windows.Forms.Label mapCoverageLabel;
        private System.Windows.Forms.Panel pauseScreenMenuPanel;
        private System.Windows.Forms.Label timeLabel;
        private System.Windows.Forms.Label scoreLabel;
        private System.Windows.Forms.PictureBox time;
        private System.Windows.Forms.PictureBox score;
        private System.Windows.Forms.PictureBox exitButton;
        private System.Windows.Forms.PictureBox resumeButton;
        private System.Windows.Forms.PictureBox restartButton;
        private System.Windows.Forms.Label totalScoreLabel;
        private System.Windows.Forms.Label remainingTimeLabel;
    }
}
