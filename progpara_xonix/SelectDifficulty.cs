using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace progpara_xonix {
    public partial class SelectDifficulty : UserControl {
        private int difficulty = -1; //1-2 Easy, 3-5 Medium, 6-8 Hard
        public SelectDifficulty() {
            InitializeComponent();
        }
        //
        // easyBox
        //
        private void easyBox_MouseEnter(object sender, EventArgs e) {
            easyBox.Image = ImageProcessor.AdjustBrightness(easyBox.Image, 0.6f);
        }

        private void easyBox_MouseLeave(object sender, EventArgs e) {
            easyBox.Image = progpara_xonix.Properties.Resources.SelectDifficulty_easy;
        }


        private void easyBox_Click(object sender, EventArgs e) {
            difficulty = 2;
            loadGame();
        }
        //
        // mediumBox
        //
        private void mediumBox_MouseEnter(object sender, EventArgs e) {
            mediumBox.Image = ImageProcessor.AdjustBrightness(mediumBox.Image, 0.6f);
        }
        private void mediumBox_MouseLeave(object sender, EventArgs e) {
            mediumBox.Image = progpara_xonix.Properties.Resources.SelectDifficulty_medium;
        }
        private void mediumBox_Click(object sender, EventArgs e) {
            difficulty = 4;
            loadGame();
        }
        //
        // hardBox
        //
        private void hardBox_MouseEnter(object sender, EventArgs e) {
            hardBox.Image = ImageProcessor.AdjustBrightness(hardBox.Image, 0.6f);
        }
        private void hardBox_MouseLeave(object sender, EventArgs e) {
            hardBox.Image = progpara_xonix.Properties.Resources.SelectDifficulty_hard;
        }
        private void hardBox_Click(object sender, EventArgs e) {
                difficulty = 6;
                loadGame();
            }

        private void loadGame() {
            this.Controls.Clear();
            StartGame load = new StartGame(difficulty, 0);
            this.Controls.Add(load);
            load.Select();
            load.Show();
        }

        private void SelectDifficulty_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e) {
            if (e.KeyData == Keys.Escape) {
                this.Controls.Clear();
                MainMenu load = new MainMenu();
                this.Controls.Add(load);
                load.Select();
                load.Show();
            }
        }
    }





}
