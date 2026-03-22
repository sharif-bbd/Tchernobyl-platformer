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
    GameState gameState = new();

    public override void Initialize()
    {
        base.Initialize();
        actorGraphics = new ActorGraphics(spriteBatch);
        gameState.Camera = new OrthographicCamera(viewportAdapter);
        gameState.CameraPosition = gameState.Camera.Origin;
        gameState.LoadLevel("level01");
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

        // Update camera position
        Vector2 pos_alexei = GameState.Instance.Alexei.Pos;
        Vector2 pos_boris = GameState.Instance.Boris.Pos;
        float pos_x = (pos_alexei.X + pos_boris.X) / 2;
        float pos_y = (pos_alexei.Y + pos_boris.Y) / 2;
        GameState.Instance.CameraPosition = new Vector2(float.Round(pos_x), float.Round(pos_y));

        gameState.ActorManager.Update();
        if (GameState.Instance.died)
        {
            GameState.Instance.ActiveLevel.Reset();
            GameState.Instance.died = false;
        }
    }

    private void ImGuiDebugOptionsTab()
    {
        ImGui.SeparatorText("Level management");
        ImGui.Text("Select a level to load:");
        if (ImGui.BeginCombo("##levelCombo", gameState.ActiveLevel.Name))
        {
            foreach (string levelFile in Directory.GetFiles(Path.Join(Game.contentDir, "Levels"), "level*.xnb"))
            {
                var name = Path.GetFileNameWithoutExtension(levelFile);
                if (ImGui.Selectable(name, gameState.ActiveLevel.Name == name))
                {
                    gameState.LoadLevel(name);
                }
            }
            ImGui.EndCombo();
        }
        ImGui.SeparatorText("Rendering options");
        ImGui.Checkbox("Draw actor collision", ref gameState.DebugOptions.ActorCollisionDraw);
        ImGui.Checkbox("Draw level collision", ref gameState.DebugOptions.LevelCollisionDraw);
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
            ImGui.BeginTabBar("Debug menu");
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

        GraphicsDevice.SamplerStates[0] = SamplerState.PointClamp;

        gameState.Camera.LookAt(gameState.CameraPosition);

        GraphicsDevice.Clear(Color.BurlyWood);
        gameState.ActiveLevel.Draw();

        spriteBatch.Begin(transformMatrix: gameState.Camera.GetViewMatrix());
        if (gameState.DebugOptions.LevelCollisionDraw)
        {
            gameState.ActiveLevel.DebugDrawCollision();
        }
        gameState.ActorManager.Draw();
        spriteBatch.End();

        if (Game.IsDebug)
        {
            ImGui.EndTabBar();
        }
    }
}
