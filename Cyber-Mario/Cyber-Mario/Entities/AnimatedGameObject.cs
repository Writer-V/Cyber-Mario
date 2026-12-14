using CyberMario.Graphics;

namespace CyberMario.Entities;
public abstract class AnimatedGameObject : GameObject
{
    protected SpriteAnimator _animator;
    public AnimatedGameObject(AnimationSet animations)
    {
        _animator = new SpriteAnimator(animations);
    }
}