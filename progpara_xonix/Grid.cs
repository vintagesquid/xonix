using System;
using System.Collections.Generic;
using System.Drawing;

namespace progpara_xonix {
    public class Grid {

        List<Rectangle> enemyTerritory = new List<Rectangle>();
        List<Rectangle> playerTerritory = new List<Rectangle>();
        List<int> colorOption = new List<int>();

        List<Rectangle> enemiesSpace = new List<Rectangle>();

		protected int M, N;
        protected int hossz, szel;
		private PlayerAnt player;
        private List<EnemyAnt> Enemies;
        public char[,] grid;

        public PlayerAnt Player {
            get { return player; }
            set { player = value; }
        }

        public List<Rectangle> EnemyTerritory {
            get { return enemyTerritory; }
            set { enemyTerritory = value; }
        }

        public List<Rectangle> PlayerTerritory {
            get { return playerTerritory; }
            set { playerTerritory = value; }
        }

        public List<Rectangle> EnemiesSpace {
            get { return enemiesSpace; }
            set { enemiesSpace = value; }
        }

        public List<int> ColorOption {
            get { return colorOption; }
            set { colorOption = value; }
        }

		
        public Grid(int M, int N) {
            // Initalize map
            for (int i = 0; i < M; i += 20) {
                for (int j = 0; j < N; j += 20) {
                    if (i == 0 || i == 20 || j == 0 || j == 20 || i == 1920 - 20 || i == 1920 - 40 || j == 1000 - 20 || j == 1000 - 40) {
                        Rectangle rectFrame = new Rectangle(i, j, 20, 20);
                        playerTerritory.Add(rectFrame);
                    }
                }
            }
            for (int i = 40; i < M-40; i += 20) {
                for (int j = 40; j < N-40; j += 20) {
                    Rectangle rectMap = new Rectangle(i, j, 20, 20);
                    enemyTerritory.Add(rectMap);
                    colorOption.Add(0);
                }
            }
            // Initalize grid
            grid = new char[M, N];
            this.M = M;
            this.N = N;
            hossz = M / 20;
            szel = N / 20;
            for(int i = 0; i < hossz; i++)
            {
                for(int j = 0; j < szel; j++)
                {
                    if (i == 0 || j == 0 || i == hossz - 1 || j == szel - 1) grid[i, j] = 'W';
                    else if (i == 1 || j == 1 || i == hossz - 2 || j == szel - 2) grid[i, j] = 'W';
                    else grid[i, j] = ' ';
                }
            }

            // Create player and enemies
            player = new PlayerAnt(M / 2, 0, this);
            Enemies = new List<EnemyAnt>();
            for(int i = 0; i < 4; i++)
            {
                Enemies.Add(new EnemyAnt(hossz, szel));
            }
        }

        public void TerritoryOccupation() {
            int index = 0;
            foreach (var rect in enemyTerritory) {
                if (player.RectPlayer.IntersectsWith(rect)) {
                    colorOption[index] = 1;
                    break;
                }
                index++;
            }
        }


        // Move all the enemies
        public void MoveEnemies() {
            enemiesSpace = new List<Rectangle>();
			foreach(var enemy in Enemies) {
				enemy.Move(this);
                enemiesSpace.Add(enemy.GetPosition());
			}
            //this.kiir();
		}

        public void kiir()
        {
            for (int i = 0; i < hossz; i++)
            {
                for (int j = 0; j < szel; j++)
                {
                    Console.Write(grid[i, j]);
                }
                Console.WriteLine();
            }
        }
    }
}
