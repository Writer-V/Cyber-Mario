using CyberMario.GameStates;
using CyberMario.Graphics;
using CyberMario.Input;
using CyberMario.Levels;

namespace CyberMario;

public class GameContext
{
    public TextureManager Texture { get; }
    public PlayerInputs Input { get;}
    public StateManager States { get; }
    public Screen Screen { get; }
    public LevelManager Levels { get; }
    public GameContext(TextureManager Texture, PlayerInputs Input, StateManager States, Screen Screen, LevelManager Levels)
    {
        this.Texture = Texture;
        this.Input = Input;
        this.States = States;
        this.Screen = Screen;
        this.Levels = Levels;
    }
}
