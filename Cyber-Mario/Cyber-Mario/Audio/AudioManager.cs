using System.Collections.Generic;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Media;

namespace CyberMario.Audio;
public static class AudioManager
{
    private static ContentManager? _content;
    private readonly static Dictionary<string, Song> _music = new();
    private readonly static Dictionary<string, SoundEffect> _soundEffects = new();
    private static string? _currentSong;
    public static void Initialize(ContentManager contentManager)
    {
        _content = contentManager;
        MediaPlayer.IsRepeating = true;
    }
    public static void Play(string name, float volume = 1, float pitch = 0, float pan = 0)
    {
        SoundEffect? effect;
        if (_soundEffects.TryGetValue(name, out effect))
            effect.Play(volume, pitch, pan);
        else
        {
            if(_content == null) throw new System.InvalidOperationException("No content manager");
            effect = _content.Load<SoundEffect>($"SoundEffects/{name}");
            _soundEffects[name] = effect;
            effect.Play(volume, pitch, pan);
        }
    }
    public static void PlayMusic(string name)
    {
        if(name == _currentSong) return;
        Song? song;
        if (!_music.TryGetValue(name, out song))
        {
            if(_content == null) throw new System.InvalidOperationException("No content manager");
            song = _content.Load<Song>($"Songs/{name}");
            _music[name] = song;
        }
        MediaPlayer.Play(song);
        _currentSong = name;
    }
}