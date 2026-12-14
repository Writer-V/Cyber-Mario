using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CyberMario.Entities;

public abstract class GameObject
{
    public Vector2 Position { get; set; }
    public abstract Point Size { get; }
    public Rectangle Bounds => new(Position.ToPoint(), Size);
    public bool IsRemoved { get; protected set; }

    public void PlaceOnTile(Point tile, int tileSize)
    {
        Position = new Vector2(
            tile.X * tileSize + (tileSize - Size.X) / 2f,
            (tile.Y + 1) * tileSize - Size.Y);
    }

    public virtual void Update(GameTime gameTime)
    {
    }

    public abstract void Draw(SpriteBatch spriteBatch);
}
