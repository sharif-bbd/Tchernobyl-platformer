using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Gamelab.Utils.Input;
public class GamePadControlState : IControlState
{
    private GamePadState state;
    private readonly PlayerIndex _player;
    private readonly GamelabGame _game;

    public GamePadControlState(GamelabGame game, GamePadState state, PlayerIndex player)
    {
        _game = game;
        _player = player;
        this.state = state;
    }

    public void UpdateState(KeyboardState keyboard, Dictionary<int, GamePadState> gamePads)    
    {   
        if (!gamePads.ContainsKey((int)_player)) {
            _game.logger.Error($"GamePad for player {_player} disconnected!");
            return;
        }
        state = gamePads[(int)_player];
    }

    public bool IsButtonDown(Buttons button) => state.IsButtonDown(button);
    public bool IsButtonUp(Buttons button) => state.IsButtonUp(button);
    public Vector2 LeftThumbstick => state.ThumbSticks.Left;

}