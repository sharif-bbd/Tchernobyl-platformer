using System;
using System.Collections.Generic;
using System.Diagnostics;
using Gamelab.Actors;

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

    public static ActorBase GetActor(string actorClassName)
    {
        Type type = Type.GetType($"Gamelab.Actors.{actorClassName}");
        Debug.Assert(type != null, $"Actor class \"{actorClassName}\" not found.");
        return (ActorBase)Activator.CreateInstance(type);
    }
}
