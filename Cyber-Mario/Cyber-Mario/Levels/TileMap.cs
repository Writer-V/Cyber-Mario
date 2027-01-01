using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CyberMario.Levels;

public class TileMap
{
    private readonly Texture2D _texture;
    private readonly Dictionary<TileType, Rectangle> _sources = new();

    public TileMap(Texture2D texture, int sourceTileSize, params (TileType type, Point cell)[] tiles)
    {
        _texture = texture;
        foreach ((TileType type, Point cell) in tiles)
        {
            _sources.Add(type, new Rectangle(
                cell.X * sourceTileSize, cell.Y * sourceTileSize,
                sourceTileSize, sourceTileSize));
        }
    }

    public void Draw(SpriteBatch spriteBatch, TileType type, Rectangle target)
    {
        if (_sources.TryGetValue(type, out Rectangle source))
            spriteBatch.Draw(_texture, target, source, Color.White);
    }
}
