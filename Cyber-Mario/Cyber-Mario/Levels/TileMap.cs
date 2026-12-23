using CyberMario.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CyberMario.Levels;

public class TileMap
{
    private static readonly Color _solidColor = new(45, 50, 85);
    private readonly LevelData _data;
    private readonly Texture2D _pixel;

    public int TileSize { get; }
    public Point Size => new(_data.SizeX, _data.SizeY);

    public TileMap(LevelData data, TextureManager textures, int tileSize)
    {
        _data = data;
        _pixel = textures.Pixel;
        TileSize = tileSize;
    }

    public bool IsInside(Point tile) =>
        tile.X >= 0 && tile.Y >= 0 && tile.X < _data.SizeX && tile.Y < _data.SizeY;

    public TileType GetTile(Point tile) => _data.Tiles[IndexOf(tile)];

    public void SetTile(Point tile, TileType type) => _data.Tiles[IndexOf(tile)] = type;

    public bool IsSolid(int x, int y)
    {
        if (x < 0 || x >= _data.SizeX)
            return true;
        if (y < 0 || y >= _data.SizeY)
            return false;
        return GetTile(new Point(x, y)) == TileType.Solid;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        for (int y = 0; y < _data.SizeY; y++)
        {
            for (int x = 0; x < _data.SizeX; x++)
            {
                if (GetTile(new Point(x, y)) == TileType.Empty)
                    continue;
                Rectangle area = new(x * TileSize, y * TileSize, TileSize, TileSize);
                spriteBatch.Draw(_pixel, area, _solidColor);
            }
        }
    }

    private int IndexOf(Point tile) => tile.Y * _data.SizeX + tile.X;
}
