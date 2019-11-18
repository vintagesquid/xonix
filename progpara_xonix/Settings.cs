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
    public partial class SettingsImage : UserControl {
        public SettingsImage() {
            InitializeComponent();
        }

        private void ResolutionBox_MouseLeave(object sender, EventArgs e) {
            resolutionBox.Image = Resources.Setting_resolution;
        }

        private void ResolutionBox_MouseEnter(object sender, EventArgs e) {
            resolutionBox.Image = ImageProcessor.AdjustBrightness(resolutionBox.Image, 0.6f);
        }

        private void AudioBox_MouseLeave(object sender, EventArgs e) {
           audioBox.Image = Resources.Setting_audio_off;
        }
        private void AudioBox_MouseEnter(object sender, EventArgs e) {
            audioBox.Image = ImageProcessor.AdjustBrightness(audioBox.Image, 0.6f);
        }

        private void AudioBox_Click(object sender, EventArgs e) {
           if (audioBox.Image == Resources.Setting_audio_off) {
                audioBox.Image = Resources.Setting_audio_on;
           } else {
                audioBox.Image = Resources.Setting_audio_off;
            }
        }
        private void XonixBoxsettings_MouseLeave(object sender, EventArgs e) {
            xonixBoxsettings.Image = Resources.MainMenu_xonix;
        }

        private void XonixBoxsettings_MouseEnter(object sender, EventArgs e) {
            xonixBoxsettings.Image = ImageProcessor.AdjustBrightness(xonixBoxsettings.Image, 0.6f);
        }

        private void FullscreenBox_MouseLeave(object sender, EventArgs e) {
            fullscreenBox.Image = Resources.Setting_fullscreen;
        }

        private void FullscreenBox_MouseEnter(object sender, EventArgs e) {
            fullscreenBox.Image = ImageProcessor.AdjustBrightness(fullscreenBox.Image, 0.6f);
        }
                

        private void SettingsImage_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e) {
            if (e.KeyData == Keys.Escape) {
                this.Controls.Clear();
                MainMenu load = new MainMenu();
                this.Controls.Add(load);
                load.Select();
                load.Show();
            }
        }

        private void ExitBoxsettings_MouseLeave(object sender, EventArgs e) {
            exitBoxsettings.Image = Resources.PauseScreen_exit;
        }

        private void ExitBoxsettings_MouseEnter(object sender, EventArgs e) {
            exitBoxsettings.Image = ImageProcessor.AdjustBrightness(exitBoxsettings.Image, 0.6f);
        }

        private void ExitBoxsettings_Click(object sender, EventArgs e) {
            this.Controls.Clear();
            MainMenu load = new MainMenu();
            this.Controls.Add(load);
            load.Select();
            load.Show();
        }
    }

        
}
