namespace Gamelab.Input;

public class InputHandler
{
    public InputState State { get; set; }

    public static InputHandler Instance { get; } = new();
}
