using System;
using System.Collections.Generic;
using System.Diagnostics;
using Gamelab.Actors;
using Gamelab.Core;
using Microsoft.Xna.Framework;
using MonoGame.Extended;
using MonoGame.Extended.Tiled;
using MonoGame.Extended.Tiled.Renderers;

namespace Gamelab.Level;

/// <summary>
/// Handles drawing the level and actor collision with the level.
/// </summary>
public class LevelHandler(LevelData level)
{
    private readonly LevelData Data = level;
    private readonly TiledMapRenderer Renderer = new(GamelabGame.Instance.GraphicsDevice, level.Map);
    private List<RectangleF> CollisionData;

    public void LoadActors()
    {
        foreach (var obj in Data.Map.GetLayer<TiledMapObjectLayer>("actors").Objects)
        {
            int actorID = int.Parse(obj.Properties["ActorID"].Value);
            var spawnData = ActorSpawnList.Data[actorID];
            ActorBase actor = (ActorBase)Activator.CreateInstance(spawnData.ActorType);
            actor.Pos = obj.Position + spawnData.CenterOffset;
            GameState.Instance.ActorManager.actors.Add(actor);
        }
    }

    public int GetWidth() => Data.Map.Width * Data.Map.TileWidth;
    public int GetHeight() => Data.Map.Height * Data.Map.TileHeight;

    public void Draw()
    {
        Renderer.Draw(GameState.Instance.Camera.GetViewMatrix());
    }

    public void DebugDrawCollision()
    {
        foreach (var rect in GetCollision())
        {
            ActorGraphics.Instance.SpriteBatch.DrawRectangle(rect, Color.Red);
        }
    }

    public List<RectangleF> GetCollision(bool rebuild = false)
    {
        if (rebuild || CollisionData == null)
        {
            CollisionData = ComputeCollision();
        }

        return CollisionData;
    }

    RectangleF? GetTileCollision(TiledMapTile tile)
    {
        if (tile.IsBlank)
        {
            return null;
        }

        // TODO: maybe do some caching here?
        TiledMapTileset tileset = Data.Map.GetTilesetByTileGlobalIdentifier(tile.GlobalIdentifier);
        Debug.Assert(tileset != null);
        int firstGid = Data.Map.GetTilesetFirstGlobalIdentifier(tileset);
        int localId = tile.GlobalIdentifier - firstGid;
        var tilesetTile = tileset.Tiles.Find(x => x.LocalTileIdentifier == localId);
        foreach (var obj in tilesetTile.Objects)
        {
            if (obj is TiledMapRectangleObject rect)
            {
                return new(rect.Position, rect.Size);
            }
        }
        return null;
    }

    private List<RectangleF> ComputeCollision()
    {
        List<RectangleF> res = [];
        var layer = Data.Map.GetLayer<TiledMapTileLayer>("main");
        foreach (TiledMapTile tile in layer.Tiles)
        {
            if (GetTileCollision(tile) is RectangleF coll)
            {
                coll.Offset(tile.X * layer.TileWidth, tile.Y * layer.TileHeight);
                res.Add(coll);
            }
        }

        return res;
    }
}
