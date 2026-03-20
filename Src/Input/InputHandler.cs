using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using static Gamelab.Input.InputAction;


namespace Gamelab.Input;

public interface IInputDevice;
public record KeyboardLeft : IInputDevice;
public record KeyboardRight : IInputDevice;
public record Controller(int Idx) : IInputDevice;

public static class InputHandler
{
    public static ControllerState InputPlayerA { get; private set; }
    public static ControllerState InputPlayerB { get; private set; }
    private static IInputDevice DevicePlayerA = null;
    private static IInputDevice DevicePlayerB = null;
    private static int SwapTimeout = 0;
    public static bool IsReplaying { get; private set; } = false;
    public static bool IsRecording { get; private set; } = false;
    public static InputStateHistory ReplayFile { get; private set; } = new();

    static InputHandler()
    {
        InitInputDevices();
        InputPlayerA = new ControllerState();
        InputPlayerB = new ControllerState();
    }

    // Sample the current state of the input devices and update the InputState accordingly.
    public static void SampleAndUpdate()
    {
        if (IsReplaying)
        {
            var replayState = ReplayFile.Sample();
            if (replayState != null)
            {
                InputPlayerA = replayState.Value.InputPlayerA;
                InputPlayerB = replayState.Value.InputPlayerB;
                return;
            }
            IsReplaying = false;
            ReplayFile = new();
        }

        SwapTimeout = Math.Max(0, SwapTimeout - 1);
        var keyboard = Keyboard.GetState();

        GamePadState? gamePadA = DevicePlayerA is Controller ca ? GamePad.GetState(ca.Idx) : null;
        GamePadState? gamePadB = DevicePlayerB is Controller cb ? GamePad.GetState(cb.Idx) : null;

        // Run InitInputDevices if both controllers are disconnected
        if (gamePadA is { IsConnected: false } && gamePadB is { IsConnected: false })
        {
            InitInputDevices();
            SampleAndUpdate();
            return;
        }

        var newInputPlayerA = DevicePlayerA switch
        {
            KeyboardLeft => GetControllerStateKeyboard(keyboard, true),
            KeyboardRight => GetControllerStateKeyboard(keyboard, false),
            Controller => GetControllerStateGamePad(gamePadA.Value),
            _ => new ControllerState(),
        };
        var newInputPlayerB = DevicePlayerB switch
        {
            KeyboardLeft => GetControllerStateKeyboard(keyboard, true),
            KeyboardRight => GetControllerStateKeyboard(keyboard, false),
            Controller => GetControllerStateGamePad(gamePadB.Value),
            _ => new ControllerState(),
        };

        foreach (InputAction action in Enum.GetValues<InputAction>())
        {
            ((int[])newInputPlayerA.Actions)[(int)action] = Utils.Math.SaturatingUpdate(newInputPlayerA.Actions[(int)action], InputPlayerA.Actions[(int)action]);
            ((int[])newInputPlayerB.Actions)[(int)action] = Utils.Math.SaturatingUpdate(newInputPlayerB.Actions[(int)action], InputPlayerB.Actions[(int)action]);
        }

        InputPlayerA = newInputPlayerA;
        InputPlayerB = newInputPlayerB;

        if (IsRecording)
        {
            ReplayFile.AddCurrentState();
        }
    }

    public static void SwapControls()
    {
        if (SwapTimeout > 0)
            return;
        SwapTimeout = 2;
        (DevicePlayerA, DevicePlayerB) = (DevicePlayerB, DevicePlayerA);
    }

    public static void BeginInputRecording()
    {
        ReplayFile = new InputStateHistory();
        IsRecording = true;
    }

    public static void SaveInputRecording(string name)
    {
        if (!IsRecording)
        {
            return;
        }
        IsRecording = false;
        ReplayFile.SaveToFile(name);
    }

    public static void StartInputReplay(string replayPath)
    {
        ReplayFile = new InputStateHistory(replayPath);
        IsReplaying = true;
    }

    public static void StopInputReplay()
    {
        ReplayFile = new InputStateHistory();
        IsReplaying = false;
    }

    // Initialize input devices by checking connected gamepads. If none are connected, default to keyboard controls.
    // If one gamepad is connected, assign it to Player A and use keyboard for Player B.
    public static void InitInputDevices()
    {
        DevicePlayerA = null;
        DevicePlayerB = null;

        for (int i = 0; i < GamePad.MaximumGamePadCount; i++)
        {
            var capabilities = GamePad.GetCapabilities(i);
            if (capabilities.IsConnected)
            {
                if (DevicePlayerA == null)
                    DevicePlayerA = new Controller(i);
                else if (DevicePlayerB == null)
                {
                    DevicePlayerB = new Controller(i);
                    break;
                }
            }
        }
        DevicePlayerA ??= new KeyboardLeft();

        if (DevicePlayerB == null)
        {
            if (DevicePlayerA is KeyboardLeft)
                DevicePlayerB = new KeyboardRight();
            else
                DevicePlayerB = new KeyboardLeft();
        }
    }

    public static bool GetBoolA(InputAction action) => InputPlayerA.GetBool(action);
    public static bool GetBoolB(InputAction action) => InputPlayerB.GetBool(action);
    public static bool GetBoolAny(InputAction action) => GetBoolA(action) || GetBoolB(action);
    public static bool GetFreshA(InputAction action) => InputPlayerA.GetFresh(action);
    public static bool GetFreshB(InputAction action) => InputPlayerB.GetFresh(action);
    public static bool GetFreshAny(InputAction action) => GetFreshA(action) || GetFreshB(action);
    public static int GetIntA(InputAction action) => InputPlayerA.GetInt(action);
    public static int GetIntB(InputAction action) => InputPlayerB.GetInt(action);
    public static int GetIntAny(InputAction action) => Math.Max(GetIntA(action), GetIntB(action));

    private static ControllerState GetControllerStateGamePad(GamePadState gamePad)
    {
        var actions = new int[Enum.GetValues<InputAction>().Length];
        foreach (InputAction action in Enum.GetValues<InputAction>())
            if (InputBindings.Instance.GamePad.TryGetValue(action, out var button))
                actions[(int)action] = gamePad.IsButtonDown(button) ? 1 : 0;

        // Map thumbstick directions to menu navigation if not already triggered by buttons
        if (actions[(int)MenuDown] == 0 && actions[(int)MenuUp] == 0)
        {
            actions[(int)MenuDown] = gamePad.ThumbSticks.Left.Y < -0.5f ? 1 : 0;
            actions[(int)MenuUp] = gamePad.ThumbSticks.Left.Y > 0.5f ? 1 : 0;
        }

        return new ControllerState(actions, gamePad.ThumbSticks.Left, gamePad.ThumbSticks.Right);
    }

    private static ControllerState GetControllerStateKeyboard(KeyboardState keyboard, bool is_primary)
    {
        var actions = new int[Enum.GetValues<InputAction>().Length];
        var input_bindings = is_primary ? InputBindings.Instance.Keyboard0 : InputBindings.Instance.Keyboard1;
        foreach (InputAction action in Enum.GetValues<InputAction>())
            if (input_bindings.TryGetValue(action, out var key))
                actions[(int)action] = keyboard.IsKeyDown(key) ? 1 : 0;

        var leftStickX = actions[(int)MoveRight] - actions[(int)MoveLeft];
        return new ControllerState(actions, new Vector2(leftStickX, 0), Vector2.Zero);
    }
}
