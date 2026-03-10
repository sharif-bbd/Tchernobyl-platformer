using System.Collections.Generic;

namespace Gamelab.Input;

public struct ControllerState
{
    public Dictionary<InputAction, bool> Actions { get; set; }
    public FixedMathSharp.Vector2d LeftStick { get; set; }
    public FixedMathSharp.Vector2d RightStick { get; set; }

    public ControllerState()
    {
        Actions = new Dictionary<InputAction, bool>();
        foreach (InputAction action in System.Enum.GetValues<InputAction>())
            Actions[action] = false;
        LeftStick = FixedMathSharp.Vector2d.Zero;
        RightStick = FixedMathSharp.Vector2d.Zero;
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