using CyberMario.GameStates;
using CyberMario.Graphics;
using CyberMario.Input;

namespace CyberMario;

public class GameContext
{
    public TextureManager Texture { get; }
    public PlayerInputs Input { get;}
    public StateManager States { get; }
    public GameContext(TextureManager Texture, PlayerInputs Input, StateManager States)
    {
        this.Texture = Texture;
        this.Input = Input;
        this.States = States;
    }
}