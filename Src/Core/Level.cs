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
    public readonly Tilemap Tilemap;

    private readonly TilemapSpriteBatchRenderer Renderer = new();

    private Dictionary<string, List<BoundingBox2D>> CollisionData = new();

    public Level(string levelName)
    {
        Tilemap = GamelabGame.Instance.Content.Load<Tilemap>($"Levels/{levelName}");
        Renderer.LoadTilemap(Tilemap);
    }

    // reset the level/room to its initial state
    public void Reset()
    {
        GameState.Instance.ActorManager.actors.Clear();
        SpawnActors();
        GameState.Instance.Camera.EnableWorldBounds(new Rectangle(0, 0, GameState.Instance.ActiveLevel.GetWidth(), GameState.Instance.ActiveLevel.GetHeight()));
    }

    public void SpawnActors()
    {
        var actorLayer = Tilemap.Layers["actors"] as TilemapObjectLayer;

        foreach (var obj in actorLayer.Objects)
        {
            int actorID = obj.Properties["ActorID"].AsInt();
            var spawnData = ActorSpawnList.Data[actorID];
            LevelActor actor = (LevelActor)Activator.CreateInstance(spawnData.ActorType);
            actor.Pos = obj.Position + spawnData.CenterOffset;
            GameState.Instance.ActorManager.actors.Add(actor);
        }
    }

    public int GetWidth() => Tilemap.Width * Tilemap.TileWidth;
    public int GetHeight() => Tilemap.Height * Tilemap.TileHeight;

    public void Draw()
    {
        Renderer.Draw(ActorGraphics.Instance.SpriteBatch, GameState.Instance.Camera);
    }

    public void DebugDrawCollision()
    {
        foreach (var bb in GetCollision("main"))
        {
            ActorGraphics.Instance.SpriteBatch.DrawRectangle(new(bb.Min, bb.Size), Color.Red);
        }

        foreach (var bb in GetCollision("acid"))
        {
            ActorGraphics.Instance.SpriteBatch.DrawRectangle(new(bb.Min, bb.Size), Color.GreenYellow);
        }
    }

    public List<BoundingBox2D> GetCollision(string LayerName, bool rebuild = false)
    {
        if (rebuild || !CollisionData.ContainsKey(LayerName))
        {
            CollisionData[LayerName] = ComputeCollision(LayerName);
        }

        return CollisionData[LayerName];
    }

    BoundingBox2D? GetTileCollision(TilemapTile tile)
    {
        // TODO: maybe do some caching here?
        TilemapTileset tileset = Tilemap.Tilesets.GetTilesetForGid(tile.GlobalId);
        Debug.Assert(tileset != null);
        int localId = tile.GlobalId - tileset.FirstGlobalId;
        var tilesetTile = tileset.GetTileData(localId);
        if (tilesetTile == null) return null;
        foreach (var obj in tilesetTile.CollisionObjects)
        {
            if (obj is TilemapRectangleObject rect)
            {
                return new(rect.Position, rect.Position + rect.Size);
            }
        }
        return null;
    }

    private List<BoundingBox2D> ComputeCollision(string LayerName)
    {
        List<BoundingBox2D> res = [];
        var layer = Tilemap.Layers[LayerName] as TilemapTileLayer;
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
