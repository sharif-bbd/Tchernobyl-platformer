using System;
using System.Collections.Generic;
using System.Diagnostics;
using Gamelab.Actors;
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
    public readonly string Name;
    public readonly Tilemap Tilemap;

    private readonly TilemapSpriteBatchRenderer Renderer = new();

    private Dictionary<CollisionType, List<BoundingBox2D>> CollisionData = [];

    public Level(string levelName)
    {
        Name = levelName;
        Tilemap = GamelabGame.Instance.Content.Load<Tilemap>($"Levels/{levelName}");
        Renderer.LoadTilemap(Tilemap);
    }

    // reset the level/room to its initial state
    public void Reset()
    {
        GameState.Instance.ActorManager.actors.Clear();
        SpawnActors();
        GameState.Instance.LevelCam.Reset();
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
        Renderer.Draw(ActorGraphics.Instance.SpriteBatch, GameState.Instance.LevelCam.Camera);
    }

    [Flags]
    public enum CollisionType
    {
        Solid,
        Acid
    };

    public void DebugDrawCollision()
    {
        foreach (var bb in GetCollision(CollisionType.Solid))
        {
            ActorGraphics.Instance.SpriteBatch.DrawRectangle(new(bb.Min, bb.Size), Color.Red);
        }

        foreach (var bb in GetCollision(CollisionType.Acid))
        {
            ActorGraphics.Instance.SpriteBatch.DrawRectangle(new(bb.Min, bb.Size), Color.GreenYellow);
        }
    }

    public List<BoundingBox2D> GetCollision(CollisionType type, bool rebuild = false)
    {
        if (!rebuild && CollisionData.TryGetValue(type, out List<BoundingBox2D> value))
        {
            return value;
        }

        CollisionData[type] = ComputeCollision(type);

        return CollisionData[type];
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

    private bool IsTileType(TilemapTile tile, CollisionType type)
    {
        var tileData = tile.GetTileData(Tilemap.Tilesets);
        if (tileData == null) return false;
        var props = tile.GetTileData(Tilemap.Tilesets).Properties;
        foreach (var collisionType in Enum.GetValues<CollisionType>())
        {
            if (!type.HasFlag(collisionType))
            {
                continue;
            }
            bool isType = type switch
            {
                CollisionType.Solid => props.GetBool("IsSolid", false),
                CollisionType.Acid => props.GetBool("IsAcid", false),
                _ => throw new NotImplementedException()
            };
            if (isType)
            {
                return true;
            }
        }
        return false;
    }

    private List<BoundingBox2D> ComputeCollision(CollisionType type)
    {
        List<BoundingBox2D> res = [];
        foreach (var layer in Tilemap.Layers)
        {
            if (layer is TilemapTileLayer tileLayer)
            {
                foreach (TilemapTileEntry tile in tileLayer.GetTiles())
                {
                    if (!IsTileType(tile.Tile, type))
                    {
                        continue;
                    }
                    if (GetTileCollision(tile.Tile) is BoundingBox2D coll)
                    {
                        coll = coll.Translate(new(tile.X * tileLayer.TileWidth, tile.Y * tileLayer.TileHeight));
                        res.Add(coll);
                    }
                }
            }
        }

        return res;
    }
}
