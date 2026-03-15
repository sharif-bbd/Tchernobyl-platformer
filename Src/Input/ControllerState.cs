using Microsoft.Xna.Framework;

namespace Gamelab.Input;

public struct ControllerState
{
    public bool A, B, X, Y;
    public bool Start, Back;
    public bool LeftShoulder, RightShoulder;
    public bool LeftStickButton, RightStickButton;
    public bool DPadUp, DPadDown, DPadLeft, DPadRight;
    public float LeftTrigger, RightTrigger;
    public Vector2 LeftStick;
    public Vector2 RightStick;
}
