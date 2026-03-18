using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;

namespace Gamelab.Input;

public struct ControllerState
{
    private readonly int[] _actions;
    public readonly IReadOnlyList<int> Actions => _actions; // Not entirely safe since it could be cast back (but good enough for this use case)
    public Vector2 LeftStick { get; set; }
    public Vector2 RightStick { get; set; }

    public ControllerState(int[] actions, Vector2 leftStick, Vector2 rightStick)
    {
        _actions = actions;
        LeftStick = leftStick;
        RightStick = rightStick;
    }
    public ControllerState() : this(new int[Enum.GetValues(typeof(InputAction)).Length], Vector2.Zero, Vector2.Zero) { }

    public readonly bool GetBool(InputAction action) => Actions[(int)action] != 0;
    public readonly bool GetFresh(InputAction action) => Actions[(int)action] == 1;
    public readonly int GetInt(InputAction action) => Actions[(int)action];
    public readonly ControllerState GetCopy() => new(_actions.Clone() as int[], LeftStick, RightStick);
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