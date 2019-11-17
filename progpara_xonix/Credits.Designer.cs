namespace progpara_xonix {
    partial class Credits {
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
            this.xonixBoxcredits = new System.Windows.Forms.PictureBox();
            this.algorithmBox = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.graphicsBox = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.xonixBoxcredits)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.algorithmBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.graphicsBox)).BeginInit();
            this.SuspendLayout();
            // 
            // xonixBoxcredits
            // 
            this.xonixBoxcredits.AccessibleName = "";
            this.xonixBoxcredits.BackColor = System.Drawing.Color.Transparent;
            this.xonixBoxcredits.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.xonixBoxcredits.Image = global::progpara_xonix.Properties.Resources.MainMenu_xonix;
            this.xonixBoxcredits.Location = new System.Drawing.Point(746, 183);
            this.xonixBoxcredits.Name = "xonixBoxcredits";
            this.xonixBoxcredits.Size = new System.Drawing.Size(430, 103);
            this.xonixBoxcredits.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.xonixBoxcredits.TabIndex = 6;
            this.xonixBoxcredits.TabStop = false;
            this.xonixBoxcredits.MouseEnter += new System.EventHandler(this.XonixBoxcredits_MouseEnter);
            this.xonixBoxcredits.MouseLeave += new System.EventHandler(this.XonixBoxcredits_MouseLeave);
            // 
            // algorithmBox
            // 
            this.algorithmBox.BackColor = System.Drawing.Color.Transparent;
            this.algorithmBox.Image = global::progpara_xonix.Properties.Resources.Credits_algorithm;
            this.algorithmBox.Location = new System.Drawing.Point(865, 530);
            this.algorithmBox.Margin = new System.Windows.Forms.Padding(0);
            this.algorithmBox.Name = "algorithmBox";
            this.algorithmBox.Size = new System.Drawing.Size(185, 92);
            this.algorithmBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.algorithmBox.TabIndex = 7;
            this.algorithmBox.TabStop = false;
            this.algorithmBox.MouseEnter += new System.EventHandler(this.AlgorithmBox_MouseEnter);
            this.algorithmBox.MouseLeave += new System.EventHandler(this.AlgorithmBox_MouseLeave);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = global::progpara_xonix.Properties.Resources.Credits_line;
            this.pictureBox1.Location = new System.Drawing.Point(649, 700);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(623, 5);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            // 
            // graphicsBox
            // 
            this.graphicsBox.BackColor = System.Drawing.Color.Transparent;
            this.graphicsBox.Image = global::progpara_xonix.Properties.Resources.Credits_graphics;
            this.graphicsBox.Location = new System.Drawing.Point(706, 780);
            this.graphicsBox.Margin = new System.Windows.Forms.Padding(0);
            this.graphicsBox.Name = "graphicsBox";
            this.graphicsBox.Size = new System.Drawing.Size(509, 105);
            this.graphicsBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.graphicsBox.TabIndex = 9;
            this.graphicsBox.TabStop = false;
            this.graphicsBox.MouseEnter += new System.EventHandler(this.GraphicsBox_MouseEnter);
            this.graphicsBox.MouseLeave += new System.EventHandler(this.GraphicsBox_MouseLeave);
            // 
            // Credits
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::progpara_xonix.Properties.Resources.background;
            this.Controls.Add(this.graphicsBox);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.algorithmBox);
            this.Controls.Add(this.xonixBoxcredits);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.Name = "Credits";
            this.Size = new System.Drawing.Size(1920, 1080);
            ((System.ComponentModel.ISupportInitialize)(this.xonixBoxcredits)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.algorithmBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.graphicsBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox xonixBoxcredits;
        private System.Windows.Forms.PictureBox algorithmBox;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox graphicsBox;
    }
}
