using System;

namespace CyberMario.Graphics;
public class AnimTypeEventArgs : EventArgs
{
    public readonly AnimSequenceType Type;
    public AnimTypeEventArgs(AnimSequenceType type)
    {
        Type = type;
    }
}