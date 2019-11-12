using System;
using System.Drawing;

namespace progpara_xonix
{
    public class PlayerAnt : Ant {
        private Rectangle rectPlayer;

        public Rectangle RectPlayer {
            get { return rectPlayer; }
            set { rectPlayer = value; }
        }

        public PlayerAnt(int posX, int posY, Grid g) : base() {
            rectPlayer = new Rectangle(posX, posY, 20, 20);
            //g.grid[posX, posY] = 'P';
        }
    }
}
