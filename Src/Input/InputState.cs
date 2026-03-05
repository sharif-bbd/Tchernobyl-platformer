namespace Gamelab.Input;

public struct ControllerState
{
    public bool Action1, Action2;
    public FixedMathSharp.Vector2d LeftStick, RightStick;
}

public struct InputState
{
    public ControllerState InputPlayerA, InputPlayerB;
}
