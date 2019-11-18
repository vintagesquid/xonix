using System;
using System.Collections.Generic;
using System.Drawing;

namespace progpara_xonix {
    public class Grid {

        List<Rectangle> enemiesSpace = new List<Rectangle>();

        protected int M, N;
        protected int length, width;
        private PlayerAnt player;
        private List<EnemyAnt> enemies;

        private char[,] grid;
        public char this[int index1, int index2] {
            get { return grid[index1, index2]; }
            set { grid[index1, index2] = value; }
        }

        public delegate int fnc(int x);
        fnc IncreaseScore = (x) => (x + 2);

        public PlayerAnt Player {
            get { return player; }
            set { player = value; }
        }

        public int TotalScore { get; set; }

        public List<Rectangle> EnemiesSpace {
            get { return enemiesSpace; }
            set { enemiesSpace = value; }
        }



        public Grid(int M, int N, int enemyCount = 4) {
            // Initalize grid
            this.M = M;
            this.N = N;
            length = M / 20;
            width = N / 20;
            TotalScore = 0;
            grid = new char[length, width];
            for (int i = 0; i < length; i++) {
                for (int j = 0; j < width; j++) {
                    if (i == 0 || j == 0 || i == length - 1 || j == width - 1) grid[i, j] = 'W';
                    else if (i == 1 || j == 1 || i == length - 2 || j == width - 2) grid[i, j] = 'W';
                    else grid[i, j] = ' ';
                }
            }

            // Create player and enemies
            player = new PlayerAnt(M / 2, 0, this);
            enemies = new List<EnemyAnt>();
            for (int i = 0; i < enemyCount; i++) {
                enemies.Add(new EnemyAnt(length, width));
            }
        }

        // Move all the enemies
        public void MoveEnemies() {
            enemiesSpace = new List<Rectangle>();
            foreach (var enemy in enemies) {
                enemy.Move(this);
                enemiesSpace.Add(enemy.GetPosition());
            }
        }

        // Drop tiles around enemies
        private void Drop(int x, int y) {
            if (grid[x, y] == ' ') grid[x, y] = 'T';
            if (grid[x - 1, y] == ' ') this.Drop(x - 1, y);
            if (grid[x + 1, y] == ' ') this.Drop(x + 1, y);
            if (grid[x, y - 1] == ' ') this.Drop(x, y - 1);
            if (grid[x, y + 1] == ' ') this.Drop(x, y + 1);
        }

        // Flood fill
        public void Fill() {
            foreach (var item in enemies) {
                this.Drop(item.X, item.Y);
            }
            for (int i = 0; i < length; i++)
                for (int j = 0; j < width; j++) {
                    if (grid[i, j] == 'T') {
                        grid[i, j] = ' ';
                    } else {
                        grid[i, j] = 'W';
                        TotalScore = IncreaseScore(TotalScore);
                    }
                }
        }

        public float mapCoverage() {
            float playerTerritoryCounter = 0;
            float enemyTerritoryCounter = 0;
            length = this.M / 20;
            width = this.N / 20;
            for (int i = 0; i < length; i++) {
                for (int j = 0; j < width; j++) {
                    if (i == 0 || j == 0 || i == length - 1 || j == width - 1) ;
                    else if (i == 1 || j == 1 || i == length - 2 || j == width - 2) ;
                    else if (grid[i, j] == 'W') {
                        playerTerritoryCounter++;
                    } else if (grid[i, j] == ' ' || grid[i, j] == 'P' || grid[i, j] == 'E') {
                        enemyTerritoryCounter++;
                    }
                }
            }
            return ((playerTerritoryCounter) / (playerTerritoryCounter + enemyTerritoryCounter)) * 100;
        }
    }
}
