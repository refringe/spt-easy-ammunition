using System.Text.Json;
using System.Text.RegularExpressions;

namespace EasyAmmunition.Models;

public partial class ModConfig
{
    public GeneralSettings General { get; set; } = new();
    public List<PenetrationConfig> Penetration { get; set; } = CreateDefaultPenetration();

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        WriteIndented = true,
        IndentSize = 4,
    };

    [GeneratedRegex("^#([0-9a-fA-F]{3}|[0-9a-fA-F]{6})$")]
    private static partial Regex HexColourRegex();

    public static ModConfig FromJson(string json)
    {
        return JsonSerializer.Deserialize<ModConfig>(json, JsonOptions) ?? CreateDefault();
    }

    public string ToJson()
    {
        return JsonSerializer.Serialize(this, JsonOptions);
    }

    public static ModConfig CreateDefault()
    {
        return new ModConfig();
    }

    /// <summary>Returns a description of every penetration tier value that cannot be used.</summary>
    public List<string> Validate()
    {
        var errors = new List<string>();

        foreach (var (tier, index) in Penetration.Select((tier, index) => (tier, index)))
        {
            var label = $"Tier {index + 1}";

            if (tier.Range.Min > tier.Range.Max)
            {
                errors.Add($"{label} minimum must not be greater than its maximum");
            }

            if (!HexColourRegex().IsMatch(tier.Colour.High) || !HexColourRegex().IsMatch(tier.Colour.Low))
            {
                errors.Add($"{label} colours must be hex values such as #336699");
            }
        }

        return errors;
    }

    private static List<PenetrationConfig> CreateDefaultPenetration()
    {
        return
        [
            CreateTier(60, 999, "#993333", "#660000"),
            CreateTier(50, 59, "#CCCC66", "#666600"),
            CreateTier(40, 49, "#9966CC", "#330066"),
            CreateTier(30, 39, "#336699", "#003366"),
            CreateTier(20, 29, "#336633", "#003300"),
            CreateTier(0, 19, "#666666", "#000000"),
        ];
    }

    private static PenetrationConfig CreateTier(int min, int max, string high, string low)
    {
        return new PenetrationConfig
        {
            Range = new PenetrationRange { Min = min, Max = max },
            Colour = new ColourShade { High = high, Low = low },
        };
    }
}

public class GeneralSettings
{
    public bool Enabled { get; set; } = true;
    public bool Debug { get; set; }
}

public class PenetrationConfig
{
    public PenetrationRange Range { get; set; } = new();
    public ColourShade Colour { get; set; } = new();
}

public class PenetrationRange
{
    public int Min { get; set; }
    public int Max { get; set; }
}

public class ColourShade
{
    public string High { get; set; } = "#666666";
    public string Low { get; set; } = "#000000";
}
