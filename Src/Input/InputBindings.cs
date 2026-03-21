using System.Collections.Generic;
using Microsoft.Xna.Framework.Input;
using static Gamelab.Input.InputAction;

namespace Gamelab.Input;

public class InputBindings
{
    public Dictionary<InputAction, Buttons> GamePad { get; private set; } = new()
    {
        { Pause, Buttons.Start },
        { MoveLeft, Buttons.DPadLeft },
        { MoveRight, Buttons.DPadRight },
        { Jump, Buttons.LeftShoulder },
        { Trigger, Buttons.RightTrigger },
        { Equip, Buttons.X },
        { Grapple, Buttons.RightShoulder },
        { MenuUp, Buttons.DPadUp },
        { MenuDown, Buttons.DPadDown },
        { MenuSelect, Buttons.A },
        { DebugReset, Buttons.Back },
        //{ DebugSwapControls, Buttons.LeftShoulder },
        { DebugInitInputDevices, Buttons.LeftTrigger },
    };
    public Dictionary<InputAction, Keys> Keyboard0 { get; private set; } = new()
    {
        { Pause, Keys.Escape },
        { MoveLeft, Keys.A },
        { MoveRight, Keys.D },
        { Jump, Keys.Space },
        { Trigger, Keys.LeftShift },
        { Equip, Keys.X },
        { Grapple, Keys.LeftShift },
        { MenuUp, Keys.Up },
        { MenuDown, Keys.Down },
        { MenuSelect, Keys.Enter },
        { DebugReset, Keys.R },
        { DebugSwapControls, Keys.Tab },
        { DebugInitInputDevices, Keys.CapsLock },
    };
    public Dictionary<InputAction, Keys> Keyboard1 { get; private set; } = new()
    {
        { Pause, Keys.Escape },
        { MoveLeft, Keys.Left },
        { MoveRight, Keys.Right },
        { Jump, Keys.NumPad0 },
        { Trigger, Keys.NumPad1 },
        { Equip, Keys.NumPad2 },
        { Grapple, Keys.NumPad3 },
        { MenuUp, Keys.Up },
        { MenuDown, Keys.Down },
        { MenuSelect, Keys.Enter },
        { DebugReset, Keys.R },
        { DebugSwapControls, Keys.Tab },
        { DebugInitInputDevices, Keys.CapsLock },
    };
    public static InputBindings Instance { get; } = new();
}

