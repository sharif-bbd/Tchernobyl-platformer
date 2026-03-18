using System;
using Microsoft.Xna.Framework;

namespace Gamelab.Input;

public struct ControllerState
{
    public int[] Actions { get; set; }
    public Vector2 LeftStick { get; set; }
    public Vector2 RightStick { get; set; }

    public ControllerState(int[] actions, Vector2 leftStick, Vector2 rightStick)
    {
        Actions = actions;
        LeftStick = leftStick;
        RightStick = rightStick;
    }
    public ControllerState() : this(new int[Enum.GetValues(typeof(InputAction)).Length], Vector2.Zero, Vector2.Zero) { }

    public readonly bool GetBool(InputAction action) => Actions[(int)action] != 0;
    public readonly bool GetFresh(InputAction action) => Actions[(int)action] == 1;
    public readonly int GetInt(InputAction action) => Actions[(int)action];
}


public enum InputAction
{
    Pause,
    MoveLeft,
    MoveRight,
    Jump,
    Trigger,
    Equip,
    Grapple,
    MenuUp,
    MenuDown,
    MenuSelect,
    DebugReset,
    DebugSwapControls,
    DebugInitInputDevices,
    DebugPersistInputHistory,
    DebugToggleReplay,
}