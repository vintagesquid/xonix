using progpara_xonix.Properties;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace progpara_xonix {
    public partial class StartGame : UserControl {
        private int x = 960;
        private int y = 0;
        private int xMove = 0;
        private int yMove = 0;
        private int numberOfEnemies = 0;
        private int prevScore = 0;

        private Stopwatch stopwatch = new Stopwatch();
        private Grid map;

        public StartGame(int numberOfEnemies, int totalScore = 0) {
            this.prevScore += totalScore;
            this.numberOfEnemies = numberOfEnemies;
            InitializeComponent();

            map = new Grid(1920, 1000, numberOfEnemies);
            stopwatch.Start();
        }


        
        private void StartGame_Paint(object sender, PaintEventArgs e) {
            this.DoubleBuffered = true; // to prevent screen flickering

            Brush playerTerritoryBrush = new SolidBrush(Color.FromArgb(255, 220, 220, 220));
            Brush enemyTerritoryBrush = new SolidBrush(Color.FromArgb(255, 166, 166, 166));
            Brush streakBrush = new SolidBrush(Color.FromArgb(125, 243, 85, 136));


            // Draw Map
            for (int i = 0; i < 1920; i += 20) {
                for (int j = 0; j < 1000; j += 20) {
                    if (map[(i / 20), (j / 20)] == 'W') {
                        Rectangle playerTerriotryRectangles = new Rectangle(i, j, 20, 20);
                        e.Graphics.FillRectangle(playerTerritoryBrush, playerTerriotryRectangles);
                    }
                    if (map[(i / 20), (j / 20)] == ' ') {
                        Rectangle enemyter = new Rectangle(i, j, 20, 20);
                        e.Graphics.FillRectangle(enemyTerritoryBrush, enemyter);
                    }
                    if (map[(i / 20), (j / 20)] == 'P') {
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
                togglePauseScreen();
            }
        }



        private void playerTimer_Tick(object sender, EventArgs e) {
            this.playerTimer.Interval = 18;
            // Player movement
            try {
                map.Player.Move(x, y, map);
            } catch (GameOverException) {
                showGameOverScreen();

            }

            if (x + xMove >= 0 && x + xMove < 1920) {
                x += xMove;
            }
            if (y + yMove >= 0 && y + yMove < 1000) {
                y += yMove;
            }

        }

        private void enemyTimer_Tick(object sender, EventArgs e) {
            scoreLabel.Text = (prevScore + map.TotalScore).ToString();
            timeLabel.Text = "NOT YET";
            // Enemy movement
            if (numberOfEnemies == 2) {
                this.enemyTimer.Interval = 20;
            } else if (numberOfEnemies == 4) {
                this.enemyTimer.Interval = 18;
            } else if (numberOfEnemies == 6) {
                this.enemyTimer.Interval = 15;
            }
            try {
                map.MoveEnemies();
            } catch (GameOverException) {
                showGameOverScreen();
            }
            Invalidate(); // to redraw

        }


        private void remainingTime_Tick(object sender, EventArgs e) {
            int StartTime = 90;
            int RemaingTime = StartTime - ((int)stopwatch.ElapsedMilliseconds / 1000);
           
            int totalScore = prevScore + map.TotalScore;

            mapCoverageLabel.Text = Math.Round(map.mapCoverage(), 2).ToString() + "%";
            totalScoreLabel.Text = totalScore.ToString();
            remainingTimeLabel.Text = RemaingTime.ToString();

            if (RemaingTime == 0) {
                showGameOverScreen();
            }
            if (map.mapCoverage() >= 65) {
                freezeGame();
                this.Controls.Clear();
                StartGame load = new StartGame(numberOfEnemies, totalScore);
                this.Controls.Add(load);
                load.Select();
                load.Show();
            }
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
            togglePauseScreen();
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
            StartGame load = new StartGame(numberOfEnemies);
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
            this.Controls.Clear();
            MainMenu load = new MainMenu();
            this.Controls.Add(load);
            load.Select();
            load.Show();
        }

        //
        // pauseScreen
        //
        private void togglePauseScreen() {
            pauseScreenPanel.Visible = !pauseScreenPanel.Visible;
            if (pauseScreenPanel.Visible) {
                freezeGame();
            } else {
                resumeGame();
            }
        }

        //
        // gameOverScreen
        //
        private void showGameOverScreen() {
            pauseScreenPanel.Visible = true;
            resumeButton.Visible = false;
            exitButton.Location = new System.Drawing.Point(90, 145);
            restartButton.Location = new System.Drawing.Point(62, 87);
            score.Visible = true;
            scoreLabel.Visible = true;
            time.Visible = true;
            timeLabel.Visible = true;

            freezeGame();
        }
        //
        // 
        //
        private void freezeGame() {
            playerTimer.Stop();
            enemyTimer.Stop();
            remainingTime.Stop();
            stopwatch.Stop();
        }

        private void resumeGame() {
            playerTimer.Start();
            enemyTimer.Start();
            remainingTime.Start();
            stopwatch.Start();
        }
    }
}
