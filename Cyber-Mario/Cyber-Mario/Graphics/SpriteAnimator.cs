using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CyberMario.Graphics;
public class SpriteAnimator
{
	protected enum PlaybackMode { Play, PlayOnceResume, PlayOnceHold, Stopped }
	protected AnimationSet _animationSet = null!;
	protected AnimationClip _clip; // Current clip from the set.
	// Total amount of time the animation has been running.
	protected float _totalElapsed;
	private int _currentFrame = 0;
	public int FrameWidth => _animationSet.FrameWidth;
	public int FrameHeight => _animationSet.FrameHeight;
	public bool HasAnimType(AnimSequenceType t) => _animationSet.HasAnimType(t);
	// Intended AnimSequenceType, even if actual clip needs a fallback
	protected AnimSequenceType _baseSequence;
	protected PlaybackMode _state;
	private bool _paused = false;
	// For getting the sprite with complicated parameters.
	public float Rotation { get; set; }
	public float Scale { get; set; }
	public float Depth { get; set; }
	public bool IsLoopingAnim => _clip.Loop;
	protected Vector2 _origin;
	public event EventHandler<AnimTypeEventArgs>?  FinishedAnim;
	private AnimSequenceType _playOnceType;
	public SpriteAnimator(AnimationSet animationSet, float rotation = 0f, float depth = 0f, float scale = 1f,
		bool centerOrigin = false, AnimSequenceType initialAnimType = AnimSequenceType.Default, Vector2 origin = new())
	{
		this._animationSet = animationSet;
		Rotation = rotation;
		Depth = depth;
		Scale = scale;
		_baseSequence = initialAnimType;
		_clip = animationSet.BestClipFor(_baseSequence);
		if (centerOrigin) //For sprites that need to turn
			this._origin = new Vector2(animationSet.FrameWidth / 2f, animationSet.FrameHeight / 2f);
		else this._origin = origin;
		_state = PlaybackMode.Play;
	}
	protected virtual void BeforeUpdate(float elapsed)
	{}

	public void Update(float elapsed)
	{
		if (_paused)
			return;
		BeforeUpdate(elapsed);
		_totalElapsed += elapsed;
		while (_totalElapsed > _clip.TimePerFrame)
		{
			_totalElapsed -= _clip.TimePerFrame;
			if(_currentFrame < (_clip.Frames-1))
				_currentFrame++;
			else
			{
				switch (_state)
				{
					case PlaybackMode.Play:
						if(_clip.Loop) _currentFrame = 0;
						break;
					case PlaybackMode.PlayOnceResume:
						_clip = _animationSet.BestClipFor(_baseSequence);
						Reset();
						_state = PlaybackMode.Play;
						FinishedAnim?.Invoke(this, new AnimTypeEventArgs(_playOnceType));
						break;
					case PlaybackMode.PlayOnceHold:
						_state = PlaybackMode.Stopped;
						FinishedAnim?.Invoke(this, new AnimTypeEventArgs(_playOnceType));
						break;
				}
			}
		}
	}
	public void Draw(SpriteBatch batch, Vector2 pos, Color? color = null)
	{
		batch.Draw(
			_animationSet.Texture, pos, _clip.FrameRectangle(_currentFrame), color ?? Color.White, _clip.Rotation + Rotation, _origin, Scale, _clip.ApplyEffect, Depth);
	}
	public void Play(AnimSequenceType type)
	{
		if(type == _baseSequence && _state == PlaybackMode.Play) return; //Already has the right animation. Otherwise set what to return to when not in PlayOnce.
		if(_state == PlaybackMode.Stopped) _state = PlaybackMode.Play;
		if(_state == PlaybackMode.Play || _state == PlaybackMode.Stopped) Reset();
		_baseSequence = type;
		if(_state == PlaybackMode.Play) _clip = _animationSet.BestClipFor(_baseSequence);
	}
	public void PlayOnce(AnimSequenceType type, bool resume = false)
	{
		_clip = _animationSet.BestClipFor(type, out _playOnceType);
		Reset();
		if(resume) _state = PlaybackMode.PlayOnceResume;
		else _state = PlaybackMode.PlayOnceHold;
	}
	public void Reset()
	{
		_currentFrame = 0;
		_totalElapsed = 0f;
	}

	public void RewindAndStop()
	{
		Pause();
		Reset();
	}

	public void Pause()
	{
		_paused = true;
	}
	public void Resume()
	{
		_paused = false;
	}
}