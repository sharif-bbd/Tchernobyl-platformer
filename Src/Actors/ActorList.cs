using System;
using System.Collections.Generic;
using System.Numerics;

namespace Gamelab.Actors;

public static class ActorSpawnList
{
    public struct SpawnData
    {
        public Type ActorType;
        public Vector2 CenterOffset;
    }

    // This should be kept up-to-date with the values in Chernobyl.tiled-project.
    public static readonly List<SpawnData> Data =
    [
        new SpawnData { ActorType = typeof(LevelActor), CenterOffset = new(0, 0) },
        new SpawnData { ActorType = typeof(PlayerAlexei), CenterOffset = new(0, -16) },
        new SpawnData { ActorType = typeof(PlayerBoris), CenterOffset = new(0, -20) }
    ];
}
