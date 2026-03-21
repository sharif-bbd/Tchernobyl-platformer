using Gamelab.Actors;
using Microsoft.Xna.Framework;
using MonoGame.Extended;

namespace Gamelab.Core;

public class Collider(LevelActor owner, ColliderData foot, ColliderData wallL, ColliderData wallR, ColliderData head)
{
    public readonly LevelActor Owner = owner;
    public readonly ColliderData FootSensorData = foot;
    public readonly ColliderData WallSensorDataL = wallL;
    public readonly ColliderData WallSensorDataR = wallR;
    public readonly ColliderData HeadSensorData = head;

    private LineSegment2D OffsetLine(LineSegment2D line) => new(line.Start + Owner.Pos, line.End + Owner.Pos);

    public LineSegment2D FootSensor => OffsetLine(FootSensorData.GetLine());
    public LineSegment2D WallSensorL => OffsetLine(WallSensorDataL.GetLine());
    public LineSegment2D WallSensorR => OffsetLine(WallSensorDataR.GetLine());
    public LineSegment2D HeadSensor => OffsetLine(HeadSensorData.GetLine());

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
        CollisionCheck();
        var footColor = FootCollisionInfo.WasCollided ? Color.Magenta : Color.Green;
        ActorGraphics.Instance.SpriteBatch.DrawLine(FootSensor.Start, FootSensor.End, footColor);
        var wallLColor = WallLCollisionInfo.WasCollided ? Color.Magenta : Color.Green;
        ActorGraphics.Instance.SpriteBatch.DrawLine(WallSensorL.Start, WallSensorL.End, wallLColor);
        var wallRColor = WallRCollisionInfo.WasCollided ? Color.Magenta : Color.Green;
        ActorGraphics.Instance.SpriteBatch.DrawLine(WallSensorR.Start, WallSensorR.End, wallRColor);
        var headColor = HeadCollisionInfo.WasCollided ? Color.Magenta : Color.Green;
        ActorGraphics.Instance.SpriteBatch.DrawLine(HeadSensor.Start, HeadSensor.End, headColor);
    }

    private float ShiftCalcFoot(BoundingBox2D collision) => collision.Min.Y - FootSensor.Midpoint.Y;
    private float ShiftCalcWallL(BoundingBox2D collision) => collision.Max.X - WallSensorL.Midpoint.X;
    private float ShiftCalcWallR(BoundingBox2D collision) => collision.Min.X - WallSensorR.Midpoint.X;
    private float ShiftCalcHead(BoundingBox2D collision) => collision.Max.Y - HeadSensor.Midpoint.Y;

    public void CollisionCheck()
    {
        CollisionCheckX();
        CollisionCheckY();
    }

    public void CollisionCheckX()
    {
        WallLCollisionInfo.WasCollided = false;
        WallRCollisionInfo.WasCollided = false;
        foreach (BoundingBox2D r in GameState.Instance.ActiveLevel.GetCollision(Level.CollisionType.Solid))
        {
            if (r.Contains(WallSensorL.GetBounds()) != ContainmentType.Disjoint)
            {
                WallLCollisionInfo.ResolveShift = ShiftCalcWallL(r);
                WallLCollisionInfo.WasCollided = true;
            }
            if (r.Contains(WallSensorR.GetBounds()) != ContainmentType.Disjoint)
            {
                WallRCollisionInfo.ResolveShift = ShiftCalcWallR(r);
                WallRCollisionInfo.WasCollided = true;
            }
        }
    }

    public void CollisionCheckY()
    {
        FootCollisionInfo.WasCollided = false;
        HeadCollisionInfo.WasCollided = false;
        foreach (BoundingBox2D r in GameState.Instance.ActiveLevel.GetCollision(Level.CollisionType.Solid))
        {
            if (r.Contains(FootSensor.GetBounds()) != ContainmentType.Disjoint)
            {
                FootCollisionInfo.ResolveShift = ShiftCalcFoot(r);
                FootCollisionInfo.WasCollided = true;
            }
            if (r.Contains(HeadSensor.GetBounds()) != ContainmentType.Disjoint)
            {
                HeadCollisionInfo.ResolveShift = ShiftCalcHead(r);
                HeadCollisionInfo.WasCollided = true;
            }
        }
    }

    public bool CheckAcid()
    {
        foreach (BoundingBox2D r in GameState.Instance.ActiveLevel.GetCollision(Level.CollisionType.Acid))
        {
            if (
                r.Contains(FootSensor.GetBounds()) != ContainmentType.Disjoint ||
                r.Contains(WallSensorL.GetBounds()) != ContainmentType.Disjoint ||
                r.Contains(WallSensorR.GetBounds()) != ContainmentType.Disjoint ||
                r.Contains(HeadSensor.GetBounds()) != ContainmentType.Disjoint
            )
            {
                return true;
            }
        }
        return false;
    }
}
