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

namespace Gamelab.Core;

/// <summary>
/// de lävl
/// </summary>
public class Level
{
    public Tilemap Tilemap;
    public Vector2 SpawnpointAlexei;
    public Vector2 SpawnpointBoris;

    private readonly TilemapSpriteBatchRenderer Renderer = new();
    private List<BoundingBox2D> CollisionData;

    public Level(string levelName)
    {
        Tilemap = GamelabGame.Instance.Content.Load<Tilemap>($"Levels/{levelName}");
        Renderer.LoadTilemap(Tilemap);

        var actorLayer = Tilemap.Layers["actors"] as TilemapObjectLayer;
        SpawnpointAlexei = actorLayer.Objects.Single(o => o.Name == "Alexei").Position;
        SpawnpointBoris = actorLayer.Objects.Single(o => o.Name == "Boris").Position;
        SpawnpointAlexei.Y -= GameState.Instance.Alexei.Height / 2;
        SpawnpointBoris.Y -= GameState.Instance.Boris.Height / 2;
    }

    public void SpawnActors()
    {
        GameState.Instance.Alexei.Pos = SpawnpointAlexei;
        GameState.Instance.Boris.Pos = SpawnpointBoris;
    }

    public int GetWidth() => Tilemap.Width * Tilemap.TileWidth;
    public int GetHeight() => Tilemap.Height * Tilemap.TileHeight;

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
        TilemapTileset tileset = Tilemap.Tilesets.GetTilesetForGid(tile.GlobalId);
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
        var layer = Tilemap.Layers["main"] as TilemapTileLayer;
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
