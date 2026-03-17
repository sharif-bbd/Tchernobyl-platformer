using System.Collections.Generic;
using System.IO;
using FontStashSharp;

namespace Gamelab.Utils;

public enum FontWeight
{
    ExtraLight,
    Light,
    Regular,
    Medium,
    SemiBold,
    Bold,
    ExtraBold,
    Black,
}

public static class FontManager
{
    private static FontSystemSettings Settings = new()
    {
        FontResolutionFactor = 2,
        KernelWidth = 2,
        KernelHeight = 2,
    };

    private static Dictionary<(FontWeight, bool), FontSystem> fontSystems = [];
    private static Dictionary<(FontWeight, bool, float), SpriteFontBase> cache = [];

    public static void Init(string fontDir)
    {
        Register(FontWeight.ExtraLight, false, Path.Combine(fontDir, "SourceCodePro-ExtraLight.ttf"));
        Register(FontWeight.ExtraLight, true, Path.Combine(fontDir, "SourceCodePro-ExtraLightItalic.ttf"));
        Register(FontWeight.Light, false, Path.Combine(fontDir, "SourceCodePro-Light.ttf"));
        Register(FontWeight.Light, true, Path.Combine(fontDir, "SourceCodePro-LightItalic.ttf"));
        Register(FontWeight.Regular, false, Path.Combine(fontDir, "SourceCodePro-Regular.ttf"));
        Register(FontWeight.Regular, true, Path.Combine(fontDir, "SourceCodePro-Italic.ttf"));
        Register(FontWeight.Medium, false, Path.Combine(fontDir, "SourceCodePro-Medium.ttf"));
        Register(FontWeight.Medium, true, Path.Combine(fontDir, "SourceCodePro-MediumItalic.ttf"));
        Register(FontWeight.SemiBold, false, Path.Combine(fontDir, "SourceCodePro-SemiBold.ttf"));
        Register(FontWeight.SemiBold, true, Path.Combine(fontDir, "SourceCodePro-SemiBoldItalic.ttf"));
        Register(FontWeight.Bold, false, Path.Combine(fontDir, "SourceCodePro-Bold.ttf"));
        Register(FontWeight.Bold, true, Path.Combine(fontDir, "SourceCodePro-BoldItalic.ttf"));
        Register(FontWeight.ExtraBold, false, Path.Combine(fontDir, "SourceCodePro-ExtraBold.ttf"));
        Register(FontWeight.ExtraBold, true, Path.Combine(fontDir, "SourceCodePro-ExtraBoldItalic.ttf"));
        Register(FontWeight.Black, false, Path.Combine(fontDir, "SourceCodePro-Black.ttf"));
        Register(FontWeight.Black, true, Path.Combine(fontDir, "SourceCodePro-BlackItalic.ttf"));
    }

    private static void Register(FontWeight weight, bool italic, string path)
    {
        var system = new FontSystem(Settings);
        system.AddFont(File.ReadAllBytes(path));
        fontSystems[(weight, italic)] = system;
    }

    public static SpriteFontBase Get(float size, FontWeight weight = FontWeight.Regular, bool italic = false)
    {
        var key = (weight, italic, size);
        if (!cache.TryGetValue(key, out var font))
        {
            font = fontSystems[(weight, italic)].GetFont(size);
            cache[key] = font;
        }
        return font;
    }
}
