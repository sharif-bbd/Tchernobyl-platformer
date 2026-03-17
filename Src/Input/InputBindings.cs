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
        { Jump, Buttons.A },
        { Trigger, Buttons.RightTrigger },
        { Equip, Buttons.X },
        { MenuUp, Buttons.DPadUp },
        { MenuDown, Buttons.DPadDown },
        { MenuSelect, Buttons.A },
        { DebugReset, Buttons.Back },
        { DebugSwapControls, Buttons.LeftShoulder },
        { Grapple, Buttons.B }
    };
    public Dictionary<InputAction, Keys> Keyboard0 { get; private set; } = new()
    {
        { Pause, Keys.Escape },
        { MoveLeft, Keys.A },
        { MoveRight, Keys.D },
        { Jump, Keys.Space },
        { Trigger, Keys.LeftShift },
        { Equip, Keys.X },
        { MenuUp, Keys.Up },
        { MenuDown, Keys.Down },
        { MenuSelect, Keys.Enter },
        { DebugReset, Keys.R },
        { DebugSwapControls, Keys.Tab },
        { Grapple, Keys.LeftShift }
    };
    public Dictionary<InputAction, Keys> Keyboard1 { get; private set; } = new()
    {
        { Pause, Keys.Escape },
        { MoveLeft, Keys.Left },
        { MoveRight, Keys.Right },
        { Jump, Keys.NumPad0 },
        { Trigger, Keys.NumPad1 },
        { Equip, Keys.NumPad2 },
        { MenuUp, Keys.Up },
        { MenuDown, Keys.Down },
        { MenuSelect, Keys.Enter },
        { DebugReset, Keys.R },
        { DebugSwapControls, Keys.Tab },
        { Grapple, Keys.NumPad3 }
    };
    public static InputBindings Instance { get; } = new();
}

