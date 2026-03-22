using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using MonoGame.Extended;

namespace Gamelab.Core;

public readonly struct CollisionSensor(CollisionSensor.ColliderFlags flags, HashSet<Level.CollisionType> collideWith, float offsetX, float offsetY, float size)
{
    [Flags]
    public enum ColliderFlags
    {
        Horizontal = 0 << 0,
        Vertical = 1 << 0
    }

    public static HashSet<Level.CollisionType> DefaultCollisionTypes = [Level.CollisionType.Solid, Level.CollisionType.Acid];

    public readonly ColliderFlags Flags = flags;
    public readonly HashSet<Level.CollisionType> CollideWith = collideWith;
    public readonly float OffsetX = offsetX;
    public readonly float OffsetY = offsetY;
    public readonly float Size = size;

    public readonly bool IsVertical() => Flags.HasFlag(ColliderFlags.Vertical);

    public readonly LineSegment2D GetLine(Vector2 actorPos = default)
    {
        LineSegment2D res;
        if (IsVertical())
        {
            res = new(new(OffsetX, OffsetY - Size / 2), new(OffsetX, OffsetY + Size / 2));
        }
        else
        {
            res = new(new(OffsetX - Size / 2, OffsetY), new(OffsetX + Size / 2, OffsetY));
        }
        return new(res.Start + actorPos, res.End + actorPos);
    }

    public readonly BoundingBox2D GetBounds(Vector2 actorPos = default)
    {
        return GetLine(actorPos).GetBounds();
    }
}
