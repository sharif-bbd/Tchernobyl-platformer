using System;
using System.Collections.Generic;
using Gamelab.Core;
using Microsoft.Xna.Framework;
using MonoGame.Extended;

namespace Gamelab.Actors;

public class Hook
{
    private readonly List<Vector2> _anchors = new();
    private readonly List<int> _wrapSigns = new();
    public float Length { get; private set; }
    public bool Attached { get; private set; }
    private const float MaxGrappleDist = 160f;
    private const float EPS = 0.01f;

    private Vector2 Anchor => _anchors[^1];
    private static PlayerAlexei Alexei => GameState.Instance.Alexei;
    private static List<BoundingBox2D> Tiles => GameState.Instance.ActiveLevel.GetCollision(Level.CollisionType.Solid);

    public void Grapple(Vector2 dir)
    {
        HitScanResult hsr = HitScan(dir);

        if (hsr.hit)
        {
            Attached = true;
            _anchors.Clear();
            _wrapSigns.Clear();
            _anchors.Add(hsr.pos);
            Length = Vector2.Distance(hsr.pos, Alexei.Pos);
        }
    }

    public void Ungrapple()
    {
        Attached = false;
        _anchors.Clear();
        _wrapSigns.Clear();
    }

    public void Update()
    {
        if (!Attached) return;

        CheckUnwrap();
        CheckWrap();
        ApplyConstraint();
    }

    public void Draw()
    {
        if (!Attached) return;

        var sb = ActorGraphics.Instance.SpriteBatch;

        for (int i = 0; i < _anchors.Count - 1; i++)
        {
            sb.DrawLine(_anchors[i], _anchors[i + 1], Color.White, 2f);
        }
        sb.DrawLine(_anchors[^1], Alexei.Pos, Color.White, 2f);

        sb.FillRectangle(_anchors[0].X - 3, _anchors[0].Y - 3, 6, 6, Color.White);
    }

    public struct HitScanResult
    {
        public Vector2 pos;
        public bool hit;
    }

    public HitScanResult HitScan(Vector2 dir)
    {
        dir.Normalize();

        LineSegment2D segment = new(Alexei.Pos, Alexei.Pos + dir * MaxGrappleDist);
        float bestT = float.MaxValue;

        foreach (BoundingBox2D tile in Tiles)
        {
            if (segment.Intersects(tile, out float? tMin, out _) && tMin.HasValue && tMin.Value < bestT)
            {
                bestT = tMin.Value;
            }
        }

        if (bestT >= float.MaxValue)
        {
            return new HitScanResult
            {
                pos = segment.End,
                hit = false
            };
        }
        else
        {
            return new HitScanResult
            {
                pos = Vector2.Lerp(segment.Start, segment.End, bestT) - dir * EPS,
                hit = true
            };
        }
    }

    private void ApplyConstraint()
    {
        Vector2 anchor = Anchor;
        Vector2 diff = Alexei.Pos - anchor;
        float dist = diff.Length();

        if (dist < Length)
        {
            Length = dist;
        }

        if (dist > Length && dist > EPS)
        {
            Vector2 dir = diff / dist;
            Alexei.Pos = anchor + dir * Length;

            float radialSpeed = Vector2.Dot(Alexei.Vel, dir);
            if (radialSpeed > 0f)
            {
                Alexei.Vel -= dir * radialSpeed;
            }
        }
    }

    private void CheckWrap()
    {
        var ropeSegment = new LineSegment2D(Anchor, Alexei.Pos);
        float bestT = float.MaxValue;
        Vector2 bestCorner = default;

        var corners = new Vector2[4];
        foreach (var tile in Tiles)
        {
            tile.GetCorners(corners);
            LineSegment2D[] edges = [
                new(corners[0], corners[1]),
                new(corners[2], corners[3]),
                new(corners[0], corners[3]),
                new(corners[1], corners[2]),
            ];

            foreach (var edge in edges)
            {
                if (!ropeSegment.Intersects(edge, out float? t, out _, out _))
                    continue;
                if (!t.HasValue || t.Value <= EPS || t.Value >= 1f - EPS || t.Value >= bestT)
                    continue;

                Vector2 ropeDir = Alexei.Pos - Anchor;
                Vector2 tileCenter = tile.Center;
                float centerSide = Cross(ropeDir, tileCenter - Anchor);
                float side0 = Cross(ropeDir, edge.Start - Anchor);
                Vector2 corner = MathF.Sign(side0) != MathF.Sign(centerSide) ? edge.Start : edge.End;

                // not nessecary if tiles dont overlap (is n^2)
                if (IsInsideOtherTile(corner, tile))
                    continue;

                bestT = t.Value;
                bestCorner = corner;
            }
        }

        if (bestT < float.MaxValue)
        {
            float usedLength = Vector2.Distance(Anchor, bestCorner);
            Length = MathF.Max(Length - usedLength, 1f);

            Vector2 prevDir = bestCorner - Anchor;
            Vector2 nextDir = Alexei.Pos - bestCorner;

            _anchors.Add(bestCorner);
            _wrapSigns.Add(Math.Sign(Cross(prevDir, nextDir)));
        }
    }

    private void CheckUnwrap()
    {
        Vector2 playerPos = Alexei.Pos;

        while (_anchors.Count >= 2)
        {
            Vector2 current = _anchors[^1];
            Vector2 prev = _anchors[^2];
            int wrapSign = _wrapSigns[^1];

            int currentSign = Math.Sign(Cross(current - prev, playerPos - current));
            if (currentSign == wrapSign || currentSign == 0)
                break;

            Length += Vector2.Distance(prev, current);
            _anchors.RemoveAt(_anchors.Count - 1);
            _wrapSigns.RemoveAt(_wrapSigns.Count - 1);
        }
    }

    private static bool IsInsideOtherTile(Vector2 point, BoundingBox2D exclude)
    {
        foreach (var tile in Tiles)
        {
            if (tile.Equals(exclude)) continue;
            if (point.X > tile.Min.X + 0.5f && point.X < tile.Max.X - 0.5f && point.Y > tile.Min.Y + 0.5f && point.Y < tile.Max.Y - 0.5f) return true;
        }
        return false;
    }

    private static float Cross(Vector2 a, Vector2 b)
    {
        return a.X * b.Y - a.Y * b.X;
    }
}
