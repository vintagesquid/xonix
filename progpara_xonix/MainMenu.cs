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
    public partial class MainMenu : Form {
        public MainMenu() {
            InitializeComponent();
        }
        // 
        // xonixBox
        // 
        private void xonixBox_MouseLeave(object sender, EventArgs e) {
            xonixBox.Image = Resources.MainMenu_xonix;
        }
        private void xonixBox_MouseMove(object sender, MouseEventArgs e) {
            xonixBox.Image = Resources.MainMenu_xonix_dark;
        }
        // 
        // startGameBox
        // 
        private void startGameBox_MouseLeave(object sender, EventArgs e) {
            startGameBox.Image = Resources.MainMenu_start_game;
        }
        private void startGameBox_MouseMove(object sender, MouseEventArgs e) {
            startGameBox.Image = Resources.MainMenu_start_game_dark;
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
        private void settingsBox_MouseMove(object sender, MouseEventArgs e) {
            settingsBox.Image = Resources.MainMenu_settings_dark;
        }
        // 
        // creditsBox
        // 
        private void creditsBox_MouseLeave(object sender, EventArgs e) {
            creditsBox.Image = Resources.MainMenu_credits;
        }

        private void creditsBox_MouseMove(object sender, MouseEventArgs e) {
            creditsBox.Image = Resources.MainMenu_credits_dark;

        }
        // 
        // quitBox
        // 
        private void quitBox_MouseLeave(object sender, EventArgs e) {
            quitBox.Image = Resources.MainMenu_quit;
        }

        private void quitBox_MouseMove(object sender, MouseEventArgs e) {
            quitBox.Image = Resources.MainMenu_quit_dark;
        }

        private void quitBox_Click(object sender, EventArgs e) {
            Application.Exit();
        }

    }
}
