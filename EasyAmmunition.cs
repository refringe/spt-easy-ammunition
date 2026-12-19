using EasyAmmunition.Models;
using EasyAmmunition.Services;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Services.Items;
using SPTarkov.Server.Web;

namespace EasyAmmunition;

public record ModMetadata : IModMetadata, IModBlazorMetadata
{
    public string ModGuid { get; init; } = "com.refringe.easyammunition";
    public string Name { get; init; } = "EasyAmmunition";
    public string Author { get; init; } = "Refringe";
    public List<string>? Contributors { get; init; }
    public SemanticVersioning.Version Version { get; init; } = new("2.1.0");
    public SemanticVersioning.Range SptVersion { get; init; } = new("~4.1.0");
    public bool HasPrepatcher { get; init; }

    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
    public string? Url { get; init; } = "https://github.com/refringe/spt-easy-ammunition";
    public string License { get; init; } = "MIT";

    public string? WWWRootUrl { get; init; }
    public string? HomePage { get; init; } = "/easy-ammunition";
    public string? HomePageDescription { get; init; } = "Configure ammunition background colours.";
}

[Injectable(InjectionType.Singleton, TypePriority = OnLoadOrder.SaveCallbacks - 1)]
public class EasyAmmunitionPlugin(
    ISptLogger<EasyAmmunitionPlugin> logger,
    TemplateTable templateTable,
    ItemBaseClassService itemBaseClassService,
    ConfigService configService,
    HttpServerHelper httpServerHelper
) : IOnLoad
{
    private readonly Dictionary<MongoId, string?> _originalColours = [];

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        ApplyConfig();

        var backendUrl = httpServerHelper.GetBackendUrl().Replace("://0.0.0.0", "://127.0.0.1");
        logger.Info($"[EasyAmmunition] Web config: {backendUrl}/easy-ammunition");

        return Task.CompletedTask;
    }

    /// <summary>Restores the original ammunition colours, then applies the current in-memory config.</summary>
    public void ApplyConfig()
    {
        RestoreOriginalColours();

        var config = configService.Config;
        if (!config.General.Enabled)
        {
            logger.Warning("[EasyAmmunition] Mod is disabled in the configuration file.");
            return;
        }

        foreach (var (id, item) in templateTable.Items)
        {
            if (item.Properties?.PenetrationPower is not { } penetration)
            {
                continue;
            }

            if (!itemBaseClassService.ItemHasBaseClass(id, BaseClasses.AMMO))
            {
                continue;
            }

            if (item.Properties.AmmoType is not ("bullet" or "buckshot"))
            {
                continue;
            }

            if (item.Name?.StartsWith("shrapnel") == true)
            {
                continue;
            }

            var colour = ResolveBackgroundColour(penetration, config.Penetration);
            if (colour is null)
            {
                continue;
            }

            _originalColours[id] = item.Properties.BackgroundColor;
            item.Properties.BackgroundColor = colour;

            if (config.General.Debug)
            {
                logger.Info($"[EasyAmmunition] Ammo {item.Name} (pen {penetration}) -> {colour}");
            }
        }

        logger.Success(
            $"[EasyAmmunition] Adjusted the background colour of {_originalColours.Count} types of ammunition."
        );
    }

    private void RestoreOriginalColours()
    {
        foreach (var (id, colour) in _originalColours)
        {
            if (templateTable.Items.TryGetValue(id, out var item) && item.Properties is not null)
            {
                item.Properties.BackgroundColor = colour;
            }
        }

        _originalColours.Clear();
    }

    private static string? ResolveBackgroundColour(int penetration, List<PenetrationConfig> configs)
    {
        foreach (var config in configs)
        {
            if (penetration >= config.Range.Min && penetration <= config.Range.Max)
            {
                return InterpolateColour(penetration, config);
            }
        }

        return null;
    }

    private static string InterpolateColour(int penetration, PenetrationConfig config)
    {
        var range = config.Range.Max - config.Range.Min;
        var amt = range == 0 ? 0.0 : (double)(penetration - config.Range.Min) / range;

        var startRgb = HexToRgb(config.Colour.High);
        var endRgb = HexToRgb(config.Colour.Low);

        var r = (int)Math.Round((1 - amt) * startRgb.R + amt * endRgb.R);
        var g = (int)Math.Round((1 - amt) * startRgb.G + amt * endRgb.G);
        var b = (int)Math.Round((1 - amt) * startRgb.B + amt * endRgb.B);

        return $"#{r:X2}{g:X2}{b:X2}";
    }

    private static (int R, int G, int B) HexToRgb(string hex)
    {
        var h = hex.TrimStart('#');
        if (h.Length == 3)
        {
            h = $"{h[0]}{h[0]}{h[1]}{h[1]}{h[2]}{h[2]}";
        }

        return (Convert.ToInt32(h[..2], 16), Convert.ToInt32(h[2..4], 16), Convert.ToInt32(h[4..6], 16));
    }
}
