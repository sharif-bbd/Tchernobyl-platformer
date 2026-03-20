using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using static Gamelab.Input.InputAction;

namespace Gamelab.Input;

public readonly struct InputState
{
    public ControllerState InputPlayerA { get; }
    public ControllerState InputPlayerB { get; }

    [JsonConstructor]
    public InputState(ControllerState inputPlayerA, ControllerState inputPlayerB)
    {
        InputPlayerA = inputPlayerA;
        InputPlayerB = inputPlayerB;
    }
}

public class InputStateHistory
{
    private static readonly JsonSerializerOptions JsonOptions = new() { Converters = { new Vector2Converter(), new ControllerStateConverter() } };
    public readonly string ReplayFilePath = "";
    private readonly List<InputState> History = [];
    public int Count => History.Count;
    public int CurrentFrame { get; private set; } = 0;

    public InputStateHistory() { }

    public InputStateHistory(string path)
    {
        if (!File.Exists(path))
        {
            System.Diagnostics.Debug.WriteLine($"Input history file not found: {path}");
            return;
        }
        ReplayFilePath = path;
        string json = File.ReadAllText(path);
        History = [.. JsonSerializer.Deserialize<InputState[]>(json, JsonOptions)];
    }

    public void AddCurrentState()
    {
        History.Add(new InputState(InputHandler.InputPlayerA, InputHandler.InputPlayerB));
    }

    public void SaveToFile(string path)
    {
        // Clear out debug actions from the persisted input history to avoid unintended consequences when replaying (e.g. swapping controls or resetting input devices in the middle of a replay)
        foreach (var state in History)
        {
            foreach (var action in new InputAction[] { Pause, MenuUp, MenuDown, MenuSelect, DebugSwapControls, DebugInitInputDevices })
            {
                ((int[])state.InputPlayerA.Actions)[(int)action] = 0;
                ((int[])state.InputPlayerB.Actions)[(int)action] = 0;
            }
        }
        string json = JsonSerializer.Serialize(History, JsonOptions);
        System.Diagnostics.Debug.WriteLine($"Writing input history with {History.Count} entries to file...");
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllText(path, json);
    }

    public InputState? Sample()
    {
        if (History == null || CurrentFrame >= History.Count)
            return null;
        return History[CurrentFrame++];
    }
}

// Serializer for Microsoft.Xna.Framework.Vector2 data type
public class Vector2Converter : JsonConverter<Vector2>
{
    public override Vector2 Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        float x = root.GetProperty("X").GetSingle();
        float y = root.GetProperty("Y").GetSingle();
        return new Vector2(x, y);
    }

    public override void Write(Utf8JsonWriter writer, Vector2 value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(writer, new { value.X, value.Y });
    }
}

// Serializer for ControllerState record type (needed due to the private setter of the Actions property)
public class ControllerStateConverter : JsonConverter<ControllerState>
{
    public override ControllerState Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        int[] actions = null;
        Vector2 leftStick = default;
        Vector2 rightStick = default;

        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.EndObject)
                break;

            if (reader.TokenType != JsonTokenType.PropertyName)
                continue;

            string propName = reader.GetString();
            reader.Read();

            switch (propName)
            {
                case "Actions":
                    actions = JsonSerializer.Deserialize<int[]>(ref reader, options);
                    break;

                case "LeftStick":
                    leftStick = JsonSerializer.Deserialize<Vector2>(ref reader, options);
                    break;

                case "RightStick":
                    rightStick = JsonSerializer.Deserialize<Vector2>(ref reader, options);
                    break;
            }
        }
        return new ControllerState(actions, leftStick, rightStick);
    }

    public override void Write(Utf8JsonWriter writer, ControllerState value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();

        writer.WritePropertyName("Actions");
        JsonSerializer.Serialize(writer, value.Actions, options);

        writer.WritePropertyName("LeftStick");
        JsonSerializer.Serialize(writer, value.LeftStick, options);

        writer.WritePropertyName("RightStick");
        JsonSerializer.Serialize(writer, value.RightStick, options);

        writer.WriteEndObject();
    }
}