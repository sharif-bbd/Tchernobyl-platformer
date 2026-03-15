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

    public struct CollisionInfo
    {
        public float ResolveShift;
        public bool WasCollided;
    };

    public CollisionInfo FootCollisionInfo;
    public CollisionInfo WallLCollisionInfo;
    public CollisionInfo WallRCollisionInfo;
    public CollisionInfo HeadCollisionInfo;

    public void DebugRender()
    {
        var footColor = IsFootCollision() ? Color.Magenta : Color.Green;
        ActorGraphics.Instance.SpriteBatch.DrawRectangle(FootSensor, footColor);
        var wallLColor = IsWallCollisionL() ? Color.Magenta : Color.Green;
        ActorGraphics.Instance.SpriteBatch.DrawRectangle(WallSensorL, wallLColor);
        var wallRColor = IsWallCollisionR() ? Color.Magenta : Color.Green;
        ActorGraphics.Instance.SpriteBatch.DrawRectangle(WallSensorR, wallRColor);
        var headColor = IsHeadCollision() ? Color.Magenta : Color.Green;
        ActorGraphics.Instance.SpriteBatch.DrawRectangle(HeadSensor, headColor);
    }

    public bool IsFootCollision()
    {
        foreach (RectangleF r in GameState.Instance.Level.GetCollision())
        {
            if (r.Intersects(FootSensor))
            {
                FootCollisionInfo.ResolveShift = r.Top - FootSensor.Top;
                FootCollisionInfo.WasCollided = true;
                return true;
            }
        }
        FootCollisionInfo.WasCollided = false;
        return false;
    }

    public bool IsWallCollisionL()
    {
        foreach (RectangleF r in GameState.Instance.Level.GetCollision())
        {
            if (r.Intersects(WallSensorL))
            {
                WallLCollisionInfo.ResolveShift = r.Right - WallSensorL.Right;
                WallLCollisionInfo.WasCollided = true;
                return true;
            }
        }
        WallLCollisionInfo.WasCollided = false;
        return false;
    }

    public bool IsWallCollisionR()
    {
        foreach (RectangleF r in GameState.Instance.Level.GetCollision())
        {
            if (r.Intersects(WallSensorR))
            {
                WallRCollisionInfo.ResolveShift = r.Left - WallSensorR.Left;
                WallRCollisionInfo.WasCollided = true;
                return true;
            }
        }
        WallRCollisionInfo.WasCollided = false;
        return false;
    }

    public bool IsHeadCollision()
    {
        foreach (RectangleF r in GameState.Instance.Level.GetCollision())
        {
            if (r.Intersects(HeadSensor))
            {
                HeadCollisionInfo.ResolveShift = r.Bottom - HeadSensor.Bottom;
                HeadCollisionInfo.WasCollided = true;
                return true;
            }
        }
        HeadCollisionInfo.WasCollided = false;
        return false;
    }
}
