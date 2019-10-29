namespace progpara_xonix {
    partial class MainMenu {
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.panel1 = new System.Windows.Forms.Panel();
            this.quitBox = new System.Windows.Forms.PictureBox();
            this.creditsBox = new System.Windows.Forms.PictureBox();
            this.settingsBox = new System.Windows.Forms.PictureBox();
            this.startGameBox = new System.Windows.Forms.PictureBox();
            this.xonixBox = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.quitBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.creditsBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.settingsBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.startGameBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xonixBox)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.Control;
            this.panel1.BackgroundImage = global::progpara_xonix.Properties.Resources.background;
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.panel1.Controls.Add(this.quitBox);
            this.panel1.Controls.Add(this.creditsBox);
            this.panel1.Controls.Add(this.settingsBox);
            this.panel1.Controls.Add(this.startGameBox);
            this.panel1.Controls.Add(this.xonixBox);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1920, 1080);
            this.panel1.TabIndex = 0;
            // 
            // quitBox
            // 
            this.quitBox.BackColor = System.Drawing.Color.Transparent;
            this.quitBox.Image = global::progpara_xonix.Properties.Resources.Main_menu_quit;
            this.quitBox.Location = new System.Drawing.Point(875, 704);
            this.quitBox.Margin = new System.Windows.Forms.Padding(0);
            this.quitBox.Name = "quitBox";
            this.quitBox.Size = new System.Drawing.Size(170, 43);
            this.quitBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.quitBox.TabIndex = 4;
            this.quitBox.TabStop = false;
            this.quitBox.Click += new System.EventHandler(this.quitBox_Click);
            this.quitBox.MouseLeave += new System.EventHandler(this.quitBox_MouseLeave);
            this.quitBox.MouseMove += new System.Windows.Forms.MouseEventHandler(this.quitBox_MouseMove);
            // 
            // creditsBox
            // 
            this.creditsBox.BackColor = System.Drawing.Color.Transparent;
            this.creditsBox.Image = global::progpara_xonix.Properties.Resources.Main_menu_credits;
            this.creditsBox.Location = new System.Drawing.Point(875, 642);
            this.creditsBox.Margin = new System.Windows.Forms.Padding(0);
            this.creditsBox.Name = "creditsBox";
            this.creditsBox.Size = new System.Drawing.Size(170, 43);
            this.creditsBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.creditsBox.TabIndex = 3;
            this.creditsBox.TabStop = false;
            this.creditsBox.MouseLeave += new System.EventHandler(this.creditsBox_MouseLeave);
            this.creditsBox.MouseMove += new System.Windows.Forms.MouseEventHandler(this.creditsBox_MouseMove);
            // 
            // settingsBox
            // 
            this.settingsBox.BackColor = System.Drawing.Color.Transparent;
            this.settingsBox.Image = global::progpara_xonix.Properties.Resources.Main_menu_settings;
            this.settingsBox.Location = new System.Drawing.Point(875, 578);
            this.settingsBox.Margin = new System.Windows.Forms.Padding(0);
            this.settingsBox.Name = "settingsBox";
            this.settingsBox.Size = new System.Drawing.Size(170, 43);
            this.settingsBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.settingsBox.TabIndex = 2;
            this.settingsBox.TabStop = false;
            this.settingsBox.MouseLeave += new System.EventHandler(this.settingsBox_MouseLeave);
            this.settingsBox.MouseMove += new System.Windows.Forms.MouseEventHandler(this.settingsBox_MouseMove);
            // 
            // startGameBox
            // 
            this.startGameBox.BackColor = System.Drawing.Color.Transparent;
            this.startGameBox.Image = global::progpara_xonix.Properties.Resources.Main_menu_start_game;
            this.startGameBox.Location = new System.Drawing.Point(875, 515);
            this.startGameBox.Margin = new System.Windows.Forms.Padding(0);
            this.startGameBox.Name = "startGameBox";
            this.startGameBox.Size = new System.Drawing.Size(170, 43);
            this.startGameBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.startGameBox.TabIndex = 1;
            this.startGameBox.TabStop = false;
            this.startGameBox.Click += new System.EventHandler(this.startGameBox_Click);
            this.startGameBox.MouseLeave += new System.EventHandler(this.startGameBox_MouseLeave);
            this.startGameBox.MouseMove += new System.Windows.Forms.MouseEventHandler(this.startGameBox_MouseMove);
            // 
            // xonixBox
            // 
            this.xonixBox.AccessibleName = "";
            this.xonixBox.BackColor = System.Drawing.Color.Transparent;
            this.xonixBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.xonixBox.Image = global::progpara_xonix.Properties.Resources.Main_menu_xonix;
            this.xonixBox.Location = new System.Drawing.Point(746, 183);
            this.xonixBox.Name = "xonixBox";
            this.xonixBox.Size = new System.Drawing.Size(430, 103);
            this.xonixBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.xonixBox.TabIndex = 0;
            this.xonixBox.TabStop = false;
            this.xonixBox.MouseLeave += new System.EventHandler(this.xonixBox_MouseLeave);
            this.xonixBox.MouseMove += new System.Windows.Forms.MouseEventHandler(this.xonixBox_MouseMove);
            // 
            // MainMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1920, 1080);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "MainMenu";
            this.Text = "Form1";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.quitBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.creditsBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.settingsBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.startGameBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xonixBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox xonixBox;
        private System.Windows.Forms.PictureBox startGameBox;
        private System.Windows.Forms.PictureBox settingsBox;
        private System.Windows.Forms.PictureBox quitBox;
        private System.Windows.Forms.PictureBox creditsBox;
    }
}

