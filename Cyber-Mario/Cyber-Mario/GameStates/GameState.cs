using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CyberMario.GameStates;
public abstract class GameState
{
    protected GameContext Context { get; private set; }
    public GameState(GameContext context)
    {
        Context = context;
    }
    public virtual void Enter()
    {
    }
    public virtual void Exit()
    {
    }
    public abstract void Update(GameTime gameTime);
    public abstract void Draw(SpriteBatch spriteBatch, GameTime gameTime);
}