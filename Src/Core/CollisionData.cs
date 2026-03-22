using System.Collections.Generic;

namespace Gamelab.Core;

public readonly struct CollisionData(CollisionSensor foot, CollisionSensor wallL, CollisionSensor wallR, CollisionSensor head)
{
    public readonly CollisionSensor Foot = foot;
    public readonly CollisionSensor WallL = wallL;
    public readonly CollisionSensor WallR = wallR;
    public readonly CollisionSensor Head = head;

    public readonly IEnumerable<CollisionSensor> Sensors = [foot, wallL, wallR, head];
}
