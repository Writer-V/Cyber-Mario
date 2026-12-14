using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using static CyberMario.Graphics.AnimSequenceType;

namespace CyberMario.Graphics;
public class AnimationSet
{
    public Texture2D Texture {get;}
    private readonly Dictionary<AnimSequenceType,AnimationClip> _clips = new();
    private readonly Dictionary<AnimSequenceType,AnimSequenceType> _resolved = new();
    public bool HasAnimType(AnimSequenceType type) => _clips.ContainsKey(type);
    public AnimSequenceType DefaultType {get;}
    public readonly int FrameWidth;
    public int FrameHeight {get;}
    public AnimationSet(
        Texture2D texture, 
        int frameWidth, int frameHeight, bool allowRotations,
        AnimSequenceType defaultType, 
        params (
            AnimSequenceType type, 
            Point startPos, 
            int frameCount, 
            int fps, 
            bool loop,
            Point? origin
            )[] rows)
    {
        Texture = texture;
        FrameWidth = frameWidth;
        FrameHeight = frameHeight;
        DefaultType = defaultType;
        for(int i = 0; i < rows.Length; i++)
        {
            _clips.Add(
                rows[i].type, 
                new AnimationClip(
                    texture,
                    rows[i].frameCount,
                    frameWidth, frameHeight,
                    rows[i].startPos,
                    rows[i].loop,
                    rows[i].fps,
                    origin: rows[i].origin));
        }
        //Using with to reflect existing ones to create bonus sequences.

        // Idle
        Mirror(IdleLeft, IdleRight);
        Mirror(IdleUpLeft, IdleUpRight);
        Mirror(IdleDownLeft, IdleDownRight);

        // Move
        Mirror(MoveLeft, MoveRight);
        Mirror(MoveUpLeft, MoveUpRight);
        Mirror(MoveDownLeft, MoveDownRight);

        // Jump
        Mirror(JumpLeft, JumpRight);
        Mirror(JumpUpLeft, JumpUpRight);
        Mirror(JumpDownLeft, JumpDownRight);

        // Melee
        Mirror(MeleeLeft, MeleeRight);
        Mirror(MeleeUpLeft, MeleeUpRight);
        Mirror(MeleeDownLeft, MeleeDownRight);

        // Ranged
        Mirror(RangedLeft, RangedRight);
        Mirror(RangedUpLeft, RangedUpRight);
        Mirror(RangedDownLeft, RangedDownRight);

        // Defend
        Mirror(DefendLeft, DefendRight);
        Mirror(DefendUpLeft, DefendUpRight);
        Mirror(DefendDownLeft, DefendDownRight);

        // Pose
        Mirror(PoseLeft, PoseRight);
        Mirror(PoseUpLeft, PoseUpRight);
        Mirror(PoseDownLeft, PoseDownRight);

        // Hit
        Mirror(HitLeft, HitRight);
        Mirror(HitUpLeft, HitUpRight);
        Mirror(HitDownLeft, HitDownRight);

        // Death
        Mirror(DeathLeft, DeathRight);
        Mirror(DeathUpLeft, DeathUpRight);
        Mirror(DeathDownLeft, DeathDownRight);

        //If allowed, create up and down from turned sides when possible.
        if(allowRotations)
        {
            // Idle
            if(!_clips.ContainsKey(AnimSequenceType.IdleUp))
            {
                if(_clips.ContainsKey(AnimSequenceType.IdleRight))
                    _clips.Add(AnimSequenceType.IdleUp, _clips[AnimSequenceType.IdleRight] with {Rotation = -MathHelper.PiOver2});
                else if(_clips.ContainsKey(AnimSequenceType.IdleLeft))
                    _clips.Add(AnimSequenceType.IdleUp, _clips[AnimSequenceType.IdleLeft] with {Rotation = MathHelper.PiOver2});
            }
            if(!_clips.ContainsKey(AnimSequenceType.IdleDown))
            {
                if(_clips.ContainsKey(AnimSequenceType.IdleRight))
                    _clips.Add(AnimSequenceType.IdleDown, _clips[AnimSequenceType.IdleRight] with {Rotation = MathHelper.PiOver2});
                else if(_clips.ContainsKey(AnimSequenceType.IdleLeft))
                    _clips.Add(AnimSequenceType.IdleDown, _clips[AnimSequenceType.IdleLeft] with {Rotation = -MathHelper.PiOver2});
            }
            
            // Move
            if(!_clips.ContainsKey(AnimSequenceType.MoveUp))
            {
                if(_clips.ContainsKey(AnimSequenceType.MoveRight))
                    _clips.Add(AnimSequenceType.MoveUp, _clips[AnimSequenceType.MoveRight] with {Rotation = -MathHelper.PiOver2});
                else if(_clips.ContainsKey(AnimSequenceType.MoveLeft))
                    _clips.Add(AnimSequenceType.MoveUp, _clips[AnimSequenceType.MoveLeft] with {Rotation = MathHelper.PiOver2});
            }
            if(!_clips.ContainsKey(AnimSequenceType.MoveDown))
            {
                if(_clips.ContainsKey(AnimSequenceType.MoveRight))
                    _clips.Add(AnimSequenceType.MoveDown, _clips[AnimSequenceType.MoveRight] with {Rotation = MathHelper.PiOver2});
                else if(_clips.ContainsKey(AnimSequenceType.MoveLeft))
                    _clips.Add(AnimSequenceType.MoveDown, _clips[AnimSequenceType.MoveLeft] with {Rotation = -MathHelper.PiOver2});
            }

            // Melee
            if(!_clips.ContainsKey(AnimSequenceType.MeleeUp))
            {
                if(_clips.ContainsKey(AnimSequenceType.MeleeRight))
                    _clips.Add(AnimSequenceType.MeleeUp, _clips[AnimSequenceType.MeleeRight] with {Rotation = -MathHelper.PiOver2});
                else if(_clips.ContainsKey(AnimSequenceType.MeleeLeft))
                    _clips.Add(AnimSequenceType.MeleeUp, _clips[AnimSequenceType.MeleeLeft] with {Rotation = MathHelper.PiOver2});
            }
            if(!_clips.ContainsKey(AnimSequenceType.MeleeDown))
            {
                if(_clips.ContainsKey(AnimSequenceType.MeleeRight))
                    _clips.Add(AnimSequenceType.MeleeDown, _clips[AnimSequenceType.MeleeRight] with {Rotation = MathHelper.PiOver2});
                else if(_clips.ContainsKey(AnimSequenceType.MeleeLeft))
                    _clips.Add(AnimSequenceType.MeleeDown, _clips[AnimSequenceType.MeleeLeft] with {Rotation = -MathHelper.PiOver2});
            }

            // Death
            if(!_clips.ContainsKey(AnimSequenceType.DeathUp))
            {
                if(_clips.ContainsKey(AnimSequenceType.DeathRight))
                    _clips.Add(AnimSequenceType.DeathUp, _clips[AnimSequenceType.DeathRight] with {Rotation = -MathHelper.PiOver2});
                else if(_clips.ContainsKey(AnimSequenceType.DeathLeft))
                    _clips.Add(AnimSequenceType.DeathUp, _clips[AnimSequenceType.DeathLeft] with {Rotation = MathHelper.PiOver2});
            }
            if(!_clips.ContainsKey(AnimSequenceType.DeathDown))
            {
                if(_clips.ContainsKey(AnimSequenceType.DeathRight))
                    _clips.Add(AnimSequenceType.DeathDown, _clips[AnimSequenceType.DeathRight] with {Rotation = MathHelper.PiOver2});
                else if(_clips.ContainsKey(AnimSequenceType.DeathLeft))
                    _clips.Add(AnimSequenceType.DeathDown, _clips[AnimSequenceType.DeathLeft] with {Rotation = -MathHelper.PiOver2});
            }

            // Hit
            if(!_clips.ContainsKey(AnimSequenceType.HitUp))
            {
                if(_clips.ContainsKey(AnimSequenceType.HitRight))
                    _clips.Add(AnimSequenceType.HitUp, _clips[AnimSequenceType.HitRight] with {Rotation = -MathHelper.PiOver2});
                else if(_clips.ContainsKey(AnimSequenceType.HitLeft))
                    _clips.Add(AnimSequenceType.HitUp, _clips[AnimSequenceType.HitLeft] with {Rotation = MathHelper.PiOver2});
            }
            if(!_clips.ContainsKey(AnimSequenceType.HitDown))
            {
                if(_clips.ContainsKey(AnimSequenceType.HitRight))
                    _clips.Add(AnimSequenceType.HitDown, _clips[AnimSequenceType.HitRight] with {Rotation = MathHelper.PiOver2});
                else if(_clips.ContainsKey(AnimSequenceType.HitLeft))
                    _clips.Add(AnimSequenceType.HitDown, _clips[AnimSequenceType.HitLeft] with {Rotation = -MathHelper.PiOver2});
            }

            // Pose
            if(!_clips.ContainsKey(AnimSequenceType.PoseUp))
            {
                if(_clips.ContainsKey(AnimSequenceType.PoseRight))
                    _clips.Add(AnimSequenceType.PoseUp, _clips[AnimSequenceType.PoseRight] with {Rotation = -MathHelper.PiOver2});
                else if(_clips.ContainsKey(AnimSequenceType.PoseLeft))
                    _clips.Add(AnimSequenceType.PoseUp, _clips[AnimSequenceType.PoseLeft] with {Rotation = MathHelper.PiOver2});
            }
            if(!_clips.ContainsKey(AnimSequenceType.PoseDown))
            {
                if(_clips.ContainsKey(AnimSequenceType.PoseRight))
                    _clips.Add(AnimSequenceType.PoseDown, _clips[AnimSequenceType.PoseRight] with {Rotation = MathHelper.PiOver2});
                else if(_clips.ContainsKey(AnimSequenceType.PoseLeft))
                    _clips.Add(AnimSequenceType.PoseDown, _clips[AnimSequenceType.PoseLeft] with {Rotation = -MathHelper.PiOver2});
            }
        }

        if(!_clips.ContainsKey(defaultType)) throw new ArgumentException("AnimationSet doesn't include default sequence");
    }

