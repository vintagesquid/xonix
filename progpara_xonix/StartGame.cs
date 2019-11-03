using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using System.Threading;

namespace progpara_xonix {
    public partial class StartGame : UserControl {
        private int x = 960;
        private int y = 0;
        private int xMove = 0;
        private int yMove = 0;
        public StartGame() {
            InitializeComponent();
        }

        List<Rectangle> enemyTerritory = new List<Rectangle>();
        List<Rectangle> playerTerritory = new List<Rectangle>();
        List<int> colorOption = new List<int>();

        private void StartGame_Load(object sender, EventArgs e) {
            for (int i = 0; i < 1920; i += 20) {
                for (int j = 0; j < 1000; j += 20) {
                    if (i == 0 || i == 20 || j == 0 || j == 20 || i == 1920 - 20 || i == 1920 - 40 || j == 1000 - 20 || j == 1000 - 40) {
                        Rectangle rectFrame = new Rectangle(i, j, 20, 20);
                        playerTerritory.Add(rectFrame);
                        //MessageBox.Show(rectList.Last().ToString());
                        //e.Graphics.FillRectangle(myBrush2, rectList.Last());
                    }
                }
            }
            for (int i = 40; i < 1880; i+=20) {
                for (int j = 40; j < 960; j+=20) {
                    Rectangle rectMap = new Rectangle(i, j, 20, 20);
                    enemyTerritory.Add(rectMap);
                    colorOption.Add(0);
                }
            }
        }

        private void StartGame_Paint(object sender, PaintEventArgs e) {
            this.DoubleBuffered = true; // to prevent screen flickering
           
            Brush redBrush = new SolidBrush(Color.Red);
            Brush greenBrush = new SolidBrush(Color.Green);
            Brush yellowBrush = new SolidBrush(Color.Yellow);


            int index = 0;
            foreach (var rect in playerTerritory) {
                e.Graphics.FillRectangle(greenBrush, rect);
            }
            foreach (var rect in enemyTerritory) {
                if (colorOption[index] == 0) {
                    e.Graphics.FillRectangle(redBrush, rect);
                } else if (colorOption[index] == 1) {
                    e.Graphics.FillRectangle(yellowBrush, rect);
                }
                index++;
            }

            Rectangle rectPlayer = new Rectangle(x, y, 20, 20);
            Image playerImage = new Bitmap(progpara_xonix.Properties.Resources.StarGame_player);
            TextureBrush playerBrush = new TextureBrush(playerImage);
            e.Graphics.FillRectangle(playerBrush, rectPlayer);

            index = 0;
            foreach (var rect in enemyTerritory) {
                if (rectPlayer.IntersectsWith(rect)) {
                    colorOption[index] = 1;
                    //e.Graphics.FillRectangle(redBrush, enemyTerritory[index]);
                    break;
                }
                index++;
                
            }
        }


        private void StartGame_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e) {
            if (e.KeyData == Keys.Right) {
                yMove = 0;
                xMove = 20;
            }
            if (e.KeyData == Keys.Left) {
                yMove = 0;
                xMove = -20;
            }
            if (e.KeyData == Keys.Down) {
                xMove = 0;
                yMove = 20;
            }
            if (e.KeyData == Keys.Up) {
                xMove = 0;
                yMove = -20;
            }
            // ADD: Pause screen
            if (e.KeyData == Keys.Escape) {
                Application.Exit();
            }
        }
        private void movePlayerTimer_Tick(object sender, EventArgs e) {
            if (x+xMove >= 0 && x+xMove < 1920) {
                x += xMove;
                //pictureBox1.Left += xMove;

            }
            if (y+yMove >= 0 && y+yMove < 1000) {
                y += yMove;
                //pictureBox1.Top += yMove;
            }



            // FOR DEBUG ONLY
            textBox1.Text = x.ToString();
            textBox2.Text = y.ToString();            

            Invalidate(); // to redraw
        }


    }
}
