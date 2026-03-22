using Gamelab.Actors;
using Microsoft.Xna.Framework;
using MonoGame.Extended;

namespace Gamelab.Core;

public class Collider(LevelActor owner, CollisionData data)
{
    public readonly LevelActor Owner = owner;
    public CollisionData Data = data;

    public LineSegment2D FootSensor => Data.Foot.GetLine(Owner.Pos);
    public LineSegment2D WallSensorL => Data.WallL.GetLine(Owner.Pos);
    public LineSegment2D WallSensorR => Data.WallR.GetLine(Owner.Pos);
    public LineSegment2D HeadSensor => Data.Head.GetLine(Owner.Pos);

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

    private bool SensorCheck(CollisionSensor sensor, CollisionSensor.ColliderFlags collisionFlags, BoundingBox2D tile)
    {
        if (!sensor.Flags.HasFlag(collisionFlags))
        {
            return false;
        }
        return tile.Contains(sensor.GetBounds(Owner.Pos)) != ContainmentType.Disjoint;
    }

    private bool SensorCheckAny(CollisionSensor.ColliderFlags collisionFlags, BoundingBox2D tile)
    {
        return SensorCheck(Data.Foot, collisionFlags, tile) ||
               SensorCheck(Data.WallL, collisionFlags, tile) ||
               SensorCheck(Data.WallR, collisionFlags, tile) ||
               SensorCheck(Data.Head, collisionFlags, tile);
    }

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
            if (SensorCheck(Data.WallL, CollisionSensor.ColliderFlags.CollideWithSolid, r))
            {
                WallLCollisionInfo.ResolveShift = ShiftCalcWallL(r);
                WallLCollisionInfo.WasCollided = true;
            }
            if (SensorCheck(Data.WallR, CollisionSensor.ColliderFlags.CollideWithSolid, r))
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
            if (SensorCheck(Data.Foot, CollisionSensor.ColliderFlags.CollideWithSolid, r))
            {
                FootCollisionInfo.ResolveShift = ShiftCalcFoot(r);
                FootCollisionInfo.WasCollided = true;
            }
            if (SensorCheck(Data.Head, CollisionSensor.ColliderFlags.CollideWithSolid, r))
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
            if (SensorCheckAny(CollisionSensor.ColliderFlags.CollideWithAcid, r))
            {
                return true;
            }
        }
        return false;
    }
}
