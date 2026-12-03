using CyberMario.Audio;
using CyberMario.GameStates;
using CyberMario.Graphics;
using CyberMario.Input;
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

    public CyberMario()
    {
        _graphics = new GraphicsDeviceManager(this);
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
            States: _stateManager);
        AudioManager.Initialize(Content);
        _stateManager.Push(new SandboxState(_context));
    }

    protected override void Update(GameTime gameTime)
    {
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
