using CyberMario.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CyberMario.GameStates;
public class SandboxState : GameState
{
    private SpriteAnimator _demoAnimator;
    public SandboxState(GameContext context) : base(context)
    {
        _demoAnimator = new SpriteAnimator(
            new(context.Texture.Get("player/player"), 48, 48, false, AnimSequenceType.IdleRight,
                (AnimSequenceType.IdleRight,    new(0,0),   4, 12, true, new(13, 47)),
                (AnimSequenceType.MoveRight,    new(0,48),  6, 12, true, new(13, 47)),
                (AnimSequenceType.JumpRight,    new(0,96),  4, 12, true, new(13, 47)),
                (AnimSequenceType.HitRight,     new(0,144), 4, 12, true, new(13, 47)),
                (AnimSequenceType.DeathRight,   new(0,192), 6, 12, true, new(13, 47))),
            initialAnimType: AnimSequenceType.IdleRight);
    }

    public override void Update(GameTime gameTime)
    {
        _demoAnimator.Update((float)gameTime.ElapsedGameTime.TotalSeconds);
    }

    public override void Draw(SpriteBatch spriteBatch, GameTime gameTime)
    {
        spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        _demoAnimator.Draw(spriteBatch, new Vector2(100, 100));
        spriteBatch.End();
    }
}