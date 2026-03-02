using Microsoft.Xna.Framework;

namespace Gamelab.Character;

public class Alexei : Character
{
    public override float GroundSpeed => 4f;
    public override float AirSpeed => 5f;
    public override float AirAcceleration => 0.5f;
    public override float JumpVelocity => -10f;
    public override int JumpBoostFrames => 8;
    public override float Gravity => 1.2f;
    public override float MaxSpeedX => 5f;
    public override float MaxSpeedY => 10f;
    public override float Width => 10f;
    public override float Height => 20f;
    public override Color GroundColor => Color.Yellow;
    public override Color AirColor => Color.Red;
}
