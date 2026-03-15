using Microsoft.Xna.Framework.Graphics;

namespace Gamelab.Core;

public class ActorGraphics
{
    public ActorGraphics(SpriteBatch spriteBatch)
    {
        Instance = this;
        SpriteBatch = spriteBatch;
    }

    public SpriteBatch SpriteBatch { get; }

    public static ActorGraphics Instance { get; private set; }
}
