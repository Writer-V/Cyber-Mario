using CyberMario.Graphics;
using Microsoft.Xna.Framework;

namespace CyberMario.Entities;

public class Player : Actor
{
    public override Point Size { get; } = new(17, 34);

    public Player(AnimationSet animations) : base(animations)
    {
    }
}
