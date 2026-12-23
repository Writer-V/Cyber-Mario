using CyberMario.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CyberMario.Entities;

public abstract class AnimatedGameObject : GameObject
{
    protected SpriteAnimator _animator;

    public AnimatedGameObject(AnimationSet animations)
    {
        _animator = new SpriteAnimator(animations);
    }

    public override void Update(GameTime gameTime)
    {
        _animator.Update((float)gameTime.ElapsedGameTime.TotalSeconds);
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        _animator.Draw(spriteBatch, new Vector2(Bounds.Center.X, Bounds.Bottom));
    }
}
