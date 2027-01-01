using CyberMario.Graphics;
using Microsoft.Xna.Framework;

namespace CyberMario.Entities;

public abstract class Actor : AnimatedGameObject
{
    public Vector2 Velocity { get; set; }
    public bool IsOnGround { get; set; }
    public bool IsFacingLeft { get; protected set; }
    public Actor(AnimationSet animations) : base(animations)
    {
    }

    public virtual void OnWallHit()
    {
    }

    public virtual void OnLedgeAhead()
    {
    }
}
