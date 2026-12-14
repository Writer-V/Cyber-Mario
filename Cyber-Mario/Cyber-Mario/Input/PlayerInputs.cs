using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace CyberMario.Input;
public class PlayerInputs
{
    private KeyboardState _previousKeyboard = new KeyboardState();
    private KeyboardState _currentKeyboard = new KeyboardState();
    private MouseState _previousMouse = new MouseState();
    private MouseState _currentMouse = new MouseState();
    private GamePadState _previousGamePad = new GamePadState();
    private GamePadState _currentGamePad = new GamePadState();
    private readonly Dictionary<InputAction, InputBinding[]> _bindings = new()
    {
        [InputAction.MoveUp] =
            new[] {new InputBinding(Keys.Up), 
            new InputBinding(Keys.W), 
            new InputBinding(Buttons.DPadUp), 
            new InputBinding(Buttons.LeftThumbstickUp)},
        [InputAction.MoveDown] =
            new[] {new InputBinding(Keys.Down), 
            new InputBinding(Keys.S), 
            new InputBinding(Buttons.DPadDown), 
            new InputBinding(Buttons.LeftThumbstickDown)},
        [InputAction.MoveLeft] =
            new[] {new InputBinding(Keys.Left), 
            new InputBinding(Keys.A), 
            new InputBinding(Buttons.DPadLeft), 
            new InputBinding(Buttons.LeftThumbstickLeft)},
        [InputAction.MoveRight] =
            new[] {new InputBinding(Keys.Right), 
            new InputBinding(Keys.D), 
            new InputBinding(Buttons.DPadRight), 
            new InputBinding(Buttons.LeftThumbstickRight)},
        [InputAction.Jump] =
            new[] {new InputBinding(Keys.Space), 
            new InputBinding(Buttons.A)},
        [InputAction.Attack] =
            new[] {new InputBinding(Keys.E), 
            new InputBinding(MouseButton.Left), 
            new InputBinding(Buttons.X)},
        [InputAction.Confirm] =
            new[] {new InputBinding(Keys.Enter), 
            new InputBinding(Buttons.Start)},
        [InputAction.Quit] =
            new[] {new InputBinding(Keys.Escape), 
            new InputBinding(Buttons.Back)},
        [InputAction.Debug] =
            new[] {new InputBinding(Keys.F9)},
        [InputAction.CheatSkip] =
            new[] {new InputBinding(Keys.F10)},
        [InputAction.ToggleEditor] =
            new[] {new InputBinding(Keys.F1)},
        [InputAction.Save] =
            new[] {new InputBinding(Keys.F5)}
    };
    public IReadOnlyList<InputBinding> GetBindings(InputAction action) => _bindings[action];
    public Vector2 GetMousePosition() => new(_currentMouse.X, _currentMouse.Y);
    private bool IsInputPressed(InputBinding input)
    {
        return
            (input.IsDown(_currentKeyboard) && !input.IsDown(_previousKeyboard)) || 
            (input.IsDown(_currentMouse) && !input.IsDown(_previousMouse)) || 
            (input.IsDown(_currentGamePad) && !input.IsDown(_previousGamePad));
    }
    private bool IsInputReleased(InputBinding input)
    {
        return 
            (!input.IsDown(_currentKeyboard) && input.IsDown(_previousKeyboard)) || 
            (!input.IsDown(_currentMouse) && input.IsDown(_previousMouse)) || 
            (!input.IsDown(_currentGamePad) && input.IsDown(_previousGamePad));
    }
    private bool IsInputHeld(InputBinding input)
    {
        return input.IsDown(_currentKeyboard) || 
            input.IsDown(_currentMouse) ||
            input.IsDown(_currentGamePad);
    }
    public bool IsAreaClicked(Rectangle area)
    {
        return _previousMouse.LeftButton == ButtonState.Pressed && 
            _currentMouse.LeftButton == ButtonState.Released
            && area.Contains(_currentMouse.Position);
    }
    public bool IsActionPressed(InputAction action)
    {
        InputBinding[] actionKeys = _bindings[action];
        for (int i = 0; i < actionKeys.Length; i++)
        {
            if (IsInputPressed(actionKeys[i]))
                return true;
        }
        return false;
    }
    public bool IsActionReleased(InputAction action)
    {
        InputBinding[] actionKeys = _bindings[action];
        for (int i = 0; i < actionKeys.Length; i++)
        {
            if (IsInputReleased(actionKeys[i]))
                return true;
        }
        return false;
    }
    public bool IsActionHeld(InputAction action)
    {
        InputBinding[] actionKeys = _bindings[action];
        for (int i = 0; i < actionKeys.Length; i++)
        {
            if (IsInputHeld(actionKeys[i]))
                return true;
        }
        return false;
    }
    public Point GetMoveAxis()
    //TODO: Implement mouse version based on relative position to player object.
    {
        Point direction = new();
        if(IsActionHeld(InputAction.MoveUp))
            direction.Y -= 1;
        if(IsActionHeld(InputAction.MoveDown))
            direction.Y += 1;
        if(IsActionHeld(InputAction.MoveRight))
            direction.X += 1;
        if (IsActionHeld(InputAction.MoveLeft))
            direction.X -= 1;
        return direction;
    }
    public void UpdateState(bool shouldUpdate)
    {
        _previousKeyboard = _currentKeyboard;
        _previousMouse = _currentMouse;
        _previousGamePad = _currentGamePad;
        if (shouldUpdate)
        {
            _currentKeyboard = Keyboard.GetState();
            _currentMouse = Mouse.GetState();
            _currentGamePad = GamePad.GetState(0);
        }
        else
        {
            _currentKeyboard = new KeyboardState();
            _currentMouse = new MouseState();
            _currentGamePad = new GamePadState();
        }
    }
    public bool TrySetBindings(InputAction action, params InputBinding[] newBindings)
    {
        ArgumentNullException.ThrowIfNull(newBindings);
        if(newBindings.Length < 1)  //Every action needs at least one key
            return false;
        foreach (KeyValuePair<InputAction,InputBinding[]> assignedKeys in _bindings) //Keys can only be used for one thing
        {
            if (assignedKeys.Key != action)
            {
                for(int i = 0; i < newBindings.Length; i++)
                {
                    for(int j = 0; j < assignedKeys.Value.Length; j++)
                    {
                        if (newBindings[i] == assignedKeys.Value[j]) return false;
                    }
                }
            }
        }
        _bindings[action] = (InputBinding[])newBindings.Clone(); //You made it this far, we'll take the new bindings.
        return true;
    }
}