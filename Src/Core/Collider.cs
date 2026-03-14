using Gamelab.Actors;
using Microsoft.Xna.Framework;
using MonoGame.Extended;

namespace Gamelab.Core;

public class Collider(ActorBase owner, ColliderData foot, ColliderData wallL, ColliderData wallR, ColliderData head)
{
    public readonly ActorBase Owner = owner;
    public readonly ColliderData FootSensorData = foot;
    public readonly ColliderData WallSensorDataL = wallL;
    public readonly ColliderData WallSensorDataR = wallR;
    public readonly ColliderData HeadSensorData = head;

    public RectangleF FootSensor { get { var tmp = FootSensorData.GetRect(); tmp.Offset(Owner.Pos); return tmp; } }
    public RectangleF WallSensorL { get { var tmp = WallSensorDataL.GetRect(); tmp.Offset(Owner.Pos); return tmp; } }
    public RectangleF WallSensorR { get { var tmp = WallSensorDataR.GetRect(); tmp.Offset(Owner.Pos); return tmp; } }
    public RectangleF HeadSensor { get { var tmp = HeadSensorData.GetRect(); tmp.Offset(Owner.Pos); return tmp; } }

    public float FloorCollisionY;
    public float WallLCollisionX;
    public float WallRCollisionX;
    public float HeadCollisionY;

    public void DebugRender()
    {
        var footColor = IsGroundCollision() ? Color.Magenta : Color.Green;
        ActorGraphics.Instance.SpriteBatch.DrawRectangle(FootSensor, footColor, 1);
        var wallLColor = IsWallCollisionL() ? Color.Magenta : Color.Green;
        ActorGraphics.Instance.SpriteBatch.DrawRectangle(WallSensorL, wallLColor, 1);
        var wallRColor = IsWallCollisionR() ? Color.Magenta : Color.Green;
        ActorGraphics.Instance.SpriteBatch.DrawRectangle(WallSensorR, wallRColor, 1);
        var headColor = IsHeadCollision() ? Color.Magenta : Color.Green;
        ActorGraphics.Instance.SpriteBatch.DrawRectangle(HeadSensor, headColor, 1);
    }

    public bool IsGroundCollision()
    {
        foreach (RectangleF r in GameState.Instance.Level.GetCollision())
        {
            if (r.Intersects(FootSensor))
            {
                FloorCollisionY = r.Top;
                return true;
            }
        }
        return false;
    }

    public bool IsWallCollisionL()
    {
        foreach (RectangleF r in GameState.Instance.Level.GetCollision())
        {
            if (r.Intersects(WallSensorL))
            {
                WallLCollisionX = r.Right;
                return true;
            }
        }
        return false;
    }

    public bool IsWallCollisionR()
    {
        foreach (RectangleF r in GameState.Instance.Level.GetCollision())
        {
            if (r.Intersects(WallSensorR))
            {
                WallRCollisionX = r.Left;
                return true;
            }
        }
        return false;
    }

    public bool IsHeadCollision()
    {
        foreach (RectangleF r in GameState.Instance.Level.GetCollision())
        {
            if (r.Intersects(HeadSensor))
            {
                HeadCollisionY = r.Bottom;
                return true;
            }
        }
        return false;
    }
}
