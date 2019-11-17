using System;
using System.Drawing;

namespace progpara_xonix
{
    public class PlayerAnt : Ant {
        private bool OnEnemyTerritory;

        public Rectangle RectPlayer { get; set; }

        public PlayerAnt(int posX, int posY, Grid g) : base() {
            RectPlayer = new Rectangle(posX, posY, 20, 20);
            OnEnemyTerritory = false;
            //g.grid[posX, posY] = 'P';
        }

        public void Move(int posX, int posY, Grid g) {
            if(g.grid[posX / 20, posY / 20] == 'P') {
                throw new GameOverException();
            }
            if(g.grid[posX / 20, posY / 20] == 'W' && this.OnEnemyTerritory == true) {
                g.Fill();
                this.OnEnemyTerritory = false;
            }
            if(g.grid[posX / 20, posY / 20] == ' ') {
                g.grid[posX / 20, posY / 20] = 'P';
                this.OnEnemyTerritory = true;
                this.x = posX / 20;
                this.y = posY / 20;
            }
            RectPlayer = new Rectangle(posX, posY, 20, 20);
        }
    }
}
