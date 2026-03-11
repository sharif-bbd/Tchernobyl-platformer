using Gamelab.Actors;
using Microsoft.Xna.Framework;
using MonoGame.Extended;

namespace Gamelab.Core;

public class Collider(ActorBase owner, Vector2 footSensor, Vector2 wallSensorL, Vector2 wallSensorR)
{
    public readonly ActorBase Owner = owner;
    public readonly Vector2 FootSensorOffset = footSensor;
    public readonly Vector2 WallSensorOffsetL = wallSensorL;
    public readonly Vector2 WallSensorOffsetR = wallSensorR;

    public Vector2 FootSensor => Owner.Pos + FootSensorOffset;
    public Vector2 WallSensorL => Owner.Pos + WallSensorOffsetL;
    public Vector2 WallSensorR => Owner.Pos + WallSensorOffsetR;

    public void DebugRender()
    {
        var footColor = IsGroundCollision() ? Color.Magenta : Color.Green;
        ActorGraphics.Instance.SpriteBatch.DrawCircle(new(FootSensor, 2), 2, footColor);
        var wallLColor = IsWallCollisionL() ? Color.Magenta : Color.Green;
        ActorGraphics.Instance.SpriteBatch.DrawCircle(new(WallSensorL, 2), 2, wallLColor);
        var wallRColor = IsWallCollisionR() ? Color.Magenta : Color.Green;
        ActorGraphics.Instance.SpriteBatch.DrawCircle(new(WallSensorR, 2), 2, wallRColor);
    }

    public bool IsGroundCollision()
    {
        return FootSensor.Y >= 300;
    }

    public bool IsWallCollisionL()
    {
        return WallSensorL.X <= 100;
    }

    public bool IsWallCollisionR()
    {
        return WallSensorR.X >= 500;
    }
}
