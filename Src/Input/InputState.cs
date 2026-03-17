using System;
using Microsoft.Xna.Framework;

namespace Gamelab.Input;

public struct ControllerState
{
    public uint[] Actions { get; set; }
    public Vector2 LeftStick { get; set; }
    public Vector2 RightStick { get; set; }

    public ControllerState()
    {
        Actions = new uint[Enum.GetValues<InputAction>().Length];
        LeftStick = Vector2.Zero;
        RightStick = Vector2.Zero;
    }

    public readonly bool GetBool(InputAction action) => Actions[(int)action] != 0;
    public readonly bool GetFresh(InputAction action) => Actions[(int)action] == 1;
    public readonly uint GetUint(InputAction action) => Actions[(int)action];
}


public struct InputState
{
    public ControllerState InputPlayerA, InputPlayerB;
}

public enum InputAction
{
    Pause,
    MoveLeft,
    MoveRight,
    Jump,
    Trigger,
    Equip,
    MenuUp,
    MenuDown,
    MenuSelect,
    DebugReset,
    DebugSwapControls,
    Grapple,
}