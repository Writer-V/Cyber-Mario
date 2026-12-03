using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CyberMario.GameStates;
public class StateManager
{
    private Stack<GameState> _currentState = new();
    public void Push(GameState newState)
    {
        _currentState.Push(newState);
        _currentState.Peek().Enter();
    }
    public void Pop()
    {
        if(_currentState.Count == 0) return;
        _currentState.Peek().Exit();
        _currentState.Pop();
    }
    public void Change(GameState newState)
    {
        while(_currentState.Count > 0)
            Pop();
        Push(newState);
    }
    public void Update(GameTime gameTime)
    {
        _currentState.Peek()?.Update(gameTime);
    }
    public void Draw(SpriteBatch spriteBatch, GameTime gameTime)
    {
        foreach(var state in _currentState)
            state.Draw(spriteBatch, gameTime);
    }
}