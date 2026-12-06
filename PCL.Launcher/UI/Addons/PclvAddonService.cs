using System.Text.Json;
using System.Text.Json.Serialization;
using PCL.Core.App;
using PCL.Core.Logging;
using PCL.Core.UI.Background;
using PCL.Core.UI.Theme;

namespace PCL.UI.Addons;

/// <summary>
///     轻量插件与主题包：从 PCL\Addons 读取 JSON 清单，应用自定义配色、背景和主页快捷入口。
///     不执行任何外部代码，清单只描述资源与链接。
/// </summary>
public static class PclvAddonService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    public static string AddonsDirectory => Path.Combine(Paths.Data, "Addons");

    public static IReadOnlyList<PclvAddon> LoadAll()
    {
        try
        {
            Directory.CreateDirectory(AddonsDirectory);
            _ = EnsureSampleAsync();
            var result = new List<PclvAddon>();
            foreach (var file in Directory.EnumerateFiles(AddonsDirectory, "*.json"))
            {
                try
                {
                    var manifest = JsonSerializer.Deserialize<PclvAddonManifest>(
                        File.ReadAllText(file), JsonOptions);
                    if (manifest is null || !manifest.Enabled) continue;
                    if (string.IsNullOrWhiteSpace(manifest.Name)) continue;
                    result.Add(new PclvAddon(file, manifest));
                }
                catch (Exception ex)
                {
                    LogWrapper.Warn(ex, "Addons", $"读取插件清单失败：{Path.GetFileName(file)}");
                }
            }
            return result;
        }
        catch (Exception ex)
        {
            LogWrapper.Warn(ex, "Addons", "扫描插件目录失败");
            return [];
        }
    }

    public static void Apply(PclvAddon addon)
    {
        var theme = addon.Manifest.Theme;
        if (theme is null)
            throw new InvalidOperationException("这个插件没有可应用的主题。");

        if (theme.Light is not null)
            Config.Preference.Theme.LightCustom = theme.Light.ToCustom();
        if (theme.Dark is not null)
            Config.Preference.Theme.DarkCustom = theme.Dark.ToCustom();
        ThemeService.CurrentTheme = ColorTheme.Custom;

        if (!string.IsNullOrWhiteSpace(theme.Background))
        {
            var source = Path.GetFullPath(
                Path.Combine(Path.GetDirectoryName(addon.FilePath) ?? AddonsDirectory,
                    theme.Background));
            if (File.Exists(source))
            {
                var pictures = Path.Combine(Paths.Data, "Pictures");
                Directory.CreateDirectory(pictures);
                var target = Path.Combine(pictures, "pclv-theme" + Path.GetExtension(source));
                File.Copy(source, target, true);
                _ = BackgroundHost.RequestRefreshAsync();
            }
        }
    }

    private static async Task EnsureSampleAsync()
    {
        var sample = Path.Combine(AddonsDirectory, "pclv-sample-theme.json");
        if (File.Exists(sample)) return;
        try
        {
            var json = JsonSerializer.Serialize(new PclvAddonManifest
            {
                Name = "PCL V 紫罗兰",
                Enabled = true,
                Theme = new PclvAddonTheme
                {
                    Light = new PclvAddonColor { Hue = 275, ChromaScale = -0.12d, HueSpread = 12 },
                    Dark = new PclvAddonColor { Hue = 275, ChromaScale = -0.18d, HueSpread = 12 }
                },
                Links =
                [
                    new PclvAddonLink
                    {
                        Title = "PCL V Releases",
                        Url = "https://github.com/NS-Community/PCL-V/releases"
                    }
                ]
            }, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(sample, json);
        }
        catch (Exception ex)
        {
            LogWrapper.Debug(ex, "Addons", "创建示例主题失败");
        }
    }
}

public sealed record PclvAddon(string FilePath, PclvAddonManifest Manifest);

public sealed class PclvAddonManifest
{
    [JsonPropertyName("name")] public string Name { get; set; } = string.Empty;
    [JsonPropertyName("enabled")] public bool Enabled { get; set; } = true;
    [JsonPropertyName("theme")] public PclvAddonTheme? Theme { get; set; }
    [JsonPropertyName("links")] public List<PclvAddonLink> Links { get; set; } = [];
}

public sealed class PclvAddonTheme
{
    [JsonPropertyName("light")] public PclvAddonColor? Light { get; set; }
    [JsonPropertyName("dark")] public PclvAddonColor? Dark { get; set; }
    [JsonPropertyName("background")] public string? Background { get; set; }
}

public sealed class PclvAddonColor
{
    [JsonPropertyName("hue")] public int Hue { get; set; } = 180;
    [JsonPropertyName("chromaScale")] public double ChromaScale { get; set; } = -0.2d;
    [JsonPropertyName("lightnessBias")] public double LightnessBias { get; set; }
    [JsonPropertyName("hueSpread")] public int HueSpread { get; set; }

    public ThemeCustomColor ToCustom() => new()
    {
        Hue = Hue,
        ChromaScale = ChromaScale,
        LightnessBias = LightnessBias,
        HueSpread = HueSpread
    };
}

public sealed class PclvAddonLink
{
    [JsonPropertyName("title")] public string Title { get; set; } = string.Empty;
    [JsonPropertyName("url")] public string Url { get; set; } = string.Empty;
}
