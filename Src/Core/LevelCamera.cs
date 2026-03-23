using System;
using Gamelab.Input;
using Microsoft.Xna.Framework;
using MonoGame.Extended;

namespace Gamelab.Core;

public class LevelCamera(OrthographicCamera camera)
{
    public OrthographicCamera Camera { get; private set; } = camera;
    public bool Shaking { get; set; } = false;
    private readonly Random random = new(42);
    private const float shakeIntensity = 2f;
    private const float screenPadding = 30f;
    private Vector2 position;
    private float lerpSpeed = 0.3f;


    public Matrix GetViewMatrix() => Camera.GetViewMatrix();

    public float GetLeftBorder() => Camera.BoundingRectangle.Left + screenPadding;
    public float GetRightBorder() => Camera.BoundingRectangle.Right - screenPadding;
    public float GetBottomBorder() => Camera.BoundingRectangle.Bottom;
    public float GetTopBorder() => Camera.BoundingRectangle.Top;


    public void Reset()
    {
        Camera.EnableWorldBounds(new Rectangle(0, 0, GameState.Instance.ActiveLevel.GetWidth(), GameState.Instance.ActiveLevel.GetHeight()));
        Camera.Zoom = 1f;
        Camera.Rotation = 0f;
        float default_lerp_speed = 0.3f;
        lerpSpeed = 1;
        Update();
        lerpSpeed = default_lerp_speed;
    }

    public void Update()
    {
        Vector2 pos_alexei = GameState.Instance.Alexei.Pos;
        Vector2 pos_boris = GameState.Instance.Boris.Pos;
        float pos_x = (pos_alexei.X + pos_boris.X) / 2;
        // float pos_y = (pos_alexei.Y + pos_boris.Y) / 2;
        float pos_y = GameState.Instance.ActiveLevel.GetHeight() / 2f;
        Vector2 new_position = new(pos_x, pos_y);

        position = Vector2.Lerp(position, new_position, lerpSpeed);

        if (Shaking)
            position += new Vector2((float)(random.NextDouble() - 0.5) * shakeIntensity, (float)(random.NextDouble() - 0.5) * shakeIntensity);
        // TODO: Try without and with rounding IMO looks garbage with rounding
        // position.Round();
        Camera.LookAt(position);
    }

}