using System;
using System.IO;
using CyberMario.Audio;
using CyberMario.GameStates;
using CyberMario.Graphics;
using CyberMario.Input;
using CyberMario.Levels;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace CyberMario;

public class CyberMario : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch = null!;
    private GameContext _context = null!;
    StateManager _stateManager = null!;
    private readonly Screen _screen = new(new Point(1280, 800), tileSize: 32);

    public CyberMario()
    {
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = _screen.Size.X,
            PreferredBackBufferHeight = _screen.Size.Y
        };
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _stateManager = new StateManager();
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _context = new GameContext(
            Texture: new TextureManager(Content, GraphicsDevice),
            Input: new PlayerInputs(),
            States: _stateManager,
            Screen: _screen,
            Levels: new LevelManager(GetLevelDirectory()));
        AudioManager.Initialize(Content);
        _stateManager.Push(new PlayState(_context, "level1"));
    }

    private static string GetLevelDirectory()
    { // Levels are in the project's Level directory in debug, but theoretically in user's Documents later.
#if DEBUG
        return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Levels"));
#else
        return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Cyber-Mario", "Levels");
#endif
    }

    protected override void Update(GameTime gameTime)
    {
        _context.Input.UpdateState(IsActive);
        _stateManager.Update(gameTime);
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);
        _stateManager.Draw(_spriteBatch, gameTime);
        base.Draw(gameTime);
    }
}
