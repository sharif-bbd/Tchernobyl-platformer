using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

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

public static class InputStateHistory
{
    private static readonly JsonSerializerOptions JsonOptions = new() { Converters = { new Vector2Converter() } };
    private static readonly List<InputState> History = new(capacity: 60 * 60);
    private static InputState[] ReplayHistory;
    private static ulong ReplayFrame = 0;

    public static void AddCurrentState()
    {
        History.Add(new InputState(InputHandler.InputPlayerA, InputHandler.InputPlayerB));
    }

    public static void ClearHistory() => History.Clear();

    public static void PersistToFile(string name)
    {
        string path = $"./InputHistory/{name}.json";
        InputState[] historyArray = [.. History[..^1]];
        string json = JsonSerializer.Serialize(historyArray, JsonOptions);
        System.Diagnostics.Debug.WriteLine($"Persisting input history with {History.Count} entries to file...");
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllText(path, json);
        ClearHistory();
    }

    public static void LoadFromFile(string name)
    {
        string path = $"./InputHistory/{name}.json";
        if (!File.Exists(path))
        {
            System.Diagnostics.Debug.WriteLine($"Input history file not found: {path}");
            return;
        }
        string json = File.ReadAllText(path);
        ReplayHistory = JsonSerializer.Deserialize<InputState[]>(json, JsonOptions);
        ReplayFrame = 0;
    }

    public static InputState? GetNextReplayState()
    {
        if (ReplayHistory == null || ReplayFrame >= (ulong)ReplayHistory.Length)
            return null;
        return ReplayHistory[ReplayFrame++];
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