using System;
using CyberMario.Entities;
using CyberMario.Levels;
using Microsoft.Xna.Framework;

namespace CyberMario.Physics;

public class CollisionHandler
{
    private const float Gravity = 1500f;
    private const float MaxFallSpeed = 600f;
    private readonly MapLayout _layout;

    public CollisionHandler(MapLayout layout)
    {
        _layout = layout;
    }

    public void Move(Actor actor, float elapsed)
    {
        ApplyGravity(actor, elapsed);
        MoveX(actor, elapsed);
        MoveY(actor, elapsed);
        CheckLedge(actor);
    }

    private static void ApplyGravity(Actor actor, float elapsed)
    {
        float fallSpeed = Math.Min(actor.Velocity.Y + Gravity * elapsed, MaxFallSpeed);
        actor.Velocity = new Vector2(actor.Velocity.X, fallSpeed);
    }

    private void MoveX(Actor actor, float elapsed)
    {
        if (actor.Velocity.X == 0)
            return;

        bool isMovingRight = actor.Velocity.X > 0;
        float x = actor.Position.X + actor.Velocity.X * elapsed;
        int column = isMovingRight ? LastTile(x + actor.Size.X) : FirstTile(x);

        if (IsColumnBlocked(column, actor.Position.Y, actor.Size.Y))
        {
            x = isMovingRight
                ? column * _layout.TileSize - actor.Size.X
                : (column + 1) * _layout.TileSize;
            actor.Velocity = new Vector2(0, actor.Velocity.Y);
            actor.OnWallHit();
        }
        actor.Position = new Vector2(x, actor.Position.Y);
    }

    private void MoveY(Actor actor, float elapsed)
    {
        actor.IsOnGround = false;
        if (actor.Velocity.Y == 0)
            return;

        bool isFalling = actor.Velocity.Y > 0;
        float y = actor.Position.Y + actor.Velocity.Y * elapsed;
        int row = isFalling ? LastTile(y + actor.Size.Y) : FirstTile(y);

        if (IsRowBlocked(row, actor.Position.X, actor.Size.X))
        {
            y = isFalling
                ? row * _layout.TileSize - actor.Size.Y
                : (row + 1) * _layout.TileSize;
            actor.Velocity = new Vector2(actor.Velocity.X, 0);
            actor.IsOnGround = isFalling;
        }
        actor.Position = new Vector2(actor.Position.X, y);
    }

    private void CheckLedge(Actor actor)
    {
        if (!actor.IsOnGround || actor.Velocity.X == 0)
            return;

        int column = actor.Velocity.X > 0
            ? LastTile(actor.Position.X + actor.Size.X)
            : FirstTile(actor.Position.X);
        int rowBelow = LastTile(actor.Position.Y + actor.Size.Y) + 1;

        if (!_layout.IsSolid(column, rowBelow))
            actor.OnLedgeAhead();
    }

    private bool IsColumnBlocked(int column, float top, int height)
    {
        int lastRow = LastTile(top + height);
        for (int row = FirstTile(top); row <= lastRow; row++)
        {
            if (_layout.IsSolid(column, row))
                return true;
        }
        return false;
    }

    private bool IsRowBlocked(int row, float left, int width)
    {
        int lastColumn = LastTile(left + width);
        for (int column = FirstTile(left); column <= lastColumn; column++)
        {
            if (_layout.IsSolid(column, row))
                return true;
        }
        return false;
    }

    private int FirstTile(float startEdge) => (int)MathF.Floor(startEdge / _layout.TileSize);

    private int LastTile(float endEdge) => (int)MathF.Ceiling(endEdge / _layout.TileSize) - 1;
}