    private void Mirror(AnimSequenceType left, AnimSequenceType right)
    {
        if (_clips.TryGetValue(left, out AnimationClip? leftClip) && !_clips.ContainsKey(right))
            _clips.Add(right, Mirrored(leftClip));
        else if (_clips.TryGetValue(right, out AnimationClip? rightClip) && !_clips.ContainsKey(left))
            _clips.Add(left, Mirrored(rightClip));
    }

    private static AnimationClip Mirrored(AnimationClip clip) => clip with
    {
        ApplyEffect = clip.ApplyEffect ^ SpriteEffects.FlipHorizontally,
        Origin = new Point(clip.FrameWidth - clip.Origin.X, clip.Origin.Y)
    };

    public AnimationClip BestClipFor(AnimSequenceType type, out AnimSequenceType resultingType)
    {
        if (!_resolved.TryGetValue(type, out resultingType))
        {
            resultingType = FindBestType(type);
            _resolved.Add(type, resultingType);
        }
        return _clips[resultingType];
    }

    public AnimationClip BestClipFor(AnimSequenceType type)
    {
        return BestClipFor(type, out _);
    }

    private AnimSequenceType FindBestType(AnimSequenceType requested)
    {
        HashSet<AnimSequenceType> visited = new();
        Queue<AnimSequenceType> candidates = new();
        candidates.Enqueue(requested);
        while (candidates.Count > 0)
        {
            AnimSequenceType candidate = candidates.Dequeue();
            if (!visited.Add(candidate))
                continue;
            if (_clips.ContainsKey(candidate))
                return candidate;
            foreach (AnimSequenceType fallback in Fallbacks(candidate))
                candidates.Enqueue(fallback);
        }
        return DefaultType;
    }

