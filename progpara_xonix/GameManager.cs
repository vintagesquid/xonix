using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace progpara_xonix {
    public partial class GameManager : Form {
        public GameManager() {
            InitializeComponent();
            this.Controls.Clear();
            MainMenu load = new MainMenu();
            this.Controls.Add(load);
            load.Select();
            load.Show();
        }
    }
}
