using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Gamelab.Input;

public struct ControllerState
{
    public Dictionary<InputAction, bool> Actions { get; set; }
    public Vector2 LeftStick { get; set; }
    public Vector2 RightStick { get; set; }

    public ControllerState()
    {
        Actions = [];
        foreach (InputAction action in System.Enum.GetValues<InputAction>())
            Actions[action] = false;
        LeftStick = Vector2.Zero;
        RightStick = Vector2.Zero;
    }
}


public struct InputState
{
    public ControllerState InputPlayerA, InputPlayerB;
}

public enum InputAction
{
    Reset,
    Pause,
    MoveLeft,
    MoveRight,
    MoveUp,
    MoveDown,
    Jump,
    Trigger,
    Equip
}