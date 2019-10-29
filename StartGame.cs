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
    public partial class StartGame : UserControl {
        public StartGame() {
            InitializeComponent();
        }

        Rectangle playerAnt;

        private void StartGame_Load(object sender, EventArgs e) {
            playerAnt = new Rectangle(10, 540, 25, 25);
        }

        private void panel1_Paint(object sender, PaintEventArgs e) {
            Graphics g = e.Graphics;
            Pen myPen = new Pen(Color.FromArgb(243, 85, 136), 6);
            g.DrawRectangle(myPen, playerAnt);
        }

        private void StartGame_KeyDown(object sender, KeyEventArgs e) {
            
        }
    }
}
