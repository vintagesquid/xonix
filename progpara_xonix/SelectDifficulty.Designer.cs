namespace progpara_xonix {
    partial class SelectDifficulty {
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
            this.hardBox = new System.Windows.Forms.PictureBox();
            this.mediumBox = new System.Windows.Forms.PictureBox();
            this.easyBox = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.hardBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mediumBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.easyBox)).BeginInit();
            this.SuspendLayout();
            // 
            // hardBox
            // 
            this.hardBox.BackColor = System.Drawing.Color.Transparent;
            this.hardBox.Image = global::progpara_xonix.Properties.Resources.SelectDifficulty_hard;
            this.hardBox.Location = new System.Drawing.Point(927, 593);
            this.hardBox.Name = "hardBox";
            this.hardBox.Size = new System.Drawing.Size(65, 22);
            this.hardBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.hardBox.TabIndex = 2;
            this.hardBox.TabStop = false;
            this.hardBox.Click += new System.EventHandler(this.hardBox_Click);
            this.hardBox.MouseEnter += new System.EventHandler(this.hardBox_MouseEnter);
            this.hardBox.MouseLeave += new System.EventHandler(this.hardBox_MouseLeave);
            // 
            // mediumBox
            // 
            this.mediumBox.BackColor = System.Drawing.Color.Transparent;
            this.mediumBox.Image = global::progpara_xonix.Properties.Resources.SelectDifficulty_medium;
            this.mediumBox.Location = new System.Drawing.Point(915, 529);
            this.mediumBox.Name = "mediumBox";
            this.mediumBox.Size = new System.Drawing.Size(88, 23);
            this.mediumBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.mediumBox.TabIndex = 1;
            this.mediumBox.TabStop = false;
            this.mediumBox.Click += new System.EventHandler(this.mediumBox_Click);
            this.mediumBox.MouseEnter += new System.EventHandler(this.mediumBox_MouseEnter);
            this.mediumBox.MouseLeave += new System.EventHandler(this.mediumBox_MouseLeave);
            // 
            // easyBox
            // 
            this.easyBox.BackColor = System.Drawing.Color.Transparent;
            this.easyBox.Image = global::progpara_xonix.Properties.Resources.SelectDifficulty_easy;
            this.easyBox.Location = new System.Drawing.Point(929, 463);
            this.easyBox.Name = "easyBox";
            this.easyBox.Size = new System.Drawing.Size(62, 22);
            this.easyBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.easyBox.TabIndex = 0;
            this.easyBox.TabStop = false;
            this.easyBox.Click += new System.EventHandler(this.easyBox_Click);
            this.easyBox.MouseEnter += new System.EventHandler(this.easyBox_MouseEnter);
            this.easyBox.MouseLeave += new System.EventHandler(this.easyBox_MouseLeave);
            // 
            // SelectDifficulty
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::progpara_xonix.Properties.Resources.background;
            this.Controls.Add(this.hardBox);
            this.Controls.Add(this.mediumBox);
            this.Controls.Add(this.easyBox);
            this.Name = "SelectDifficulty";
            this.Size = new System.Drawing.Size(1920, 1080);
            this.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.SelectDifficulty_PreviewKeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.hardBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mediumBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.easyBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox easyBox;
        private System.Windows.Forms.PictureBox mediumBox;
        private System.Windows.Forms.PictureBox hardBox;
    }
}
