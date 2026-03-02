using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Gamelab.Utils.Input;
public static class ControlStateFactory
{
    public static IControlState Create(GamelabGame game, PlayerIndex player)
    {
        var gamePad = GamePad.GetState(player);
        if (gamePad.IsConnected)
            return new GamePadControlState(game, gamePad, player);

        return new KeyboardControlState(Keyboard.GetState(), player);
    }
}