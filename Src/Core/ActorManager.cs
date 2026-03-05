using System.Collections.Generic;

namespace Gamelab.Core;

public class ActorManager
{
    public List<IActor> actors = [];

    public void Update()
    {
        foreach (var actor in actors)
        {
            actor.Update();
        }
    }

    public void Draw()
    {
        foreach (var actor in actors)
        {
            actor.Draw();
        }
    }
}
