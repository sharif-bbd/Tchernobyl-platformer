using Gamelab.Input;
using Microsoft.Xna.Framework;

namespace Gamelab.Actors;

public class PlayerAlexei : PlayerBase
{
    public override float GroundSpeed => 4f;
    public override float AirSpeed => 5f;
    public override float AirAcceleration => 0.5f;
    public override float JumpVelocity => -10f;
    public override int JumpBoostFrames => 8;
    public override float Gravity => 1.2f;
    public override float MaxSpeedX => 5f;
    public override float MaxSpeedY => 10f;
    public override float Width => 16f;
    public override float Height => 32f;
    public override Color Color => Color.CornflowerBlue;

    public override ControllerState CurrentInput => InputHandler.Instance.State.InputPlayerA;
}
