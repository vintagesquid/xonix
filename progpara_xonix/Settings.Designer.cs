namespace progpara_xonix {
    partial class SettingsImage {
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
            this.resolutionBox = new System.Windows.Forms.PictureBox();
            this.audioBox = new System.Windows.Forms.PictureBox();
            this.xonixBoxsettings = new System.Windows.Forms.PictureBox();
            this.fullscreenBox = new System.Windows.Forms.PictureBox();
            this.exitButtonsettings = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.resolutionBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.audioBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xonixBoxsettings)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fullscreenBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.exitButtonsettings)).BeginInit();
            this.SuspendLayout();
            // 
            // resolutionBox
            // 
            this.resolutionBox.BackColor = System.Drawing.Color.Transparent;
            this.resolutionBox.Image = global::progpara_xonix.Properties.Resources.Setting_resolution;
            this.resolutionBox.Location = new System.Drawing.Point(875, 578);
            this.resolutionBox.Margin = new System.Windows.Forms.Padding(0);
            this.resolutionBox.Name = "resolutionBox";
            this.resolutionBox.Size = new System.Drawing.Size(170, 43);
            this.resolutionBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.resolutionBox.TabIndex = 3;
            this.resolutionBox.TabStop = false;
            this.resolutionBox.MouseEnter += new System.EventHandler(this.ResolutionBox_MouseEnter);
            this.resolutionBox.MouseLeave += new System.EventHandler(this.ResolutionBox_MouseLeave);
            // 
            // audioBox
            // 
            this.audioBox.BackColor = System.Drawing.Color.Transparent;
            this.audioBox.Image = global::progpara_xonix.Properties.Resources.Setting_audio_off;
            this.audioBox.Location = new System.Drawing.Point(875, 642);
            this.audioBox.Margin = new System.Windows.Forms.Padding(0);
            this.audioBox.Name = "audioBox";
            this.audioBox.Size = new System.Drawing.Size(170, 43);
            this.audioBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.audioBox.TabIndex = 4;
            this.audioBox.TabStop = false;
            this.audioBox.Click += new System.EventHandler(this.AudioBox_Click);
            this.audioBox.MouseEnter += new System.EventHandler(this.AudioBox_MouseEnter);
            this.audioBox.MouseLeave += new System.EventHandler(this.AudioBox_MouseLeave);
            // 
            // xonixBoxsettings
            // 
            this.xonixBoxsettings.AccessibleName = "";
            this.xonixBoxsettings.BackColor = System.Drawing.Color.Transparent;
            this.xonixBoxsettings.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.xonixBoxsettings.Image = global::progpara_xonix.Properties.Resources.MainMenu_xonix;
            this.xonixBoxsettings.Location = new System.Drawing.Point(746, 183);
            this.xonixBoxsettings.Name = "xonixBoxsettings";
            this.xonixBoxsettings.Size = new System.Drawing.Size(430, 103);
            this.xonixBoxsettings.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.xonixBoxsettings.TabIndex = 5;
            this.xonixBoxsettings.TabStop = false;
            this.xonixBoxsettings.MouseEnter += new System.EventHandler(this.XonixBoxsettings_MouseEnter);
            this.xonixBoxsettings.MouseLeave += new System.EventHandler(this.XonixBoxsettings_MouseLeave);
            // 
            // fullscreenBox
            // 
            this.fullscreenBox.BackColor = System.Drawing.Color.Transparent;
            this.fullscreenBox.Image = global::progpara_xonix.Properties.Resources.Setting_fullscreen;
            this.fullscreenBox.Location = new System.Drawing.Point(875, 515);
            this.fullscreenBox.Margin = new System.Windows.Forms.Padding(0);
            this.fullscreenBox.Name = "fullscreenBox";
            this.fullscreenBox.Size = new System.Drawing.Size(170, 43);
            this.fullscreenBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.fullscreenBox.TabIndex = 6;
            this.fullscreenBox.TabStop = false;
            this.fullscreenBox.MouseEnter += new System.EventHandler(this.FullscreenBox_MouseEnter);
            this.fullscreenBox.MouseLeave += new System.EventHandler(this.FullscreenBox_MouseLeave);
            // 
            // exitButtonsettings
            // 
            this.exitButtonsettings.BackColor = System.Drawing.Color.Transparent;
            this.exitButtonsettings.Cursor = System.Windows.Forms.Cursors.HSplit;
            this.exitButtonsettings.Image = global::progpara_xonix.Properties.Resources.PauseScreen_exit;
            this.exitButtonsettings.Location = new System.Drawing.Point(936, 705);
            this.exitButtonsettings.Name = "exitButtonsettings";
            this.exitButtonsettings.Size = new System.Drawing.Size(53, 22);
            this.exitButtonsettings.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.exitButtonsettings.TabIndex = 8;
            this.exitButtonsettings.TabStop = false;
            this.exitButtonsettings.Visible = false;
            this.exitButtonsettings.MouseEnter += new System.EventHandler(this.ExitButtonsettings_MouseEnter);
            this.exitButtonsettings.MouseLeave += new System.EventHandler(this.ExitButtonsettings_MouseLeave);
            // 
            // SettingsImage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::progpara_xonix.Properties.Resources.background;
            this.Controls.Add(this.exitButtonsettings);
            this.Controls.Add(this.fullscreenBox);
            this.Controls.Add(this.xonixBoxsettings);
            this.Controls.Add(this.audioBox);
            this.Controls.Add(this.resolutionBox);
            this.Name = "SettingsImage";
            this.Size = new System.Drawing.Size(1920, 1080);
            this.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.SettingsImage_PreviewKeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.resolutionBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.audioBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xonixBoxsettings)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fullscreenBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.exitButtonsettings)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox resolutionBox;
        private System.Windows.Forms.PictureBox audioBox;
        private System.Windows.Forms.PictureBox xonixBoxsettings;
        private System.Windows.Forms.PictureBox fullscreenBox;
        private System.Windows.Forms.PictureBox exitButtonsettings;
    }
}
