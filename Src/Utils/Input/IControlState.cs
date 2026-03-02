using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Gamelab.Utils.Input;
public interface IControlState
{
    void UpdateState(KeyboardState keyboard, Dictionary<int, GamePadState> gamePads);
    bool IsButtonDown(Buttons button);
    bool IsButtonUp(Buttons button);
    Vector2 LeftThumbstick { get; }
}
