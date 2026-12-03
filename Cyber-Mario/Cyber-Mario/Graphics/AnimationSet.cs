using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CyberMario.Graphics;
public class AnimationSet
{
    public Texture2D Texture {get;}
    private readonly Dictionary<AnimSequenceType,AnimationClip> _clips = new();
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
            bool loop)[] rows)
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
                    rows[i].fps));
        }
        //Using with to reflect existing ones to create bonus sequences.
        // TODO: Add Jump to this
        if (_clips.ContainsKey(AnimSequenceType.IdleLeft) && !_clips.ContainsKey(AnimSequenceType.IdleRight))
            _clips.Add(AnimSequenceType.IdleRight, _clips[AnimSequenceType.IdleLeft] with
                {ApplyEffect = _clips[AnimSequenceType.IdleLeft].ApplyEffect ^ SpriteEffects.FlipHorizontally});
        else if (!_clips.ContainsKey(AnimSequenceType.IdleLeft) && _clips.ContainsKey(AnimSequenceType.IdleRight))
            _clips.Add(AnimSequenceType.IdleLeft, _clips[AnimSequenceType.IdleRight] with 
                {ApplyEffect = _clips[AnimSequenceType.IdleRight].ApplyEffect ^ SpriteEffects.FlipHorizontally});
        if (_clips.ContainsKey(AnimSequenceType.MoveLeft) && !_clips.ContainsKey(AnimSequenceType.MoveRight))
            _clips.Add(AnimSequenceType.MoveRight, _clips[AnimSequenceType.MoveLeft] with
                {ApplyEffect = _clips[AnimSequenceType.MoveLeft].ApplyEffect ^ SpriteEffects.FlipHorizontally});
        else if (!_clips.ContainsKey(AnimSequenceType.MoveLeft) && _clips.ContainsKey(AnimSequenceType.MoveRight))
            _clips.Add(AnimSequenceType.MoveLeft, _clips[AnimSequenceType.MoveRight] with 
                {ApplyEffect = _clips[AnimSequenceType.MoveRight].ApplyEffect ^ SpriteEffects.FlipHorizontally});
        if (_clips.ContainsKey(AnimSequenceType.AttackLeft) && !_clips.ContainsKey(AnimSequenceType.AttackRight))
            _clips.Add(AnimSequenceType.AttackRight, _clips[AnimSequenceType.AttackLeft] with
                {ApplyEffect = _clips[AnimSequenceType.AttackLeft].ApplyEffect ^ SpriteEffects.FlipHorizontally});
        else if (!_clips.ContainsKey(AnimSequenceType.AttackLeft) && _clips.ContainsKey(AnimSequenceType.AttackRight))
            _clips.Add(AnimSequenceType.AttackLeft, _clips[AnimSequenceType.AttackRight] with 
                {ApplyEffect = _clips[AnimSequenceType.AttackRight].ApplyEffect ^ SpriteEffects.FlipHorizontally});
        if (_clips.ContainsKey(AnimSequenceType.DeathLeft) && !_clips.ContainsKey(AnimSequenceType.DeathRight))
            _clips.Add(AnimSequenceType.DeathRight, _clips[AnimSequenceType.DeathLeft] with
                {ApplyEffect = _clips[AnimSequenceType.DeathLeft].ApplyEffect ^ SpriteEffects.FlipHorizontally});
        else if (!_clips.ContainsKey(AnimSequenceType.DeathLeft) && _clips.ContainsKey(AnimSequenceType.DeathRight))
            _clips.Add(AnimSequenceType.DeathLeft, _clips[AnimSequenceType.DeathRight] with 
                {ApplyEffect = _clips[AnimSequenceType.DeathRight].ApplyEffect ^ SpriteEffects.FlipHorizontally});
        if (_clips.ContainsKey(AnimSequenceType.HitLeft) && !_clips.ContainsKey(AnimSequenceType.HitRight))
            _clips.Add(AnimSequenceType.HitRight, _clips[AnimSequenceType.HitLeft] with
                {ApplyEffect = _clips[AnimSequenceType.HitLeft].ApplyEffect ^ SpriteEffects.FlipHorizontally});
        else if (!_clips.ContainsKey(AnimSequenceType.HitLeft) && _clips.ContainsKey(AnimSequenceType.HitRight))
            _clips.Add(AnimSequenceType.HitLeft, _clips[AnimSequenceType.HitRight] with 
                {ApplyEffect = _clips[AnimSequenceType.HitRight].ApplyEffect ^ SpriteEffects.FlipHorizontally});
        if (_clips.ContainsKey(AnimSequenceType.PoseLeft) && !_clips.ContainsKey(AnimSequenceType.PoseRight))
            _clips.Add(AnimSequenceType.PoseRight, _clips[AnimSequenceType.PoseLeft] with
                {ApplyEffect = _clips[AnimSequenceType.PoseLeft].ApplyEffect ^ SpriteEffects.FlipHorizontally});
        else if (!_clips.ContainsKey(AnimSequenceType.PoseLeft) && _clips.ContainsKey(AnimSequenceType.PoseRight))
            _clips.Add(AnimSequenceType.PoseLeft, _clips[AnimSequenceType.PoseRight] with 
                {ApplyEffect = _clips[AnimSequenceType.PoseRight].ApplyEffect ^ SpriteEffects.FlipHorizontally});
        //If allowed, create up and down from turned sides when possible.
        if(allowRotations)
        {
            if(!_clips.ContainsKey(AnimSequenceType.IdleUp))
            {
                if(_clips.ContainsKey(AnimSequenceType.IdleRight))
                    _clips.Add(AnimSequenceType.IdleUp, _clips[AnimSequenceType.IdleRight] with {Rotation = -MathHelper.PiOver2});
                else if(_clips.ContainsKey(AnimSequenceType.IdleLeft))
                    _clips.Add(AnimSequenceType.IdleUp, _clips[AnimSequenceType.IdleLeft] with {Rotation = MathHelper.PiOver2});
            }
            if(!_clips.ContainsKey(AnimSequenceType.Idle))
            {
                if(_clips.ContainsKey(AnimSequenceType.IdleRight))
                    _clips.Add(AnimSequenceType.Idle, _clips[AnimSequenceType.IdleRight] with {Rotation = MathHelper.PiOver2});
                else if(_clips.ContainsKey(AnimSequenceType.IdleLeft))
                    _clips.Add(AnimSequenceType.Idle, _clips[AnimSequenceType.IdleLeft] with {Rotation = -MathHelper.PiOver2});
            }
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
            if(!_clips.ContainsKey(AnimSequenceType.AttackUp))
            {
                if(_clips.ContainsKey(AnimSequenceType.AttackRight))
                    _clips.Add(AnimSequenceType.AttackUp, _clips[AnimSequenceType.AttackRight] with {Rotation = -MathHelper.PiOver2});
                else if(_clips.ContainsKey(AnimSequenceType.AttackLeft))
                    _clips.Add(AnimSequenceType.AttackUp, _clips[AnimSequenceType.AttackLeft] with {Rotation = MathHelper.PiOver2});
            }
            if(!_clips.ContainsKey(AnimSequenceType.Attack))
            {
                if(_clips.ContainsKey(AnimSequenceType.AttackRight))
                    _clips.Add(AnimSequenceType.Attack, _clips[AnimSequenceType.AttackRight] with {Rotation = MathHelper.PiOver2});
                else if(_clips.ContainsKey(AnimSequenceType.AttackLeft))
                    _clips.Add(AnimSequenceType.Attack, _clips[AnimSequenceType.AttackLeft] with {Rotation = -MathHelper.PiOver2});
            }
            if(!_clips.ContainsKey(AnimSequenceType.DeathUp))
            {
                if(_clips.ContainsKey(AnimSequenceType.DeathRight))
                    _clips.Add(AnimSequenceType.DeathUp, _clips[AnimSequenceType.DeathRight] with {Rotation = -MathHelper.PiOver2});
                else if(_clips.ContainsKey(AnimSequenceType.DeathLeft))
                    _clips.Add(AnimSequenceType.DeathUp, _clips[AnimSequenceType.DeathLeft] with {Rotation = MathHelper.PiOver2});
            }
            if(!_clips.ContainsKey(AnimSequenceType.Death))
            {
                if(_clips.ContainsKey(AnimSequenceType.DeathRight))
                    _clips.Add(AnimSequenceType.Death, _clips[AnimSequenceType.DeathRight] with {Rotation = MathHelper.PiOver2});
                else if(_clips.ContainsKey(AnimSequenceType.DeathLeft))
                    _clips.Add(AnimSequenceType.Death, _clips[AnimSequenceType.DeathLeft] with {Rotation = -MathHelper.PiOver2});
            }
            if(!_clips.ContainsKey(AnimSequenceType.HitUp))
            {
                if(_clips.ContainsKey(AnimSequenceType.HitRight))
                    _clips.Add(AnimSequenceType.HitUp, _clips[AnimSequenceType.HitRight] with {Rotation = -MathHelper.PiOver2});
                else if(_clips.ContainsKey(AnimSequenceType.HitLeft))
                    _clips.Add(AnimSequenceType.HitUp, _clips[AnimSequenceType.HitLeft] with {Rotation = MathHelper.PiOver2});
            }
            if(!_clips.ContainsKey(AnimSequenceType.Hit))
            {
                if(_clips.ContainsKey(AnimSequenceType.HitRight))
                    _clips.Add(AnimSequenceType.Hit, _clips[AnimSequenceType.HitRight] with {Rotation = MathHelper.PiOver2});
                else if(_clips.ContainsKey(AnimSequenceType.HitLeft))
                    _clips.Add(AnimSequenceType.Hit, _clips[AnimSequenceType.HitLeft] with {Rotation = -MathHelper.PiOver2});
            }
            if(!_clips.ContainsKey(AnimSequenceType.PoseUp))
            {
                if(_clips.ContainsKey(AnimSequenceType.PoseRight))
                    _clips.Add(AnimSequenceType.PoseUp, _clips[AnimSequenceType.PoseRight] with {Rotation = -MathHelper.PiOver2});
                else if(_clips.ContainsKey(AnimSequenceType.PoseLeft))
                    _clips.Add(AnimSequenceType.PoseUp, _clips[AnimSequenceType.PoseLeft] with {Rotation = MathHelper.PiOver2});
            }
            if(!_clips.ContainsKey(AnimSequenceType.Pose))
            {
                if(_clips.ContainsKey(AnimSequenceType.PoseRight))
                    _clips.Add(AnimSequenceType.Pose, _clips[AnimSequenceType.PoseRight] with {Rotation = MathHelper.PiOver2});
                else if(_clips.ContainsKey(AnimSequenceType.PoseLeft))
                    _clips.Add(AnimSequenceType.Pose, _clips[AnimSequenceType.PoseLeft] with {Rotation = -MathHelper.PiOver2});
            }
        }
        if(!_clips.ContainsKey(defaultType)) throw new ArgumentException("AnimationSet doesn't include default sequence");
    }
    public AnimationClip BestClipFor(AnimSequenceType type, out AnimSequenceType resultingType)
    {
        AnimationClip clipToReturn;

        do // Sometimes a specific fallback makes sense
        {
            if(_clips.TryGetValue(type,out clipToReturn!)) break; //The easy way...
            // or... Starting by collapsing directions if needed.
            // TODO: Add Jump to this
            else if(type is AnimSequenceType.IdleLeft or AnimSequenceType.IdleRight or AnimSequenceType.IdleUp)
                type = AnimSequenceType.Idle;
            else if(type is AnimSequenceType.MoveLeft or AnimSequenceType.MoveRight or AnimSequenceType.MoveUp)
                type = AnimSequenceType.MoveDown;
            else if(type == AnimSequenceType.AttackLeft)
            {
                if(_clips.TryGetValue(AnimSequenceType.MoveLeft, out clipToReturn!))
                {
                    type = AnimSequenceType.MoveLeft;
                    break; // Direction is more important
                }
                else type = AnimSequenceType.Attack;
            }
            else if(type == AnimSequenceType.AttackRight)
            {
                if(_clips.TryGetValue(AnimSequenceType.MoveRight, out clipToReturn!))
                {
                    type = AnimSequenceType.MoveRight;
                    break; // Direction is more important
                }
                else type = AnimSequenceType.Attack;
            }
            else if(type == AnimSequenceType.AttackUp)
            {
                if(_clips.TryGetValue(AnimSequenceType.MoveUp, out clipToReturn!))
                {
                    type = AnimSequenceType.MoveUp;
                    break; // Direction is more important
                }
                else type = AnimSequenceType.Attack;
            }
            else if(type is AnimSequenceType.PoseLeft or AnimSequenceType.PoseRight or AnimSequenceType.PoseUp)
                type = AnimSequenceType.Pose;
            else if(type is AnimSequenceType.HitLeft or AnimSequenceType.HitRight or AnimSequenceType.HitUp)
                type = AnimSequenceType.Hit;
            else if(type == AnimSequenceType.Death)
                type = AnimSequenceType.Hit; // Deaths can use Hits
            else if(type == AnimSequenceType.DeathLeft)
            {
                if(_clips.TryGetValue(AnimSequenceType.HitLeft ,out clipToReturn!))
                {
                    type = AnimSequenceType.HitLeft;
                    break;
                }
                else type = AnimSequenceType.Death;
            }
            else if(type == AnimSequenceType.DeathRight)
                {
                if(_clips.TryGetValue(AnimSequenceType.HitRight ,out clipToReturn!)) 
                {
                    type = AnimSequenceType.HitRight;
                    break;
                }
                else type = AnimSequenceType.Death;
                }
            else if(type == AnimSequenceType.DeathUp)
            {
                if(_clips.TryGetValue(AnimSequenceType.HitUp ,out clipToReturn!))
                {
                    type = AnimSequenceType.HitUp;
                    break;
                }
                else type = AnimSequenceType.Death;
            }
            else if(type == AnimSequenceType.Pose)
                type = AnimSequenceType.Idle;
            else type = DefaultType;
        } while(!_clips.TryGetValue(type, out clipToReturn!));
        resultingType = type;
        return clipToReturn;
    }
    public AnimationClip BestClipFor(AnimSequenceType type)
    {
        return BestClipFor(type, out _);
    }
}