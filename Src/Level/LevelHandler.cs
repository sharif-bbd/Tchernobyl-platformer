using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Gamelab.Actors;
using Gamelab.Core;
using Microsoft.Xna.Framework;
using MonoGame.Extended;
using MonoGame.Extended.Tilemaps;
using MonoGame.Extended.Tilemaps.Rendering;

namespace Gamelab.Level;

/// <summary>
/// Handles drawing the level and actor collision with the level.
/// </summary>
public class LevelHandler()
{
    private LevelData Data;
    private readonly TilemapSpriteBatchRenderer Renderer = new();
    private List<BoundingBox2D> CollisionData;

    public void LoadLevel(string levelName)
    {
        Data = new LevelData(levelName);
        Renderer.LoadTilemap(Data.Map);
    }

    public void LoadActors()
    {
        var actorLayer = Data.Map.Layers["actors"] as TilemapObjectLayer;

        GameState.Instance.Alexei.Pos = actorLayer.Objects.Single(o => o.Name == "Alexei").Position;
        GameState.Instance.Boris.Pos = actorLayer.Objects.Single(o => o.Name == "Boris").Position;
        GameState.Instance.Alexei.Pos.Y -= GameState.Instance.Alexei.Height / 2;
        GameState.Instance.Boris.Pos.Y -= GameState.Instance.Boris.Height / 2;
    }

    public int GetWidth() => Data.Map.Width * Data.Map.TileWidth;
    public int GetHeight() => Data.Map.Height * Data.Map.TileHeight;

    public void Draw()
    {
        Renderer.Draw(ActorGraphics.Instance.SpriteBatch, GameState.Instance.Camera);
    }

    public void DebugDrawCollision()
    {
        foreach (var bb in GetCollision())
        {
            ActorGraphics.Instance.SpriteBatch.DrawRectangle(new(bb.Min, bb.Size), Color.Red);
        }
    }

    public List<BoundingBox2D> GetCollision(bool rebuild = false)
    {
        if (rebuild || CollisionData == null)
        {
            CollisionData = ComputeCollision();
        }

        return CollisionData;
    }

    BoundingBox2D? GetTileCollision(TilemapTile tile)
    {
        // TODO: maybe do some caching here?
        TilemapTileset tileset = Data.Map.Tilesets.GetTilesetForGid(tile.GlobalId);
        Debug.Assert(tileset != null);
        int localId = tile.GlobalId - tileset.FirstGlobalId;
        var tilesetTile = tileset.GetTileData(localId);
        foreach (var obj in tilesetTile.CollisionObjects)
        {
            if (obj is TilemapRectangleObject rect)
            {
                return new(rect.Position, rect.Size);
            }
        }
        return null;
    }

    private List<BoundingBox2D> ComputeCollision()
    {
        List<BoundingBox2D> res = [];
        var layer = Data.Map.Layers["main"] as TilemapTileLayer;
        foreach (TilemapTileEntry tile in layer.GetTiles())
        {
            if (GetTileCollision(tile.Tile) is BoundingBox2D coll)
            {
                coll = coll.Translate(new(tile.X * layer.TileWidth, tile.Y * layer.TileHeight));
                res.Add(coll);
            }
        }

        return res;
    }
}
