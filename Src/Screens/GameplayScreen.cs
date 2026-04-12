using Gamelab.Core;
using Gamelab.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;
using Hexa.NET.ImGui;
using System.IO;
using System;

namespace Gamelab.Screens;

public class GameplayScreen(GamelabGame game) : GamelabGameScreen(game)
{
    ActorGraphics actorGraphics;

    public override void Initialize()
    {
        base.Initialize();
        var _ = new GameState(GamelabGame.Instance.Content);
        actorGraphics = new ActorGraphics(spriteBatch);
        GameState.Instance.LevelCam = new LevelCamera(new OrthographicCamera(viewportAdapter));
        GameState.Instance.LoadLevel("level02");
    }

    protected override void Update()
    {
        if (InputHandler.GetFreshAny(InputAction.Pause) || (!Game.IsDebug && !Game.IsActive))
        {
            Game.screenManager.ShowScreen(new PausedScreen(Game));
        }

        if (InputHandler.GetFreshA(InputAction.DebugReset) || InputHandler.GetFreshB(InputAction.DebugReset))
        {
            Initialize();
        }

        GameState.Instance.LevelCam.Update();

        GameState.Instance.ActorManager.Update();
        if (GameState.Instance.died)
        {
            GameState.Instance.ActiveLevel.Reset();
            GameState.Instance.died = false;
        }

        GameState.Instance.ActiveLevel.Update();
    }

    private void ImGuiDebugOptionsTab()
    {
        ImGui.SeparatorText("Level management");
        ImGui.Text("Select a level to load:");
        if (ImGui.BeginCombo("##levelCombo", GameState.Instance.ActiveLevel.Name))
        {
            foreach (string levelFile in Directory.GetFiles(Path.Join(Game.contentDir, "Levels"), "level*.xnb"))
            {
                var name = Path.GetFileNameWithoutExtension(levelFile);
                if (ImGui.Selectable(name, GameState.Instance.ActiveLevel.Name == name))
                {
                    GameState.Instance.LoadLevel(name);
                }
            }
            ImGui.EndCombo();
        }
        ImGui.SeparatorText("Rendering options");
        ImGui.Checkbox("Draw actor collision", ref GameState.Instance.DebugOptions.ActorCollisionDraw);
        ImGui.Checkbox("Draw level collision", ref GameState.Instance.DebugOptions.LevelCollisionDraw);
    }

    private void ImGuiReplaysTab()
    {
        ImGui.SeparatorText("Record replay");
        if (!InputHandler.IsRecording && ImGui.Button("Start new recording"))
        {
            Initialize();
            InputHandler.BeginInputRecording();
        }
        if (InputHandler.IsRecording && ImGui.Button("Stop recording"))
        {
            InputHandler.SaveInputRecording(Path.Join("./InputHistory", DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".json"));
        }
        ImGui.SeparatorText("Saved replays");
        if (!Directory.Exists("./InputHistory"))
        {
            ImGui.Text("No replays available.");
            return;
        }
        ImGui.Separator();
        foreach (string replayPath in Directory.GetFiles("./InputHistory", "*.json"))
        {
            ImGui.PushID(replayPath);
            ImGui.AlignTextToFramePadding();
            ImGui.Text(Path.GetFileNameWithoutExtension(replayPath));
            ImGui.SameLine();
            if (InputHandler.ReplayFile.ReplayFilePath == replayPath)
            {
                if (ImGui.SmallButton("Stop"))
                {
                    InputHandler.StopInputReplay();
                }
                string text = $"Playing... ({InputHandler.ReplayFile.CurrentFrame}/{InputHandler.ReplayFile.Count})";
                ImGui.SameLine();
                ImGui.SetCursorPosX(ImGui.GetCursorPosX() + ImGui.GetContentRegionAvail().X - ImGui.CalcTextSize(text).X);
                ImGui.TextDisabled(text);
            }
            else if (ImGui.SmallButton("Play"))
            {
                InputHandler.StartInputReplay(replayPath);
                Initialize();
            }
            ImGui.PopID();
        }
        ImGui.Separator();
    }

    protected override void Draw()
    {
        if (Game.IsDebug)
        {
            ImGui.Begin("Debug Menu");
            ImGui.BeginTabBar("##Debug Tab Bar");
            if (ImGui.BeginTabItem("Debug options"))
            {
                ImGuiDebugOptionsTab();
                ImGui.EndTabItem();
            }
            if (ImGui.BeginTabItem("Replays"))
            {
                ImGuiReplaysTab();
                ImGui.EndTabItem();
            }
        }

        // prerender 3d models to textures
        GameState.Instance.Alexei?.Renderer.Draw();
        GameState.Instance.Boris?.Renderer.Draw();

        GraphicsDevice.Clear(Color.BurlyWood);
        GameState.Instance.ActiveLevel.Draw();

        spriteBatch.Begin(transformMatrix: GameState.Instance.LevelCam.GetViewMatrix(), samplerState: SamplerState.PointClamp);
        if (GameState.Instance.DebugOptions.LevelCollisionDraw)
        {
            GameState.Instance.ActiveLevel.DebugDrawCollision();
        }
        GameState.Instance.ActorManager.Draw();
        spriteBatch.End();

        if (Game.IsDebug)
        {
            ImGui.EndTabBar();
            ImGui.End();
        }
    }
}
