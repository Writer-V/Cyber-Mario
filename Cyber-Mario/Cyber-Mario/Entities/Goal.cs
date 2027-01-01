using CyberMario.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CyberMario.Entities;

public class Goal : GameObject
{
    private readonly Texture2D _texture;

    public override Point Size { get; } = new(32, 64);

    public Goal(TextureManager textures)
    {
        _texture = textures.Pixel; // For now
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_texture, Bounds, Color.Gold);
    }
}
