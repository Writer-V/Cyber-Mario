using CyberMario.Graphics;
using CyberMario.Input;
using Microsoft.Xna.Framework;

namespace CyberMario.Entities;

public class Player : Actor
{
    private const float RunSpeed = 200f;
    private const float JumpSpeed = 620f;
    private const float JumpReleaseFactor = 0.9f;
    private readonly PlayerInputs _input;

    public override Point Size { get; } = new(17, 34);

    public Player(AnimationSet animations, PlayerInputs input) : base(animations)
    {
        _input = input;
    }

    public override void Update(GameTime gameTime)
    {
        int direction = _input.GetMoveAxis().X;
        if (direction != 0)
            IsFacingLeft = direction < 0;

        Velocity = new Vector2(direction * RunSpeed, GetVerticalSpeed());
        _animator.Play(ChooseAnimation(direction));
        base.Update(gameTime);
    }

    private float GetVerticalSpeed()
    {
        if (IsOnGround && _input.IsActionPressed(InputAction.Jump))
            return -JumpSpeed;
        if (Velocity.Y < 0 && _input.IsActionReleased(InputAction.Jump))
            return Velocity.Y * JumpReleaseFactor;
        return Velocity.Y;
    }

    private AnimSequenceType ChooseAnimation(int direction)
    {
        if (!IsOnGround)
            return IsFacingLeft ? AnimSequenceType.JumpLeft : AnimSequenceType.JumpRight;
        if (direction != 0)
            return IsFacingLeft ? AnimSequenceType.MoveLeft : AnimSequenceType.MoveRight;
        return IsFacingLeft ? AnimSequenceType.IdleLeft : AnimSequenceType.IdleRight;
    }
}
