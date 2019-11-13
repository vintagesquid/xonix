using System;
using System.Drawing;

namespace progpara_xonix {
    public class EnemyAnt : Ant {
        int dx, dy;
        public int X {
            get { return x; }
        }
        public int Y {
            get { return y; }
        }
        public EnemyAnt(int hossz, int szel) : base() {
            // Initialize direction in which ants move
            Random r = new Random(Guid.NewGuid().GetHashCode());
            dx = r.Next(0, 1);
            dy = r.Next(0, 1);
            x = r.Next(1, hossz - 1);
            y = r.Next(1, szel - 1);
        }
        // Move the ants
        public void Move(Grid g)
        {
            g.grid[x, y] = ' ';
            if (dx == 0 && dy == 0)
            { // bal fel
              // Top left corner bounce
                if (g.grid[x - 1, y] == 'W' && g.grid[x, y - 1] == 'W' && g.grid[x - 1, y - 1] == 'W')
                {
                    // Bounce jobb le
                    dx = 1; dy = 1;
                    x++; y++;
                    // Left wall bounce
                }
                else if (g.grid[x, y - 1] == 'W')
                {
                    // Bounce jobb fel
                    dx = 1; dy = 0;
                    x--; y++;
                    // Top wall bounce
                }
                else if (g.grid[x - 1, y] == 'W')
                {
                    // Bounce bal le
                    dx = 0; dy = 1;
                    x++; y--;
                }
                else
                {
                    x--; y--;
                }
            }
            else if (dx == 0 && dy == 1)
            { // bal le
              // Bottom left corner bounce
                if (g.grid[x + 1, y] == 'W' && g.grid[x, y - 1] == 'W' && g.grid[x + 1, y - 1] == 'W')
                {
                    // Bounce jobb fel
                    dx = 1; dy = 0;
                    x--; y++;
                    // Left wall bounce
                }
                else if (g.grid[x, y - 1] == 'W')
                {
                    // Bounce jobb le
                    dx = 1; dy = 1;
                    x++; y++;
                    // Bottom wall bounce
                }
                else if (g.grid[x + 1, y] == 'W')
                {
                    // Bounce bal fel
                    dx = 0; dy = 0;
                    x--; y--;
                }
                else
                {
                    x++; y--;
                }
            }
            else if (dx == 1 && dy == 0)
            { // jobb fel
              // Top right corner bounce
                if (g.grid[x - 1, y] == 'W' && g.grid[x, y + 1] == 'W' && g.grid[x - 1, y + 1] == 'W')
                {
                    // Bounce bal le
                    dx = 0; dy = 1;
                    x++; y--;
                    // Right wall bounce
                }
                else if (g.grid[x, y + 1] == 'W')
                {
                    // Bounce bal fel
                    dx = 0; dy = 0;
                    x--; y--;
                    // Top wall bounce
                }
                else if (g.grid[x - 1, y] == 'W')
                {
                    // Bounce jobb le
                    dx = 1; dy = 1;
                    x++; y++;
                }
                else
                {
                    x--; y++;
                }
            }
            else if (dx == 1 && dy == 1)
            { // jobb le
              // Bottom right corner bounce
                if (g.grid[x + 1, y] == 'W' && g.grid[x, y + 1] == 'W' && g.grid[x + 1, y + 1] == 'W')
                {
                    // Bounce bal fel
                    dx = 0; dy = 0;
                    x--; y--;
                    // Bottom wall bounce
                }
                else if (g.grid[x + 1, y] == 'W')
                {
                    // Bounce jobb fel
                    dx = 1; dy = 0;
                    x--; y++;
                    // Right wall bounce
                }
                else if (g.grid[x, y + 1] == 'W')
                {
                    // Bounce bal le
                    dx = 0; dy = 1;
                    x++; y--;
                }
                else
                {
                    x++; y++;
                }
            }
            g.grid[x, y] = 'E';
        }
        public Rectangle GetPosition()
        {
            return new Rectangle(X*20, Y*20, 20, 20);
        }
    }
}
