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
            x = r.Next(2, hossz - 2);
            y = r.Next(2, szel - 2);
        }
        // Move the ants
        public void Move(Grid grid) {
            grid[x, y] = ' ';
            if (dx == 0 && dy == 0) { // left up
                if (grid[x - 1, y - 1] == 'P') {
                    throw new GameOverException();
                }
                // Left wall/enemy bounce
                if ((grid[x, y - 1] == 'W' || grid[x, y - 1] == 'E') && grid[x - 1, y + 1] == ' ') {
                    // Bounce right up
                    dx = 1; dy = 0;
                    x--; y++;
                // Top wall/enemy bounce
                } else if ((grid[x - 1, y] == 'W' || grid[x - 1, y] == 'E') && grid[x + 1, y - 1] == ' ') {
                    // Bounce left down
                    dx = 0; dy = 1;
                    x++; y--;
                // Top left corner/enemy bounce
                } else if ((grid[x - 1, y - 1] == 'W' || grid[x - 1, y - 1] == 'E') && grid[x + 1, y + 1] == ' ') {
                    // Bounce right down
                    dx = 1; dy = 1;
                    x++; y++;
                } else if(grid[x - 1, y - 1] == ' ') {
                    x--; y--;
                }
            } else if (dx == 0 && dy == 1) { // left down
                if (grid[x + 1, y - 1] == 'P') {
                    throw new GameOverException();
                }
                // Left wall/enemy bounce
                if ((grid[x, y - 1] == 'W' || grid[x, y - 1] == 'E') && grid[x + 1, y + 1] == ' ') {
                    // Bounce right down
                    dx = 1; dy = 1;
                    x++; y++;
                // Bottom wall/enemy bounce
                } else if ((grid[x + 1, y] == 'W' || grid[x + 1, y] == 'E') && grid[x - 1, y - 1] == ' ') {
                    // Bounce left up
                    dx = 0; dy = 0;
                    x--; y--;
                // Bottom left corner/enemy bounce
                } else if ((grid[x + 1, y - 1] == 'W' || grid[x + 1, y - 1] == 'E') && grid[x - 1, y + 1] == ' ') {
                    // Bounce right up
                    dx = 1; dy = 0;
                    x--; y++;
                } else if(grid[x + 1, y - 1] == ' ') {
                    x++; y--;
                }
            } else if (dx == 1 && dy == 0) { // right down
                if (grid[x - 1, y + 1] == 'P') {
                    throw new GameOverException();
                }
                // Right wall/enemy bounce
                if ((grid[x, y + 1] == 'W' || grid[x, y + 1] == 'E') && grid[x - 1, y - 1] == ' ') {
                    // Bounce bal fel
                    dx = 0; dy = 0;
                    x--; y--;
                // Top wall/enemy bounce
                } else if ((grid[x - 1, y] == 'W' || grid[x - 1, y] == 'E') && grid[x + 1, y + 1] == ' ') {
                    // Bounce to bottom right
                    dx = 1; dy = 1;
                    x++; y++;
                // Top right corner/enemy bounce
                } else if ((grid[x - 1, y + 1] == 'W' || grid[x - 1, y + 1] == 'E') && grid[x + 1, y - 1] == ' ') {
                    // Bounce left down
                    dx = 0; dy = 1;
                    x++; y--;
                } else if(grid[x - 1, y + 1] == ' ') {
                    x--; y++;
                }
            } else if (dx == 1 && dy == 1) { // bottom right
                if (grid[x + 1, y + 1] == 'P') {
                    throw new GameOverException();
                }
                // Bottom wall/enemy bounce
                if ((grid[x + 1, y] == 'W' || grid[x + 1, y] == 'E') && grid[x - 1, y + 1] == ' ') {
                    // Bounce to right up
                    dx = 1; dy = 0;
                    x--; y++;
                // Right wall/enemy bounce
                } else if ((grid[x, y + 1] == 'W' || grid[x, y + 1] == 'E') && grid[x + 1, y - 1] == ' ') {
                    // Bounce to left down
                    dx = 0; dy = 1;
                    x++; y--;
                // Bottom right corner/enemy bounce
                } else if ((grid[x + 1, y + 1] == 'W' || grid[x + 1, y + 1] == 'E') && grid[x - 1, y - 1] == ' ') {
                    // Bounce left up
                    dx = 0; dy = 0;
                    x--; y--;
                } else if(grid[x + 1, y + 1] == ' ') {
                    x++; y++;
                }
            }
            grid[x, y] = 'E';
        }
        public Rectangle GetPosition() {
            return new Rectangle(x * 20, y * 20, 20, 20);
        }
    }
}