    private static AnimSequenceType[] Fallbacks(AnimSequenceType type) => type switch
    {
        // Idle
        IdleLeft => [IdleUpLeft],
        IdleRight => [IdleUpRight],
        IdleUp => [IdleUpRight, IdleUpLeft],
        IdleDown => [IdleDownRight, IdleDownLeft],
        IdleUpLeft => [IdleLeft, IdleUp],
        IdleUpRight => [IdleRight, IdleUp],
        IdleDownLeft => [IdleLeft, IdleDown],
        IdleDownRight => [IdleRight, IdleDown],

        // Move
        MoveLeft => [MoveUpLeft, IdleLeft],
        MoveRight => [MoveUpRight, IdleRight],
        MoveUp => [MoveUpRight, MoveUpLeft],
        MoveDown => [MoveDownRight, MoveDownLeft],
        MoveUpLeft => [MoveLeft, MoveUp],
        MoveUpRight => [MoveRight, MoveUp],
        MoveDownLeft => [MoveLeft, MoveDown],
        MoveDownRight => [MoveRight, MoveDown],

        // Jump
        JumpLeft => [JumpUpLeft, MoveLeft, IdleLeft],
        JumpRight => [JumpUpRight, MoveRight, IdleRight],
        JumpUp => [JumpUpRight, JumpUpLeft, MoveUp],
        JumpDown => [JumpDownRight, JumpDownLeft, MoveDown],
        JumpUpLeft => [JumpLeft, JumpUp, MoveUpLeft],
        JumpUpRight => [JumpRight, JumpUp, MoveUpRight],
        JumpDownLeft => [JumpLeft, JumpDown, MoveDownLeft],
        JumpDownRight => [JumpRight, JumpDown, MoveDownRight],

        // Melee
        MeleeLeft => [MeleeUpLeft, MoveLeft, IdleLeft],
        MeleeRight => [MeleeUpRight, MoveRight, IdleRight],
        MeleeUp => [MeleeUpRight, MeleeUpLeft, MoveUp],
        MeleeDown => [MeleeDownRight, MeleeDownLeft, MoveDown],
        MeleeUpLeft => [MeleeLeft, MeleeUp, MoveUpLeft],
        MeleeUpRight => [MeleeRight, MeleeUp, MoveUpRight],
        MeleeDownLeft => [MeleeLeft, MeleeDown, MoveDownLeft],
        MeleeDownRight => [MeleeRight, MeleeDown, MoveDownRight],

        // Ranged
        RangedLeft => [RangedUpLeft, MeleeLeft, IdleLeft],
        RangedRight => [RangedUpRight, MeleeRight, IdleRight],
        RangedUp => [RangedUpRight, RangedUpLeft, MeleeUp],
        RangedDown => [RangedDownRight, RangedDownLeft, MeleeDown],
        RangedUpLeft => [RangedLeft, RangedUp, MeleeUpLeft],
        RangedUpRight => [RangedRight, RangedUp, MeleeUpRight],
        RangedDownLeft => [RangedLeft, RangedDown, MeleeDownLeft],
        RangedDownRight => [RangedRight, RangedDown, MeleeDownRight],

        // Defend
        DefendLeft => [DefendUpLeft, MoveLeft, IdleLeft],
        DefendRight => [DefendUpRight, MoveRight, IdleRight],
        DefendUp => [DefendUpRight, DefendUpLeft, MoveUp],
        DefendDown => [DefendDownRight, DefendDownLeft, MoveDown],
        DefendUpLeft => [DefendLeft, DefendUp, MoveUpLeft],
        DefendUpRight => [DefendRight, DefendUp, MoveUpRight],
        DefendDownLeft => [DefendLeft, DefendDown, MoveDownLeft],
        DefendDownRight => [DefendRight, DefendDown, MoveDownRight],

        // Pose
        PoseLeft => [PoseUpLeft, IdleLeft],
        PoseRight => [PoseUpRight, IdleRight],
        PoseUp => [PoseUpRight, PoseUpLeft, IdleUp],
        PoseDown => [PoseDownRight, PoseDownLeft, IdleDown],
        PoseUpLeft => [PoseLeft, PoseUp, IdleUpLeft],
        PoseUpRight => [PoseRight, PoseUp, IdleUpRight],
        PoseDownLeft => [PoseLeft, PoseDown, IdleDownLeft],
        PoseDownRight => [PoseRight, PoseDown, IdleDownRight],

        // Hit
        HitLeft => [HitUpLeft, IdleLeft],
        HitRight => [HitUpRight, IdleRight],
        HitUp => [HitUpRight, HitUpLeft],
        HitDown => [HitDownRight, HitDownLeft],
        HitUpLeft => [HitLeft, HitUp],
        HitUpRight => [HitRight, HitUp],
        HitDownLeft => [HitLeft, HitDown],
        HitDownRight => [HitRight, HitDown],

        // Death
        DeathLeft => [DeathUpLeft, HitLeft, IdleLeft],
        DeathRight => [DeathUpRight, HitRight, IdleRight],
        DeathUp => [DeathUpRight, DeathUpLeft, HitUp],
        DeathDown => [DeathDownRight, DeathDownLeft, HitDown],
        DeathUpLeft => [DeathLeft, DeathUp, HitUpLeft],
        DeathUpRight => [DeathRight, DeathUp, HitUpRight],
        DeathDownLeft => [DeathLeft, DeathDown, HitDownLeft],
        DeathDownRight => [DeathRight, DeathDown, HitDownRight],

        _ => []
    };
}
