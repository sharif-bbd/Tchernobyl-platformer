using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;

namespace Gamelab.Level;

public class Level
{
    public List<RectangleF> Platforms { get; }

    public Level(List<RectangleF> platforms)
    {
        Platforms = platforms;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        foreach (Rectangle p in Platforms)
        {
            spriteBatch.FillRectangle(p, Color.Blue);
        }
    }
}
