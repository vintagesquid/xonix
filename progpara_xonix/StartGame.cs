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
using System.Drawing.Imaging;
using progpara_xonix.Properties;

namespace progpara_xonix {
    public partial class StartGame : UserControl {
        private int x = 960;
        private int y = 0;
        private int xMove = 0;
        private int yMove = 0;

        private bool isPaused = false;
        public StartGame() {
            
            InitializeComponent();
        }

        
        Grid map = new Grid(1920, 1000);
        private void StartGame_Paint(object sender, PaintEventArgs e) {
            
            this.DoubleBuffered = true; // to prevent screen flickering

            Brush playerTerritoryBrush = new SolidBrush(Color.FromArgb(255, 220, 220, 220));
            Brush enemyTerritoryBrush = new SolidBrush(Color.FromArgb(255, 166, 166, 166));
            Brush streakBrush = new SolidBrush(Color.FromArgb(80, 205, 53, 85));


            // Draw Map
            for (int i = 0; i < 1920; i += 20) {
                for (int j = 0; j < 1000; j += 20) {
                    if (map.grid[(i / 20), (j / 20)] == 'W') {
                        Rectangle playerTerriotryRectangles = new Rectangle(i, j, 20, 20);
                        e.Graphics.FillRectangle(playerTerritoryBrush, playerTerriotryRectangles);
                    }
                    if (map.grid[(i / 20), (j / 20)] == ' ') {
                        Rectangle enemyter = new Rectangle(i, j, 20, 20);
                        e.Graphics.FillRectangle(enemyTerritoryBrush, enemyter);
                    }
                    if (map.grid[(i / 20), (j / 20)] == 'P') {
                        Rectangle enemyter = new Rectangle(i, j, 20, 20);
                        e.Graphics.FillRectangle(streakBrush, enemyter);
                    }
                }
            }

            
            // Draw enemies
            foreach (var rect in map.EnemiesSpace) {
                Image enemyImage = new Bitmap(progpara_xonix.Properties.Resources.StartGame_enemy);
                TextureBrush enemyBrush = new TextureBrush(enemyImage);
                e.Graphics.FillRectangle(enemyBrush, rect);
            }

            // Draw player
            Image playerImage = new Bitmap(progpara_xonix.Properties.Resources.StartGame_player);
            TextureBrush playerBrush = new TextureBrush(playerImage);
            e.Graphics.FillRectangle(playerBrush, map.Player.RectPlayer);
        }

        private void StartGame_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e) {
            // Controls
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
            // TODO: show pause screen
            if (e.KeyData == Keys.Escape) {
                if (isPaused) {
                    playerTimer.Start();
                    enemyTimer.Start();
                    pauseScreenPanel.Visible = false;
                    resumeButton.Visible = false;
                    restartButton.Visible = false;
                    exitButton.Visible = false;
                    isPaused = false;
                } else {
                    freezeGame();
                    resumeButton.Visible = true;
                    restartButton.Visible = true;
                    exitButton.Visible = true;
                    isPaused = true;
                }
            }
        }

        private void freezeGame() {
            playerTimer.Stop();
            enemyTimer.Stop();
            pauseScreenPanel.Visible = true;
        }
        private void playerTimer_Tick(object sender, EventArgs e) {
            this.playerTimer.Interval = 18;
            // Player movement
            try {
                map.Player.Move(x, y, map);
            } catch (GameOverException) {
                //TODO: show game over screen
                //Application.Exit();
                freezeGame();
                exitButton.Location = new System.Drawing.Point(90, 145);
                exitButton.Visible = true;
                restartButton.Location = new System.Drawing.Point(62, 87);
                restartButton.Visible = true;
                score.Visible = true;
                time.Visible = true;

            }

            if (x + xMove >= 0 && x + xMove < 1920) {
                x += xMove;
            }
            if (y + yMove >= 0 && y + yMove < 1000) {
                y += yMove;
            }


            // FOR DEBUG ONLY
            textBox1.Text = x.ToString();
            textBox2.Text = y.ToString();
            textBox3.Text = map.EnemiesSpace.Count.ToString();


            Invalidate(); // to redraw
        }


        //TODO: get dificculty
        private void enemyTimer_Tick(object sender, EventArgs e) {
            // Enemy movement
            this.enemyTimer.Interval = 20;
            map.MoveEnemies();
            //Invalidate();
        }


        //
        // Pause Screen
        //
        // resumeButton
        private void resumeButton_MouseEnter(object sender, EventArgs e) {
            resumeButton.Image = ImageProcessor.AdjustBrightness(resumeButton.Image, 2f);
        }
        private void resumeButton_MouseLeave(object sender, EventArgs e) {
            resumeButton.Image = Resources.PauseScreen_resume;
        }
        private void resume_Click_1(object sender, EventArgs e) {
            playerTimer.Start();
            enemyTimer.Start();
            pauseScreenPanel.Visible = false;
            resumeButton.Visible = false;
            restartButton.Visible = false;
            exitButton.Visible = false;
            isPaused = false;
        }
        // restartButton
        private void restartButton_MouseEnter(object sender, EventArgs e) {
            restartButton.Image = ImageProcessor.AdjustBrightness(restartButton.Image, 2f);
        }

        private void restartButton_MouseLeave(object sender, EventArgs e) {
            restartButton.Image = Resources.PauseScreen_restart;
        }
        private void restartButton_Click(object sender, EventArgs e) {
            this.Controls.Clear();
            StartGame load = new StartGame();
            this.Controls.Add(load);
            load.Select();
            load.Show();
        }
        // exitButton
        private void exitButton_MouseEnter(object sender, EventArgs e) {
            exitButton.Image = ImageProcessor.AdjustBrightness(exitButton.Image, 2f);
        }
        private void exitButton_MouseLeave(object sender, EventArgs e) {
            exitButton.Image = Resources.PauseScreen_exit;
        }
        private void exitButton_Click(object sender, EventArgs e) {
            //Application.Exit();
            this.Controls.Clear();
            MainMenu load = new MainMenu();
            this.Controls.Add(load);
            load.Select();
            load.Show();
        }

        //
        // GameOver screen
        //

    }
}
