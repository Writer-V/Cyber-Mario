using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace CyberMario.Graphics;
public class SpriteAnimator<TKey> : SpriteAnimator where TKey : struct, Enum
{
    
    private readonly struct FullSetDetails
    {
        public AnimationSet Set {get; init;}
        public float Rotation {get; init;}
        public float Depth {get; init;}
        public float Scale {get; init;}
        public bool Center {get; init;}
        public Vector2 Origin {get; init;}
        public FullSetDetails(AnimationSet set, float rotation, float depth, float scale, bool center, Vector2 origin)
        {Set = set; Rotation = rotation; Depth = depth; Scale = scale; Center = center; Origin = origin;}
    }
    public TKey? ActiveSet {get; private set;}
    private Dictionary<TKey, FullSetDetails> _altSets;
    private TKey? _requestedSet = null;
    private bool _returnToDefaultSet = false;
    private FullSetDetails _defaultSet;

    public SpriteAnimator(
        AnimationSet animationSet, 
        float rotation = 0, 
        float depth = 0, 
        float scale = 1, 
        bool centerOrigin = false, 
        AnimSequenceType initialAnimType = AnimSequenceType.Default, 
        Vector2 origin = default) : base(animationSet, rotation, depth, scale, centerOrigin, initialAnimType, origin)
    {
        _altSets = new Dictionary<TKey, FullSetDetails>();
        _defaultSet = new(animationSet, rotation, depth, scale, centerOrigin, origin);
    }
    public bool TryAddSet(
        TKey key, 
        AnimationSet set, 
        float rotation = 0, 
        float depth = 0, 
        float scale = 1, 
        bool centerOrigin = false, 
        AnimSequenceType initialAnimType = AnimSequenceType.Default,
        Vector2 origin = default)
    {
        return _altSets.TryAdd(key, new(set, rotation, depth, scale, centerOrigin, origin));
    }
    public bool TryUseAltSet(TKey key)
    {
        if(!_altSets.ContainsKey(key)) return false;
        if(ActiveSet.HasValue && EqualityComparer<TKey>.Default.Equals(key, ActiveSet.Value))
            return true; // Already the active set
        _requestedSet = key;
        return true;
    }
    public void UseDefaultSet()
    {
        _requestedSet = null;
        _returnToDefaultSet = true;
    }
    protected override void BeforeUpdate(float elapsed)
    {
        if(_state is PlaybackMode.Play or PlaybackMode.Stopped && _requestedSet != null)
        {
            FullSetDetails newSet;
            if(_altSets.TryGetValue((TKey)_requestedSet, out newSet))
            {
                _animationSet = newSet.Set;
                Rotation = newSet.Rotation;
                Depth = newSet.Depth;
                Scale = newSet.Scale;
                _clip = _animationSet.BestClipFor(_baseSequence);
                if (newSet.Center) //For sprites that need to turn
                    _origin = new Vector2(_animationSet.FrameWidth / 2f, _animationSet.FrameHeight / 2f);
                else _origin = newSet.Origin;
                ActiveSet = _requestedSet;
            }
            _requestedSet = null;
        }
        else if(_returnToDefaultSet && _state is PlaybackMode.Play or PlaybackMode.Stopped)
        {
            _animationSet = _defaultSet.Set;
            Rotation = _defaultSet.Rotation;
            Depth = _defaultSet.Depth;
            Scale = _defaultSet.Scale;
            _clip = _animationSet.BestClipFor(_baseSequence);
            if(_defaultSet.Center)
                _origin = new Vector2(_animationSet.FrameWidth / 2f, _animationSet.FrameHeight / 2f);
            else _origin = _defaultSet.Origin;
            _returnToDefaultSet = false;
            ActiveSet = null;
        }
        base.BeforeUpdate(elapsed);
    }

}