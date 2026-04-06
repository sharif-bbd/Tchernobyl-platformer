using System;
using System.Collections.Generic;
using Gamelab.Actors;
using Gamelab.Utils.State;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SkinnedModel;

namespace Gamelab.CharacterRenderer;

public class CharacterRenderer : IDisposable
{
    public const int TextureSize = 64;

    private readonly GraphicsDevice graphicsDevice;
    private readonly Model model;
    private readonly AnimationPlayer animPlayer;
    //private readonly RenderTarget2D renderTarget;
    private readonly Matrix view;
    private readonly Matrix projection;

    private float facingDirection = 1f;
    private string currentClipName;

    private static readonly Dictionary<IStateImpl, string> ClipNames = new()
    {
        { PlayerBase.StateIdle,              "idle"           },
        { PlayerBase.StateWalk,              "walk"           },
        { PlayerBase.StateJump,              "jump"           },
        { PlayerBase.StateFall,              "fall"           },
        { PlayerAlexei.StateAim,             "aim"            },
        { PlayerAlexei.StateGrapple,         "grapple"        },
        { PlayerBoris.StateClimb,            "climb"          },
        { PlayerBoris.StateShovel,           "shovel"         },
        { PlayerBoris.StateShovelHop,        "shovel_hop"     },
        { PlayerBoris.StateShovelHopJump,    "shovel_hop_jump"},
    };

    //public Texture2D Texture => renderTarget;

    public CharacterRenderer(string contentPath)
    {
        graphicsDevice = GamelabGame.Instance.GraphicsDevice;
        model = GamelabGame.Instance.Content.Load<Model>(contentPath);

        SkinningData skinningData = model.Tag as SkinningData
            ?? throw new InvalidOperationException($"Model '{contentPath}' has no skinning data. Was it processed with SkinnedModelProcessor?");

        animPlayer = new AnimationPlayer(skinningData);

        Texture2D palette = GamelabGame.Instance.Content.Load<Texture2D>("Models/1024 palette");
        foreach (ModelMesh mesh in model.Meshes)
        {
            foreach (SkinnedEffect effect in mesh.Effects)
            {
                effect.EnableDefaultLighting();
                effect.Texture = palette;
            }
        }

        // Start an initial clip so the player is never in an uninitialized state
        foreach (var kvp in skinningData.AnimationClips)
        {
            animPlayer.StartClip(kvp.Value);
            currentClipName = kvp.Key;
            break;
        }

        /*renderTarget = new RenderTarget2D(
            graphicsDevice,
            TextureSize,
            TextureSize,
            false,
            SurfaceFormat.Color,
            DepthFormat.Depth24);*/

        // Compute camera from the merged bounding sphere of all meshes
        BoundingSphere totalBounds = model.Meshes[0].BoundingSphere;
        for (int i = 1; i < model.Meshes.Count; i++)
            totalBounds = BoundingSphere.CreateMerged(totalBounds, model.Meshes[i].BoundingSphere);

        Vector3 center = totalBounds.Center;
        center += new Vector3(0, 140f, 0);  // model should be centered by its own
        float radius = totalBounds.Radius;
        float viewHeight = radius * 2.2f;
        float depth = radius * 4f;

        projection = Matrix.CreateOrthographic(viewHeight, viewHeight, 0.1f, depth * 2f);
        view = Matrix.CreateLookAt(
            new Vector3(center.X, center.Y, center.Z + depth),
            center,
            Vector3.Up);
    }

    public void Update(IStateImpl state, Vector2 velocity)
    {
        string clipName = ClipNames.TryGetValue(state, out var name) ? name : "idle";

        if (clipName != currentClipName)
        {
            SkinningData skinningData = (SkinningData)model.Tag;
            if (skinningData.AnimationClips.TryGetValue(clipName, out var clip))
            {
                animPlayer.StartClip(clip);
                currentClipName = clipName;
            }
        }

        animPlayer.Update(TimeSpan.FromSeconds(1.0 / 60.0), true, Matrix.Identity);

        facingDirection = 0;
        if (velocity.X > 0) facingDirection = MathHelper.PiOver4;
        if (velocity.X < 0) facingDirection = -MathHelper.PiOver4;
    }

    public void Draw()
    {
        //graphicsDevice.SetRenderTarget(renderTarget);
        graphicsDevice.Clear(ClearOptions.Target | ClearOptions.DepthBuffer, Color.Transparent, 1f, 0);

        graphicsDevice.DepthStencilState = DepthStencilState.Default;
        graphicsDevice.BlendState = BlendState.AlphaBlend;
        graphicsDevice.RasterizerState = RasterizerState.CullNone;

        Matrix world = Matrix.CreateRotationY(facingDirection);

        Matrix[] skinTransforms = animPlayer.GetSkinTransforms();

        foreach (ModelMesh mesh in model.Meshes)
        {
            foreach (SkinnedEffect effect in mesh.Effects)
            {
                effect.SetBoneTransforms(skinTransforms);
                effect.World = world;
                effect.View = view;
                effect.Projection = projection;
            }
            mesh.Draw();
        }

        graphicsDevice.SetRenderTarget(null);
    }

    public void Dispose()
    {
        //renderTarget?.Dispose();
        // model is managed by ContentManager, do not dispose
    }
}
