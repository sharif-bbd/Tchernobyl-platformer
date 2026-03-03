using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;

namespace Gamelab.Level;

public class Level
{
    private readonly GamelabGame game;

    public const int TileSize = 16;
    public const int WidthInTiles = 40;   // 640 / 16
    public const int HeightInTiles = 23;  // 360 / 16 (rounded up)
    public List<RectangleF> ImmovableObstacles { get; private set; }
    private readonly bool[,] tiles;
    private Texture2D tileTexture;

    public Level(GamelabGame game)
    {
        this.game = game;
        tiles = new bool[WidthInTiles, HeightInTiles];

        for (int i = 0; i < WidthInTiles; i++)
        {            
            tiles[i, 0] = true;
            tiles[i, HeightInTiles - 1] = true;
        }

        for (int j = 0; j < HeightInTiles; j++)
        {            
            tiles[0, j] = true;
            tiles[WidthInTiles - 1, j] = true;
        }

        for (int k = 1; k < 15; k++)
        {
            tiles[24 + k, HeightInTiles - k] = true;
        }

        for (int x = 6; x < 10; x++)
            tiles[x, 18] = true;

        for (int x = 12; x < 16; x++)
            tiles[x, 14] = true;

        for (int x = 18; x < 22; x++)
            tiles[x, 10] = true;

        for (int x = 24; x < 28; x++)
            tiles[x, 6] = true;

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
        ImmovableObstacles = new List<RectangleF>();
        for (int x = 0; x < WidthInTiles; x++)
        {
            for (int y = 0; y < HeightInTiles; y++)
            {
                if (tiles[x, y])
                {
                    ImmovableObstacles.Add(new RectangleF(x * TileSize, y * TileSize, TileSize, TileSize));
                }
            }
        }
    }
}
