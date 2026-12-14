using CyberMario.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CyberMario.Entities;

public class Player : Actor
{

    public override Point Size { get; } = new(17, 34);

    public Player(AnimationSet animations) : base(animations)
    {
        _animator = new SpriteAnimator(
            animations,
            initialAnimType: AnimSequenceType.IdleRight);
    }

    public override void Update(GameTime gameTime)
    {
        _animator.Update((float)gameTime.ElapsedGameTime.TotalSeconds);
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        _animator.Draw(spriteBatch, new Vector2(Bounds.Left, Bounds.Bottom));
    }
}
