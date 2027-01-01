using CyberMario.Graphics;
using Microsoft.Xna.Framework;

namespace CyberMario.Entities;

public class Enemy : Actor
{
    private const float WalkSpeed = 60f;

    public EntityType Type { get; }

    public override Point Size { get; } = new(24, 46);

    public Enemy(EntityType type, AnimationSet animations) : base(animations)
    {
        Type = type;
    }

    public override void Update(GameTime gameTime)
    {
        Velocity = new Vector2(IsFacingLeft ? -WalkSpeed : WalkSpeed, Velocity.Y);
        _animator.Play(IsFacingLeft ? AnimSequenceType.MoveLeft : AnimSequenceType.MoveRight);
        base.Update(gameTime);
    }

    public override void OnWallHit() => TurnAround();

    public override void OnLedgeAhead() => TurnAround();

    private void TurnAround() => IsFacingLeft = !IsFacingLeft;
}
