using System;
using MonoGame.Extended;

namespace Gamelab.Core;

public struct ColliderData(ColliderData.ColliderFlags flags, float offsetX, float offsetY, float size)
{
    [Flags]
    public enum ColliderFlags
    {
        Horizontal = 0 << 0,
        Vertical = 1 << 0,
    }
    public ColliderFlags Flags = flags;
    public float OffsetX = offsetX;
    public float OffsetY = offsetY;
    public float Size = size;

    public readonly bool IsVertical() => Flags.HasFlag(ColliderFlags.Vertical);

    public readonly RectangleF GetRect()
    {
        if (IsVertical())
        {
            return new RectangleF(OffsetX, OffsetY - Size / 2, 0.001f, Size);
        }
        else
        {
            return new RectangleF(OffsetX - Size / 2, OffsetY, Size, 0.001f);
        }
    }
}
