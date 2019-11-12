using System;
using System.Drawing;

namespace progpara_xonix {
    public class EnemyAnt : Ant {
        int dx, dy;
        public EnemyAnt(int hossz, int szel) : base() {
            // Initialize direction in which ants move
            Random r = new Random(Guid.NewGuid().GetHashCode());
            dx = r.Next(0, 1);
            dy = r.Next(0, 1);
            X = r.Next(1, hossz - 1);
            Y = r.Next(1, szel - 1);
        }
        // Move the ants
        public void Move(Grid g)
        {
            g.grid[X, Y] = ' ';
            if (dx == 0 && dy == 0)
            { // bal fel
              // Top left corner bounce
                if (g.grid[X - 1, Y] == 'W' && g.grid[X, Y - 1] == 'W' && g.grid[X - 1, Y - 1] == 'W')
                {
                    // Bounce jobb le
                    dx = 1; dy = 1;
                    X++; Y++;
                    // Left wall bounce
                }
                else if (g.grid[X, Y - 1] == 'W')
                {
                    // Bounce jobb fel
                    dx = 1; dy = 0;
                    X--; Y++;
                    // Top wall bounce
                }
                else if (g.grid[X - 1, Y] == 'W')
                {
                    // Bounce bal le
                    dx = 0; dy = 1;
                    X++; Y--;
                }
                else
                {
                    X--; Y--;
                }
            }
            else if (dx == 0 && dy == 1)
            { // bal le
              // Bottom left corner bounce
                if (g.grid[X + 1, Y] == 'W' && g.grid[X, Y - 1] == 'W' && g.grid[X + 1, Y - 1] == 'W')
                {
                    // Bounce jobb fel
                    dx = 1; dy = 0;
                    X--; Y++;
                    // Left wall bounce
                }
                else if (g.grid[X, Y - 1] == 'W')
                {
                    // Bounce jobb le
                    dx = 1; dy = 1;
                    X++; Y++;
                    // Bottom wall bounce
                }
                else if (g.grid[X + 1, Y] == 'W')
                {
                    // Bounce bal fel
                    dx = 0; dy = 0;
                    X--; Y--;
                }
                else
                {
                    X++; Y--;
                }
            }
            else if (dx == 1 && dy == 0)
            { // jobb fel
              // Top right corner bounce
                if (g.grid[X - 1, Y] == 'W' && g.grid[X, Y + 1] == 'W' && g.grid[X - 1, Y + 1] == 'W')
                {
                    // Bounce bal le
                    dx = 0; dy = 1;
                    X++; Y--;
                    // Right wall bounce
                }
                else if (g.grid[X, Y + 1] == 'W')
                {
                    // Bounce bal fel
                    dx = 0; dy = 0;
                    X--; Y--;
                    // Top wall bounce
                }
                else if (g.grid[X - 1, Y] == 'W')
                {
                    // Bounce jobb le
                    dx = 1; dy = 1;
                    X++; Y++;
                }
                else
                {
                    X--; Y++;
                }
            }
            else if (dx == 1 && dy == 1)
            { // jobb le
              // Bottom right corner bounce
                if (g.grid[X + 1, Y] == 'W' && g.grid[X, Y + 1] == 'W' && g.grid[X + 1, Y + 1] == 'W')
                {
                    // Bounce bal fel
                    dx = 0; dy = 0;
                    X--; Y--;
                    // Bottom wall bounce
                }
                else if (g.grid[X + 1, Y] == 'W')
                {
                    // Bounce jobb fel
                    dx = 1; dy = 0;
                    X--; Y++;
                    // Right wall bounce
                }
                else if (g.grid[X, Y + 1] == 'W')
                {
                    // Bounce bal le
                    dx = 0; dy = 1;
                    X++; Y--;
                }
                else
                {
                    X++; Y++;
                }
            }
            g.grid[X, Y] = 'E';
        }
        public Rectangle GetPosition()
        {
            return new Rectangle(X*20, Y*20, 20, 20);
        }
    }
}
