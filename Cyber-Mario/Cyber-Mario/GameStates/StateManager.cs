using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CyberMario.GameStates;
public class StateManager
{
    private readonly List<GameState> _states = new();
    private readonly Queue<(StateOperation Operation, GameState? State)> _pending = new();

    public void Push(GameState newState) => EnqueueState(StateOperation.Push, newState);
    public void Pop() => _pending.Enqueue((StateOperation.Pop, null));
    public void Replace(GameState newState) => EnqueueState(StateOperation.Replace, newState);
    public void Change(GameState newState) => EnqueueState(StateOperation.Change, newState);
    public void Remove(GameState state) => EnqueueState(StateOperation.Remove, state);
    private void EnqueueState(StateOperation operation, GameState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        _pending.Enqueue((operation, state));
    }

    private void ApplyPendingStates()
    {
        while (_pending.Count > 0)
        {
            var (operation, state) = _pending.Dequeue();
            switch (operation)
            {
                case StateOperation.Push:
                    PushNow(state!);
                    break;
                case StateOperation.Pop:
                    PopNow();
                    break;
                case StateOperation.Replace:   // Remove top, add on top
                    PopNow();
                    PushNow(state!);
                    break;
                case StateOperation.Change:    // Clear all, push this
                    while (_states.Count > 0)
                        PopNow();
                    PushNow(state!);
                    break;
                case StateOperation.Remove:    // Remove this specific one (if it exists)
                    if (_states.Remove(state!))
                        state!.Exit();
                    break;
            }
        }
    }

    private void PushNow(GameState state)
    {
        _states.Add(state);
        state.Enter();
    }

    private void PopNow()
    {
        if (_states.Count == 0) return;
        GameState top = _states[^1];
        _states.RemoveAt(_states.Count - 1);
        top.Exit();
    }

    public void Update(GameTime gameTime)
    {
        ApplyPendingStates();
        if (_states.Count > 0)
            _states[^1].Update(gameTime);
    }

    // Draw bottom → top so an overlay (e.g. pause) is drawn over the state below it.
    public void Draw(SpriteBatch spriteBatch, GameTime gameTime)
    {
        for (int i = 0; i < _states.Count; i++)
            _states[i].Draw(spriteBatch, gameTime);
    }
}
