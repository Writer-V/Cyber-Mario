using CyberMario.Graphics;
using Microsoft.Xna.Framework;

namespace CyberMario.Entities;

public class Enemy : Actor
{
    public EntityType Type { get; }

    public override Point Size { get; } = new(24, 46);

    public Enemy(EntityType type, AnimationSet animations) : base(animations)
    {
        Type = type;
    }
}
