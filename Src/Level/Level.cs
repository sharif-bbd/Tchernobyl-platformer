using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;

namespace Gamelab.Level;

public class Level
{
    public const int TileSize = 16;
    public const int WidthInTiles = 40;   // 640 / 16
    public const int HeightInTiles = 23;  // 360 / 16 (rounded up)

    public List<RectangleF> Platforms { get; private set; }

    private readonly GamelabGame game;
    private readonly bool[,] tiles;
    private Texture2D tileTexture;

    public Level(GamelabGame game)
    {
        this.game = game;
        tiles = new bool[WidthInTiles, HeightInTiles];

        // Ground floor
        for (int x = 3; x < 37; x++)
            tiles[x, 20] = true;

        // Platforms
        for (int x = 6; x < 10; x++)
            tiles[x, 16] = true;

        for (int x = 12; x < 16; x++)
            tiles[x, 13] = true;

        for (int x = 18; x < 22; x++)
            tiles[x, 10] = true;

        for (int x = 24; x < 28; x++)
            tiles[x, 7] = true;

        tileTexture = game.Content.Load<Texture2D>("Textures/tile");
        RebuildCollision();
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        for (int x = 0; x < WidthInTiles; x++)
        {
            for (int y = 0; y < HeightInTiles; y++)
            {
                if (tiles[x, y])
                {
                    spriteBatch.Draw(tileTexture, new Vector2(x * TileSize, y * TileSize), Color.White);
                }
            }
        }
    }

    private void RebuildCollision()
    {
        // TODO: use crazy algoritz to build the optimal combined collsision boxes
        Platforms = new List<RectangleF>();
        for (int x = 0; x < WidthInTiles; x++)
        {
            for (int y = 0; y < HeightInTiles; y++)
            {
                if (tiles[x, y])
                {
                    Platforms.Add(new RectangleF(x * TileSize, y * TileSize, TileSize, TileSize));
                }
            }
        }
    }
}
