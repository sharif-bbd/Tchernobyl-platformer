using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Screens;
using MonoGame.Extended.ViewportAdapters;
using Gamelab.Input;
using Gamelab.ImGuiIntegration;
using Hexa.NET.ImGui;
using System.IO;

namespace Gamelab.Screens;

public abstract class GamelabGameScreen(GamelabGame game) : GameScreen(game)
{
    protected ViewportAdapter viewportAdapter;
    protected SpriteBatch spriteBatch;
    protected Point virtualScreenSize = new(640, 360);
    public ImGuiRenderer ImGuiRenderer { get; private set; }
    public int NumFramesDrawn { get; private set; } // TODO: do we need this?
    public new GamelabGame Game => (GamelabGame)base.Game;

    public override void Initialize()
    {
        base.Initialize();

        // Simplify rendering on different screen sizes by using a virtual resolution, scaling it to fit the actual window size, and applying letterboxing if needed to maintain the aspect ratio
        viewportAdapter = new BoxingViewportAdapter(Game.Window, GraphicsDevice, virtualScreenSize.X, virtualScreenSize.Y);
        viewportAdapter.Reset();

        spriteBatch = new SpriteBatch(GraphicsDevice);
        try
        {
            ImGuiRenderer = new(Game);
            ImGuiIOPtr io = ImGui.GetIO();
            var fontPath = Path.Combine(GamelabGame.Instance.contentDir, "Fonts");
            unsafe { io.Fonts.AddFontFromFileTTF(fontPath + "/SourceCodePro-Regular.ttf", 20); }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to initialize ImGuiRenderer. ImGui will not be available.");
            Console.WriteLine(ex);
            ImGuiRenderer = null;
        }
    }

    public override void Update(GameTime gameTime)
    {
        InputHandler.SampleAndUpdate();
        if (InputHandler.GetFreshAny(InputAction.DebugSwapControls))
            InputHandler.SwapControls();
        if (InputHandler.GetFreshAny(InputAction.DebugInitInputDevices))
            InputHandler.InitInputDevices();
        Update();
    }

    public override void Draw(GameTime gameTime)
    {
        ImGuiRenderer?.BeforeLayout(gameTime);
        NumFramesDrawn++; // TODO: do we need this? (for now needed for cicd)
        Draw();
        ImGuiRenderer?.AfterLayout();
    }

    // actual Update and Draw methods used by screens
    protected abstract void Update();
    protected abstract void Draw();

    public class Factory
    {
        public string name;
        private readonly Func<GamelabGame, GamelabGameScreen> factory;

        public Factory(string name, Func<GamelabGame, GamelabGameScreen> factory)
        {
            this.name = name;
            this.factory = factory;
        }

        public GamelabGameScreen Instantiate(GamelabGame game) => factory(game);

        public override string ToString() => name;
    }

    /// <summary>
    /// Returns a list of factory functions that create instances of all screens in the game.
    /// The instances created by these factories will be tested in the CICD pipeline.
    /// If you have parameterized screens or have to exclude unused screens, modify this logic.
    /// </summary>
    /// <returns></returns>
    public static IEnumerable<Factory> GetScreenFactories()
    {
        var screenTypes = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => a.GetTypes())
            .Where(t => t.IsSubclassOf(typeof(GamelabGameScreen)) && !t.IsAbstract)
            .ToList();

        return screenTypes.Select(t => new Factory(t.Name, game =>
        {
            return (GamelabGameScreen)Activator.CreateInstance(t, game);
        }));
    }
}