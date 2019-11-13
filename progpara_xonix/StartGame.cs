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


        Grid map = new Grid(1920, 1000);

        private void StartGame_Paint(object sender, PaintEventArgs e) {
            this.DoubleBuffered = true; // to prevent screen flickering
            
            Brush redBrush = new SolidBrush(Color.Red);
            Brush greenBrush = new SolidBrush(Color.Green);
            Brush yellowBrush = new SolidBrush(Color.Yellow);
            Brush blueBrush = new SolidBrush(Color.Blue);


            // Draw Map
            int index = 0;
            foreach (var rect in map.PlayerTerritory) {
                e.Graphics.FillRectangle(greenBrush, rect);
            }
            foreach (var rect in map.EnemyTerritory) {
                if (map.ColorOption[index] == 0) {
                    e.Graphics.FillRectangle(redBrush, rect);
                } else if (map.ColorOption[index] == 1) {
                    e.Graphics.FillRectangle(yellowBrush, rect);
                }
                index++;
            }
            foreach(var rect in map.EnemiesSpace)
            {
                e.Graphics.FillRectangle(blueBrush, rect);
            }

            // Draw player
            Image playerImage = new Bitmap(progpara_xonix.Properties.Resources.StarGame_player);
            TextureBrush playerBrush = new TextureBrush(playerImage);
            e.Graphics.FillRectangle(playerBrush, map.Player.RectPlayer);

            // Draw line after player on enemy territory
            map.TerritoryOccupation();
            

        }


        private void StartGame_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e) {
            // Contols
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
            // Player movement
            //map.Player = new PlayerAnt(x, y, map);
            map.Player.Move(x, y, map);
            if (x+xMove >= 0 && x+xMove < 1920) {
                x += xMove;
            }
            if (y+yMove >= 0 && y+yMove < 1000) {
                y += yMove;
            }

            // Enemy movement
            map.MoveEnemies();

            // FOR DEBUG ONLY
            textBox1.Text = x.ToString();
            textBox2.Text = y.ToString();            

            Invalidate(); // to redraw
        }


    }
}
