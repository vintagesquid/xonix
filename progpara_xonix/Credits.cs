using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using progpara_xonix.Properties;

namespace progpara_xonix {
    public partial class Credits : UserControl {
        public Credits() {
            InitializeComponent();
        }

    

        private void AlgorithmBox_MouseLeave(object sender, EventArgs e) {
            algorithmBox.Image = Resources.Credits_algorithm;
        }

        private void AlgorithmBox_MouseEnter(object sender, EventArgs e) {
            algorithmBox.Image = ImageProcessor.AdjustBrightness(algorithmBox.Image, 0.6f);
        }

        private void GraphicsBox_MouseLeave(object sender, EventArgs e) {
            graphicsBox.Image = Resources.Credits_graphics;
        }

        private void GraphicsBox_MouseEnter(object sender, EventArgs e) {
            graphicsBox.Image = ImageProcessor.AdjustBrightness(graphicsBox.Image, 0.6f);
        }              

        private void Credits_PreviewKeyDown_1(object sender, PreviewKeyDownEventArgs e) {
            if (e.KeyData == Keys.Escape) {
                this.Controls.Clear();
                MainMenu load = new MainMenu();
                this.Controls.Add(load);
                load.Select();
                load.Show();
            }
        }

        private void ExitBoxcredits_MouseLeave(object sender, EventArgs e) {
            exitBoxcredits.Image = Resources.PauseScreen_exit;
        }

        private void ExitBoxcredits_MouseEnter(object sender, EventArgs e) {
            exitBoxcredits.Image = ImageProcessor.AdjustBrightness(exitBoxcredits.Image, 0.6f);
        }

        private void ExitBoxcredits_Click(object sender, EventArgs e) {
            this.Controls.Clear();
            MainMenu load = new MainMenu();
            this.Controls.Add(load);
            load.Select();
            load.Show();
        }
    }
}
