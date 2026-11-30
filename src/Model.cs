using System.Text.Json;

namespace Syntra;

public class Look
{
    public string Name { get; set; } = "Custom";
    public string Note { get; set; } = "";
    public double Saturation { get; set; } = 100;   // 0..300, software
    public double Vibrance { get; set; } = 50;      // 0..100, 50 = normal. Above 50 uses NVIDIA driver if present
    public double Brightness { get; set; } = 100;   // 50..150
    public double Contrast { get; set; } = 100;     // 50..150
    public double Gamma { get; set; } = 1.0;        // 0.5..2.0
    public double Temperature { get; set; } = 0;    // -100..100 (warm +)
    public double Highlights { get; set; } = 0;     // -100..100
    public double Shadows { get; set; } = 0;        // -100..100
    public double Blacks { get; set; } = 0;         // -100..100
    public double Whites { get; set; } = 0;         // -100..100

    public Look Clone() => (Look)MemberwiseClone();
    public bool IsNeutral() =>
        Saturation == 100 && Vibrance == 50 && Brightness == 100 && Contrast == 100 && Gamma == 1.0 &&
        Temperature == 0 && Highlights == 0 && Shadows == 0 && Blacks == 0 && Whites == 0;

    public static List<Look> BuiltIn() => new()
    {
        new() { Name = "Default", Note = "Untouched colours." },
        new() { Name = "Crisp", Note = "A touch brighter, still natural.", Saturation = 160, Vibrance = 70, Temperature = -13, Brightness = 104 },
        new() { Name = "Punch", Note = "Bold colour for most games.", Saturation = 221, Vibrance = 80 },
        new() { Name = "Evergreen", Note = "Foliage pops so players stand out.", Saturation = 230, Vibrance = 75, Contrast = 106 },
        new() { Name = "Dune", Note = "Less glare on sandy maps.", Saturation = 225, Temperature = -20, Highlights = -20 },
        new() { Name = "Frost", Note = "Calms bright white maps.", Saturation = 215, Highlights = -35, Whites = -15, Temperature = -10 },
        new() { Name = "Midnight", Note = "Slightly brighter shadows.", Saturation = 180, Vibrance = 80, Shadows = 30, Gamma = 1.15 },
        new() { Name = "Ranked", Note = "Cool tones, extra contrast.", Saturation = 200, Vibrance = 85, Contrast = 112, Temperature = -15 },
        new() { Name = "Ember", Note = "Warmer and softer.", Saturation = 120, Temperature = 40 },
        new() { Name = "Holo Glow", Note = "Maximum colour for sights.", Saturation = 300, Vibrance = 100, Temperature = -60 },
        new() { Name = "Raider", Note = "Tuned for survival PvP.", Saturation = 242, Vibrance = 75, Temperature = -32 },
        new() { Name = "Mono", Note = "Black and white.", Saturation = 0, Vibrance = 50 },
    };
}

public class CrosshairSettings
{
    public bool On { get; set; }
    public string Style { get; set; } = "Cross";
    public int Size { get; set; } = 10;
    public int Thickness { get; set; } = 2;
    public int Gap { get; set; } = 3;
    public int Argb { get; set; } = unchecked((int)0xFF00FF66);
    public bool Outline { get; set; } = true;
    public bool CenterDot { get; set; }
    public int OutlineArgb { get; set; } = unchecked((int)0xFF000000);
    public int OutlineWidth { get; set; } = 1;
    public double Scale { get; set; } = 1.0;   // 0.01× – 50×, applies to every crosshair
    public const double MinScale = 0.01, MaxScale = 50;

    public CrosshairSettings Copy() => (CrosshairSettings)MemberwiseClone();

    // Ready-made crosshairs. Drawn by Syntra, so they have no background — only the lines and their outline.
    public static List<(string Name, CrosshairSettings S)> Presets() => new()
    {
        ("Street PvP", new() { Style = "Cross", Size = 4, Thickness = 2, Gap = 0, Argb = unchecked((int)0xFFFFFFFF), Outline = true, OutlineArgb = unchecked((int)0xFF000000), OutlineWidth = 2 }),
        ("Black + white edge", new() { Style = "Cross", Size = 4, Thickness = 2, Gap = 0, Argb = unchecked((int)0xFF000000), Outline = true, OutlineArgb = unchecked((int)0xFFFFFFFF), OutlineWidth = 2 }),
        ("Classic green", new() { Style = "Cross", Size = 10, Thickness = 2, Gap = 3, Argb = unchecked((int)0xFF00FF66), Outline = true, OutlineWidth = 1 }),
        ("Small dot", new() { Style = "Dot", Size = 4, Thickness = 2, Gap = 0, Argb = unchecked((int)0xFFFF3B3B), Outline = true, OutlineWidth = 1 }),
        ("Cyan T", new() { Style = "T", Size = 8, Thickness = 2, Gap = 3, Argb = unchecked((int)0xFF00FFFF), Outline = true, OutlineWidth = 1 }),
        ("Circle", new() { Style = "Circle", Size = 9, Thickness = 2, Gap = 0, Argb = unchecked((int)0xFFFFFFFF), Outline = true, OutlineWidth = 1, CenterDot = true }),
    };

    public void CopyFrom(CrosshairSettings o)
    {
        Style = o.Style; Size = o.Size; Thickness = o.Thickness; Gap = o.Gap; Argb = o.Argb;
        Outline = o.Outline; CenterDot = o.CenterDot; OutlineArgb = o.OutlineArgb; OutlineWidth = o.OutlineWidth;
    }
}

public class AppSettings
{
    public Look Current { get; set; } = new();
    public List<Look> Saved { get; set; } = new();
    public Dictionary<string, Look> GameProfiles { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public bool Enabled { get; set; } = true;
    public double LowBlue { get; set; } = 0;
    public CrosshairSettings Crosshair { get; set; } = new();
    public bool HueOn { get; set; }
    public double HueDegrees { get; set; } = 0;
    public double HueSat { get; set; } = 100;
    public string HueTarget { get; set; } = "";       // "" = whole screen, else a program name
    public ThemePreset? AppTheme { get; set; }
    public string BackgroundPath { get; set; } = "";
    public int BackgroundDim { get; set; } = 45;
    public int WindowOpacity { get; set; } = 100;
    public bool AutoUpdate { get; set; } = true;
    public bool TermsAccepted { get; set; }
    public bool RemoteOn { get; set; }
    public bool DiscordOn { get; set; } = true;
    public ThemePreset? PreXmasTheme { get; set; }  // your own theme, given back after Christmas
    public int XmasThemeYear { get; set; }          // the year we last switched you to the Christmas theme

    public static string Dir => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Syntra");
    static string FilePath => Path.Combine(Dir, "settings.json");
    static readonly JsonSerializerOptions Opts = new() { WriteIndented = true };

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                var s = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath), Opts);
                if (s != null)
                {
                    s.GameProfiles = new(s.GameProfiles, StringComparer.OrdinalIgnoreCase);
                    return s;
                }
            }
        }
        catch { }
        return new AppSettings();
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Dir);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(this, Opts));
        }
        catch { }
    }

    public static string ToJson(object o) => JsonSerializer.Serialize(o, Opts);
    public static T? FromJson<T>(string s) => JsonSerializer.Deserialize<T>(s, Opts);
}
