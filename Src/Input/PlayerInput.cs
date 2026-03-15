using Microsoft.Xna.Framework;

namespace Gamelab.Input;

public class PlayerInput
{
    private ulong _a, _b, _x, _y;
    private ulong _start, _back;
    private ulong _leftShoulder, _rightShoulder;
    private ulong _leftStickButton, _rightStickButton;
    private ulong _dpadUp, _dpadDown, _dpadLeft, _dpadRight;

    // Buttons — returns true if pressed within the last t frames
    public bool A(ulong t = ulong.MaxValue) => _a > 0 && _a <= t;
    public bool B(ulong t = ulong.MaxValue) => _b > 0 && _b <= t;
    public bool X(ulong t = ulong.MaxValue) => _x > 0 && _x <= t;
    public bool Y(ulong t = ulong.MaxValue) => _y > 0 && _y <= t;
    public bool Start(ulong t = ulong.MaxValue) => _start > 0 && _start <= t;
    public bool Back(ulong t = ulong.MaxValue) => _back > 0 && _back <= t;
    public bool LeftShoulder(ulong t = ulong.MaxValue) => _leftShoulder > 0 && _leftShoulder <= t;
    public bool RightShoulder(ulong t = ulong.MaxValue) => _rightShoulder > 0 && _rightShoulder <= t;
    public bool LeftStickButton(ulong t = ulong.MaxValue) => _leftStickButton > 0 && _leftStickButton <= t;
    public bool RightStickButton(ulong t = ulong.MaxValue) => _rightStickButton > 0 && _rightStickButton <= t;
    public bool DPadUp(ulong t = ulong.MaxValue) => _dpadUp > 0 && _dpadUp <= t;
    public bool DPadDown(ulong t = ulong.MaxValue) => _dpadDown > 0 && _dpadDown <= t;
    public bool DPadLeft(ulong t = ulong.MaxValue) => _dpadLeft > 0 && _dpadLeft <= t;
    public bool DPadRight(ulong t = ulong.MaxValue) => _dpadRight > 0 && _dpadRight <= t;

    // Analog (current frame)
    public float LeftTrigger { get; private set; }
    public float RightTrigger { get; private set; }
    public Vector2 LeftStick { get; private set; }
    public Vector2 RightStick { get; private set; }

    public void Update(ControllerState state)
    {
        _a = state.A ? _a + 1 : 0;
        _b = state.B ? _b + 1 : 0;
        _x = state.X ? _x + 1 : 0;
        _y = state.Y ? _y + 1 : 0;
        _start = state.Start ? _start + 1 : 0;
        _back = state.Back ? _back + 1 : 0;
        _leftShoulder = state.LeftShoulder ? _leftShoulder + 1 : 0;
        _rightShoulder = state.RightShoulder ? _rightShoulder + 1 : 0;
        _leftStickButton = state.LeftStickButton ? _leftStickButton + 1 : 0;
        _rightStickButton = state.RightStickButton ? _rightStickButton + 1 : 0;
        _dpadUp = state.DPadUp ? _dpadUp + 1 : 0;
        _dpadDown = state.DPadDown ? _dpadDown + 1 : 0;
        _dpadLeft = state.DPadLeft ? _dpadLeft + 1 : 0;
        _dpadRight = state.DPadRight ? _dpadRight + 1 : 0;

        LeftTrigger = state.LeftTrigger;
        RightTrigger = state.RightTrigger;
        LeftStick = state.LeftStick;
        RightStick = state.RightStick;
    }
}
