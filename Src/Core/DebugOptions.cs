namespace Gamelab.Core;

public struct DebugOptions()
{
    public bool ActorCollisionDraw = GamelabGame.Instance.IsDebug;
    public bool LevelCollisionDraw = GamelabGame.Instance.IsDebug;
}
