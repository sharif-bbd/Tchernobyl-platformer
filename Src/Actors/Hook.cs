using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using MonoGame.Extended;

namespace Gamelab.Actors;

public class Hook
{
    private readonly List<Vector2> _anchors = new();
    private readonly List<int> _wrapSigns = new();

    public float ActiveLength { get; private set; }
    public bool IsAttached { get; private set; }
    public Vector2 ActiveAnchor => _anchors[^1];
    public IReadOnlyList<Vector2> Anchors => _anchors;

    public void Attach(Vector2 target, Vector2 playerPos)
    {
        _anchors.Clear();
        _wrapSigns.Clear();
        _anchors.Add(target);
        ActiveLength = Vector2.Distance(target, playerPos);
        IsAttached = true;
    }

    public void Detach()
    {
        _anchors.Clear();
        _wrapSigns.Clear();
        IsAttached = false;
    }

    public void Update(ref Vector2 pos, ref Vector2 vel, List<BoundingBox2D> tiles)
    {
        if (!IsAttached) return;

        CheckUnwrap(pos);
        CheckWrap(pos, tiles);
        ApplyConstraint(ref pos, ref vel);
    }

    private void ApplyConstraint(ref Vector2 pos, ref Vector2 vel)
    {
        Vector2 anchor = ActiveAnchor;
        Vector2 diff = pos - anchor;
        float dist = diff.Length();

        // Rope can shorten but never lengthen
        if (dist < ActiveLength)
            ActiveLength = dist;

        if (dist > ActiveLength && dist > 0f)
        {
            Vector2 dir = diff / dist;
            pos = anchor + dir * ActiveLength;

            // Remove radial velocity, keep tangential (pendulum behavior)
            float radialSpeed = Vector2.Dot(vel, dir);
            if (radialSpeed > 0f)
                vel -= dir * radialSpeed;
        }
    }

    private void CheckWrap(Vector2 playerPos, List<BoundingBox2D> tiles)
    {
        Vector2 anchor = ActiveAnchor;
        float bestT = float.MaxValue;
        Vector2 bestCorner = default;

        for (int ti = 0; ti < tiles.Count; ti++)
        {
            var tile = tiles[ti];

            Vector2 tl = new(tile.Min.X, tile.Min.Y);
            Vector2 tr = new(tile.Max.X, tile.Min.Y);
            Vector2 bl = new(tile.Min.X, tile.Max.Y);
            Vector2 br = new(tile.Max.X, tile.Max.Y);

            // 4 edges: top, bottom, left, right
            CheckEdge(anchor, playerPos, tl, tr, tile, tiles, ref bestT, ref bestCorner);
            CheckEdge(anchor, playerPos, bl, br, tile, tiles, ref bestT, ref bestCorner);
            CheckEdge(anchor, playerPos, tl, bl, tile, tiles, ref bestT, ref bestCorner);
            CheckEdge(anchor, playerPos, tr, br, tile, tiles, ref bestT, ref bestCorner);
        }

        if (bestT < float.MaxValue)
        {
            float usedLength = Vector2.Distance(anchor, bestCorner);
            ActiveLength = MathF.Max(ActiveLength - usedLength, 1f);

            Vector2 prevDir = bestCorner - anchor;
            Vector2 nextDir = playerPos - bestCorner;
            _wrapSigns.Add(Math.Sign(Cross(prevDir, nextDir)));
            _anchors.Add(bestCorner);
        }
    }

    private static void CheckEdge(
        Vector2 anchor, Vector2 playerPos,
        Vector2 e0, Vector2 e1,
        BoundingBox2D tile, List<BoundingBox2D> tiles,
        ref float bestT, ref Vector2 bestCorner)
    {
        if (!SegmentIntersect(anchor, playerPos, e0, e1, out float t, out _))
            return;
        if (t <= 0.01f || t >= 0.99f || t >= bestT)
            return;

        // Pick the corner on the opposite side of the rope from the tile center.
        // The rope wraps around the "outer" corner of the tile.
        Vector2 ropeDir = playerPos - anchor;
        Vector2 tileCenter = new(tile.Center.X, tile.Center.Y);
        float centerSide = Cross(ropeDir, tileCenter - anchor);
        float side0 = Cross(ropeDir, e0 - anchor);
        Vector2 corner = MathF.Sign(side0) != MathF.Sign(centerSide) ? e0 : e1;

        // Skip corners that are buried inside adjacent tiles
        if (IsInsideOtherTile(corner, tile, tiles))
            return;

        bestT = t;
        bestCorner = corner;
    }

    private void CheckUnwrap(Vector2 playerPos)
    {
        // Unwrap as many layers as needed (player may swing past multiple wraps in one frame)
        while (_anchors.Count >= 2)
        {
            Vector2 current = _anchors[^1];
            Vector2 prev = _anchors[^2];
            int wrapSign = _wrapSigns[^1];

            Vector2 prevDir = current - prev;
            Vector2 nextDir = playerPos - current;
            int currentSign = Math.Sign(Cross(prevDir, nextDir));

            if (currentSign == wrapSign || currentSign == 0)
                break;

            // Winding direction reversed — unwrap this anchor
            float removedLength = Vector2.Distance(prev, current);
            ActiveLength += removedLength;
            _anchors.RemoveAt(_anchors.Count - 1);
            _wrapSigns.RemoveAt(_wrapSigns.Count - 1);
        }
    }

    private static bool IsInsideOtherTile(Vector2 point, BoundingBox2D exclude, List<BoundingBox2D> tiles)
    {
        const float eps = 0.5f;
        for (int i = 0; i < tiles.Count; i++)
        {
            var tile = tiles[i];
            if (tile.Equals(exclude)) continue;
            if (point.X > tile.Min.X + eps && point.X < tile.Max.X - eps &&
                point.Y > tile.Min.Y + eps && point.Y < tile.Max.Y - eps)
                return true;
        }
        return false;
    }

    private static float Cross(Vector2 a, Vector2 b)
        => a.X * b.Y - a.Y * b.X;

    private static bool SegmentIntersect(Vector2 a1, Vector2 a2, Vector2 b1, Vector2 b2, out float t, out float u)
    {
        t = u = 0f;
        Vector2 d1 = a2 - a1;
        Vector2 d2 = b2 - b1;
        float denom = d1.X * d2.Y - d1.Y * d2.X;
        if (MathF.Abs(denom) < 1e-8f) return false;

        Vector2 d = b1 - a1;
        t = (d.X * d2.Y - d.Y * d2.X) / denom;
        u = (d.X * d1.Y - d.Y * d1.X) / denom;
        return t > 0f && t < 1f && u >= 0f && u <= 1f;
    }
}
