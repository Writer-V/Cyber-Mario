using Microsoft.Xna.Framework;

namespace CyberMario.Graphics;

public class Screen
{
    public Point Size { get; }
    public int TileSize { get; }

    public Screen(Point size, int tileSize = 32)
    {
        Size = size;
        TileSize = tileSize;
    }
}
