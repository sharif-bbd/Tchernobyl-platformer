using System;
using MonoGame.Extended;

namespace Gamelab.Core;

public readonly struct CollisionSensor(CollisionSensor.ColliderFlags flags, float offsetX, float offsetY, float size)
{
    [Flags]
    public enum ColliderFlags
    {
        Horizontal = 0 << 0,
        Vertical = 1 << 0,
        ImmuneToAcid = 1 << 1
    }

    public readonly ColliderFlags Flags = flags;
    public readonly float OffsetX = offsetX;
    public readonly float OffsetY = offsetY;
    public readonly float Size = size;

    public readonly bool IsVertical() => Flags.HasFlag(ColliderFlags.Vertical);

    public readonly LineSegment2D GetLine()
    {
        if (IsVertical())
        {
            return new LineSegment2D(new(OffsetX, OffsetY - Size / 2), new(OffsetX, OffsetY + Size / 2));
        }
        else
        {
            return new LineSegment2D(new(OffsetX - Size / 2, OffsetY), new(OffsetX + Size / 2, OffsetY));
        }
    }
}
