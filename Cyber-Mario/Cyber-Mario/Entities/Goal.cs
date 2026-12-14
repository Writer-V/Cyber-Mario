using CyberMario.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CyberMario.Entities;

public class Goal : GameObject
{
    private readonly Texture2D _pixel;

    public override Point Size { get; } = new(32, 64);

    public Goal(TextureManager textures)
    {
        _pixel = textures.Pixel;
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_pixel, Bounds, Color.Gold);
    }
}
