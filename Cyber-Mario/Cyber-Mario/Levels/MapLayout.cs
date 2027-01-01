using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CyberMario.Levels;

public class MapLayout
{
    private readonly LevelData _data;

    public int TileSize { get; }
    public Point Size => new(_data.SizeX, _data.SizeY);

    public MapLayout(LevelData data, int tileSize)
    {
        _data = data;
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

    public void Draw(SpriteBatch spriteBatch, TileMap tileMap)
    {
        for (int y = 0; y < _data.SizeY; y++)
        {
            for (int x = 0; x < _data.SizeX; x++)
            {
                Rectangle target = new(x * TileSize, y * TileSize, TileSize, TileSize);
                tileMap.Draw(spriteBatch, GetTile(new Point(x, y)), target);
            }
        }
    }

    private int IndexOf(Point tile) => tile.Y * _data.SizeX + tile.X;
}
