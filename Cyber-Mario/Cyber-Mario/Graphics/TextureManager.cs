using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace CyberMario.Graphics;
public class TextureManager
{
    private ContentManager? _content;
    private GraphicsDevice? _graphics;
    private readonly Dictionary<string, Texture2D> _textures = new();
    
    public Texture2D Pixel { get; private set; } = null!;
    public SpriteFont Font {get; private set;} = null!;
    public SpriteFont FontBig {get; private set;} = null!;
    public SpriteFont FontSmall {get; private set;} = null!;
    public TextureManager(ContentManager contentManager, GraphicsDevice graphicsDevice)
    {
        _content = contentManager;
        _graphics = graphicsDevice;
        Pixel = new(_graphics, 1, 1);
        Pixel.SetData([Color.White]);
        Font = _content.Load<SpriteFont>("ui/TextMedium");
        FontBig = _content.Load<SpriteFont>("ui/TextLarge");
        FontSmall = _content.Load<SpriteFont>("ui/TextSmall");
    }
    public Texture2D Get(string asset)
    {
        Texture2D? texture;
        if (_textures.TryGetValue(asset, out texture)) return texture;
        else
        {
            texture = _content.Load<Texture2D>(asset);
            _textures.Add(asset, texture);
        }
        return texture;
    }
    public void DrawBackground(SpriteBatch spriteBatch, string background, Point windowSize)
    {
        Texture2D tex = Get(background);
        float scaleFactor = MathHelper.Max(windowSize.X/(float)tex.Width, windowSize.Y/(float)tex.Height);
        spriteBatch.Draw(tex, new Rectangle(Point.Zero, windowSize),
        new Rectangle((int)((tex.Width - (windowSize.X/scaleFactor))/2f), 0, 
            (int)(windowSize.X/scaleFactor), (int)(windowSize.Y/scaleFactor)),
        Color.White);
    }
    public void Unload()
    {
        Pixel?.Dispose();
    }
}