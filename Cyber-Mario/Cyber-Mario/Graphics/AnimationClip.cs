using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CyberMario.Graphics;
public record class AnimationClip
{
    // The animation texture.
    public Texture2D Texture { get; init; }

    // Time to display each frame
    public float TimePerFrame => 1f / FramesPerSec;

    // The frame width, height, and number of them.
    public int Frames { get; init; }
    public int FrameWidth { get; init; }
    public int FrameHeight { get; init; }
    public Point Origin { get; init; }
    private Point StartPos { get; init;}
    private int FramesPerSec { get; init; }
    public bool Loop { get; init; }
    public SpriteEffects ApplyEffect {get; init;} = SpriteEffects.None;
    public float Rotation {get; init;} = 0f;

    public AnimationClip(
        Texture2D texture, 
        int frames, 
        int frameWidth, 
        int frameHeight, 
        Point startPos, 
        bool loop = true,
        int framesPerSec = 12, 
        bool flipX = false, 
        bool flipY = false,
        float rotation = 0f,
        Point? origin = null)
    {
        Texture = texture; //For others to reference, if nothing else.
        Frames = frames;
        StartPos = startPos;
        Loop = loop;
        FramesPerSec = framesPerSec;
        Rotation = rotation;
        if(flipX) ApplyEffect |= SpriteEffects.FlipHorizontally;
        if(flipY) ApplyEffect |= SpriteEffects.FlipVertically;
        FrameWidth = frameWidth;
        FrameHeight = frameHeight;
        Origin = origin ?? new Point(FrameWidth / 2, FrameHeight / 2);
    }
    public Rectangle FrameRectangle(int frameNumber)
    {
        int columns = Texture.Width / FrameWidth;
        return new Rectangle(
            StartPos.X + frameNumber % columns * FrameWidth, 
            StartPos.Y + frameNumber / columns * FrameHeight, 
            FrameWidth, FrameHeight);
    }
}