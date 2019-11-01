using System;

namespace progpara_xonix
{
    public class Grid
    {
		char[,] grid;
		protected int M, N;
		PlayerAnt Player;
		EnemyAnt[] Enemies;

        public Grid(int M, int N)
        {
			grid = new char[M, N];
			this.M = M;
			this.N = N;
			// Initalize grid
			for (int i = 0; i < M; i++) {
                for(int j = 0; j < N; j++) {
					if(i == 0 || j == 0 || i == M-1 || j == N-1)grid[i, j] = '1';
                    else grid[i, j] = '0';
				}
			}
			// Create player and enemies
			Player = new PlayerAnt();
			Enemies = new EnemyAnt[4];
        }
		// Move all the enemies
		public void MoveEnemies() {
			foreach(var enemy in Enemies) {
				enemy.Move();
			}
		}
    }
}
