using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using progpara_xonix.Properties;


namespace progpara_xonix {
    public partial class MainMenu : UserControl {
        //ImageProcessor imageProcessor = new ImageProcessor();
        public MainMenu() {
            InitializeComponent();
        }
        // 
        // xonixBox
        // 
        private void xonixBox_MouseLeave(object sender, EventArgs e) {
            xonixBox.Image = Resources.MainMenu_xonix;
        }
        private void xonixBox_MouseEnter(object sender, EventArgs e) {
            xonixBox.Image = ImageProcessor.AdjustBrightness(xonixBox.Image, 0.6f);
        }
        // 
        // startGameBox
        // 
        private void startGameBox_MouseLeave(object sender, EventArgs e) {
            startGameBox.Image = Resources.MainMenu_start_game;
        }
        private void startGameBox_MouseEnter(object sender, EventArgs e) {
            startGameBox.Image = ImageProcessor.AdjustBrightness(startGameBox.Image, 0.6f);

        }
        private void startGameBox_Click(object sender, EventArgs e) {
            this.Controls.Clear();
            StartGame load = new StartGame();
            this.Controls.Add(load);
            load.Select();
            load.Show();
        }
        // 
        // settingsBox
        // 
        private void settingsBox_MouseLeave(object sender, EventArgs e) {
            settingsBox.Image = Resources.MainMenu_settings;
        }
        private void settingsBox_MouseEnter(object sender, EventArgs e) {
            settingsBox.Image = ImageProcessor.AdjustBrightness(settingsBox.Image, 0.6f);
        }
        private void settingsBox_Click(object sender, EventArgs e) {
            this.Controls.Clear();
            SettingsImage load = new SettingsImage();
            this.Controls.Add(load);
            load.Select();
            load.Show();
        }
        // 
        // creditsBox
        // 
        private void creditsBox_MouseLeave(object sender, EventArgs e) {
            creditsBox.Image = Resources.MainMenu_credits;
        }
        private void creditsBox_MouseEnter(object sender, EventArgs e) {
            creditsBox.Image = ImageProcessor.AdjustBrightness(creditsBox.Image, 0.6f);
        }
        // 
        // quitBox
        // 
        private void quitBox_MouseLeave(object sender, EventArgs e) {
            quitBox.Image = Resources.MainMenu_quit;
        }
        private void quitBox_MouseEnter(object sender, EventArgs e) {
            quitBox.Image = ImageProcessor.AdjustBrightness(quitBox.Image, 0.6f);

        }

        private void quitBox_Click(object sender, EventArgs e) {
            Application.Exit();
        }

        private void CreditsBox_Click(object sender, EventArgs e) {
            
            this.Controls.Clear();
            Credits load = new Credits();
            this.Controls.Add(load);
            load.Select();
            load.Show();
            
        }
    }
}
