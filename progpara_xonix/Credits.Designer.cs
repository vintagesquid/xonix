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
            this.algorithmBox = new System.Windows.Forms.PictureBox();
            this.lineBox = new System.Windows.Forms.PictureBox();
            this.graphicsBox = new System.Windows.Forms.PictureBox();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.exitBoxcredits = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.algorithmBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lineBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.graphicsBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.exitBoxcredits)).BeginInit();
            this.SuspendLayout();
            // 
            // algorithmBox
            // 
            this.algorithmBox.BackColor = System.Drawing.Color.Transparent;
            this.algorithmBox.Image = global::progpara_xonix.Properties.Resources.Credits_algorithm;
            this.algorithmBox.Location = new System.Drawing.Point(865, 364);
            this.algorithmBox.Margin = new System.Windows.Forms.Padding(0);
            this.algorithmBox.Name = "algorithmBox";
            this.algorithmBox.Size = new System.Drawing.Size(185, 92);
            this.algorithmBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.algorithmBox.TabIndex = 7;
            this.algorithmBox.TabStop = false;
            this.algorithmBox.MouseEnter += new System.EventHandler(this.AlgorithmBox_MouseEnter);
            this.algorithmBox.MouseLeave += new System.EventHandler(this.AlgorithmBox_MouseLeave);
            // 
            // lineBox
            // 
            this.lineBox.BackColor = System.Drawing.Color.Transparent;
            this.lineBox.Image = global::progpara_xonix.Properties.Resources.Credits_line;
            this.lineBox.Location = new System.Drawing.Point(649, 538);
            this.lineBox.Margin = new System.Windows.Forms.Padding(0);
            this.lineBox.Name = "lineBox";
            this.lineBox.Size = new System.Drawing.Size(623, 5);
            this.lineBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.lineBox.TabIndex = 8;
            this.lineBox.TabStop = false;
            // 
            // graphicsBox
            // 
            this.graphicsBox.BackColor = System.Drawing.Color.Transparent;
            this.graphicsBox.Image = global::progpara_xonix.Properties.Resources.Credits_graphics;
            this.graphicsBox.Location = new System.Drawing.Point(704, 617);
            this.graphicsBox.Margin = new System.Windows.Forms.Padding(0);
            this.graphicsBox.Name = "graphicsBox";
            this.graphicsBox.Size = new System.Drawing.Size(509, 105);
            this.graphicsBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.graphicsBox.TabIndex = 9;
            this.graphicsBox.TabStop = false;
            this.graphicsBox.MouseEnter += new System.EventHandler(this.GraphicsBox_MouseEnter);
            this.graphicsBox.MouseLeave += new System.EventHandler(this.GraphicsBox_MouseLeave);
            // 
            // exitBoxcredits
            // 
            this.exitBoxcredits.BackColor = System.Drawing.Color.Transparent;
            this.exitBoxcredits.Image = global::progpara_xonix.Properties.Resources.PauseScreen_exit;
            this.exitBoxcredits.Location = new System.Drawing.Point(938, 920);
            this.exitBoxcredits.Margin = new System.Windows.Forms.Padding(0);
            this.exitBoxcredits.Name = "exitBoxcredits";
            this.exitBoxcredits.Size = new System.Drawing.Size(53, 22);
            this.exitBoxcredits.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.exitBoxcredits.TabIndex = 10;
            this.exitBoxcredits.TabStop = false;
            this.exitBoxcredits.Click += new System.EventHandler(this.ExitBoxcredits_Click);
            this.exitBoxcredits.MouseEnter += new System.EventHandler(this.ExitBoxcredits_MouseEnter);
            this.exitBoxcredits.MouseLeave += new System.EventHandler(this.ExitBoxcredits_MouseLeave);
            // 
            // Credits
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::progpara_xonix.Properties.Resources.background;
            this.Controls.Add(this.exitBoxcredits);
            this.Controls.Add(this.graphicsBox);
            this.Controls.Add(this.lineBox);
            this.Controls.Add(this.algorithmBox);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.Name = "Credits";
            this.Size = new System.Drawing.Size(1920, 1080);
            this.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.Credits_PreviewKeyDown_1);
            ((System.ComponentModel.ISupportInitialize)(this.algorithmBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lineBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.graphicsBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.exitBoxcredits)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.PictureBox algorithmBox;
        private System.Windows.Forms.PictureBox lineBox;
        private System.Windows.Forms.PictureBox graphicsBox;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.PictureBox exitBoxcredits;
    }
}
