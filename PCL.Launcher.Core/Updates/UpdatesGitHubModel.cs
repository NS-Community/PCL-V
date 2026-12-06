using System.Text.Json.Nodes;
using PCL.Core.App;
using PCL.Core.App.Localization;
using PCL.Core.IO;
using PCL.Core.IO.Net.Http;
using PCL.Core.Utils;
using PCL.Core.Utils.OS;
using PCL.Network;
using PCL.Network.Loaders;

namespace PCL;

/// <summary>
///     使用 PCL V 自己的 GitHub Releases 作为云更新源与更新公告源。
///     版本号取自 Release 标签，更新说明取自 Release 正文，安装包取自 Release 附件。
/// </summary>
public class UpdatesGitHubModel : IUpdateSource
{
    private const string ReleasesApiUrl =
        "https://api.github.com/repos/NS-Community/PCL-V/releases?per_page=10";

    private const string ReleasesPageUrl = "https://github.com/NS-Community/PCL-V/releases";

    private JsonArray? _releases;

    public string SourceName { get; set; } = "GitHub";

    public bool IsAvailable()
    {
        return true;
    }

    private static readonly object _refreshLock = new();

    public bool RefreshCache(bool force = false)
    {
        var cacheFile = Path.Combine(LauncherPaths.Temp, "Cache", "Update", "github-releases.json");
        lock (_refreshLock)
        {
            try
            {
                var info = new FileInfo(cacheFile);
                if (!force && info.Exists && (DateTime.Now - info.LastWriteTime).TotalHours < 1)
                {
                    var cached = Files.ReadAllTextOrEmpty(cacheFile);
                    if (!string.IsNullOrWhiteSpace(cached))
                    {
                        _releases = LauncherCommon.GetJson(cached) as JsonArray;
                        if (_releases is not null) return true;
                    }
                }
            }
            catch (Exception ex)
            {
                LauncherCommon.Log(ex, "[Update] 读取 GitHub 更新缓存失败");
            }

            try
            {
                using var response = HttpRequest.Create(ReleasesApiUrl).SendAsync().GetAwaiter().GetResult();
                var content = response.AsString();
                var parsed = LauncherCommon.GetJson(content) as JsonArray ?? [];
                if (parsed.Count == 0)
                    throw new Exception("GitHub Releases 返回空列表");
                _releases = parsed;
                try
                {
                    Files.WriteAllText(cacheFile, content);
                }
                catch (Exception ex)
                {
                    // 缓存文件被占用不影响本次使用，绝不能因此清空内存里的版本列表。
                    LauncherCommon.Log(ex, "[Update] 写入 GitHub 更新缓存失败，继续使用本次拉取的数据");
                }
                return true;
            }
            catch (Exception ex)
            {
                LauncherCommon.Log(ex, "[Update] 获取 GitHub Releases 失败");
                // 已有可用数据时保留，避免「再次检查」把版本列表抹成空。
                return _releases is { Count: > 0 };
            }
        }
    }

    public VersionDataModel GetLatestVersion(UpdateSourceChannel channel, UpdateArch arch)
    {
        var release = GetLatestRelease(channel == UpdateSourceChannel.Beta);
        if (release is null)
            // 仓库还没有发布版本时，视为已是最新，避免启动时反复弹出获取失败提示。
            return new VersionDataModel
            {
                Source = SourceName,
                VersionName = LauncherCommon.VersionBaseName,
                VersionCode = LauncherCommon.VersionCode,
                Sha256 = "",
                Changelog = ""
            };
        var asset = GetAsset(release, arch);
        return new VersionDataModel
        {
            Source = SourceName,
            VersionName = NormalizeVersion(release["tag_name"]?.ToString() ?? ""),
            VersionCode = 0,
            Sha256 = GetSha256(asset),
            SigstoreUrl = (asset["browser_download_url"]?.ToString() ?? "") + ".sigstore.json",
            Changelog = release["body"]?.ToString() ?? ""
        };
    }

    public bool IsLatest(
        UpdateSourceChannel channel,
        UpdateArch arch,
        SemVer currentVersion,
        int currentVersionCode)
    {
        return currentVersion >= SemVer.Parse(GetLatestVersion(channel, arch).VersionName);
    }

    public VersionAnnouncementDataModel GetAnnouncementList()
    {
        if (_releases is null || _releases.Count == 0) RefreshCache();
        var result = new VersionAnnouncementDataModel();
        foreach (var node in _releases!.Take(3))
        {
            if (node is not JsonObject release) continue;
            var tag = release["tag_name"]?.ToString();
            if (string.IsNullOrWhiteSpace(tag)) continue;
            var title = release["name"]?.ToString();
            if (string.IsNullOrWhiteSpace(title)) title = tag;
            var detail = release["body"]?.ToString() ?? "";
            var url = release["html_url"]?.ToString() ?? ReleasesPageUrl;
            result.Content.Add(new VersionAnnouncementContentModel
            {
                Id = "github-" + tag,
                Title = title,
                Detail = string.IsNullOrWhiteSpace(detail) ? url : detail + "\n\n" + url,
                Date = release["published_at"]?.ToString() ?? "",
                Btn1 = new AnnouncementBtnInfoModel
                {
                    Text = "GitHub",
                    Command = "OpenUrl",
                    CommandParameter = url
                }
            });
        }

        return result;
    }

    public List<Loading.LoaderBase> GetDownloadLoader(
        UpdateSourceChannel channel,
        UpdateArch arch,
        string output)
    {
        return
        [
            new Loading.LoaderTask<int, List<DownloadFile>>(
                Lang.Text("Update.Task.GetDownloadInfo"),
                load =>
                {
                    var release = GetLatestRelease(channel == UpdateSourceChannel.Beta)
                                  ?? throw new Exception("GitHub 上没有找到可用的发布版本");
                    var asset = GetAsset(release, arch);
                    var url = asset["browser_download_url"]?.ToString();
                    if (string.IsNullOrWhiteSpace(url))
                        throw new Exception("GitHub 发布附件没有下载地址");
                    load.output = [new DownloadFile([url], output)];
                }),
            new LoaderDownload(Lang.Text("Update.Task.DownloadUpdateFile"), [])
            {
                DisplayNameFactory = () => Lang.Text("Update.Task.DownloadUpdateFile")
            }
        ];
    }

    private JsonObject? GetLatestRelease(bool beta)
    {
        if (_releases is null || _releases.Count == 0) RefreshCache();
        foreach (var node in _releases!)
        {
            if (node is not JsonObject release) continue;
            if ((bool?)release["draft"] ?? false) continue;
            if (((bool?)release["prerelease"] ?? false) != beta) continue;
            if (string.IsNullOrWhiteSpace(release["tag_name"]?.ToString())) continue;
            return release;
        }

        return null;
    }

    private static JsonObject GetAsset(JsonObject release, UpdateArch arch)
    {
        if (release["assets"] is not JsonArray assets)
            throw new Exception("GitHub 发布没有附加可下载文件");
        var candidates = assets.OfType<JsonObject>().ToList();

        var archName = arch == UpdateArch.Arm64
            ? "arm64"
            : SystemInfo.Is32BitSystem ? "x86" : "x64";
        var platform = OperatingSystem.IsWindows() ? "win"
            : OperatingSystem.IsMacOS() ? "macos"
            : OperatingSystem.IsLinux() ? "linux"
            : "";

        // 优先精确匹配「平台-架构」，兼容 PCLV_Release_x64.exe 这类官方命名。
        var asset = candidates.FirstOrDefault(x =>
            (x["name"]?.ToString() ?? "").Contains($"{platform}-{archName}",
                StringComparison.OrdinalIgnoreCase));
        asset ??= candidates.FirstOrDefault(x =>
            (x["name"]?.ToString() ?? "").Contains(archName, StringComparison.OrdinalIgnoreCase));

        // 找不到精确匹配时退回任意 exe，兼容只发单平台安装包的 Release。
        asset ??= candidates.FirstOrDefault(x =>
            (x["name"]?.ToString() ?? "").EndsWith(".exe", StringComparison.OrdinalIgnoreCase));
        return asset ?? throw new Exception("GitHub 发布没有匹配当前平台的可下载文件");
    }

    private static string GetSha256(JsonObject asset)
    {
        var digest = asset["digest"]?.ToString() ?? "";
        return digest.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase)
            ? digest[7..]
            : "";
    }

    private static string NormalizeVersion(string tag)
    {
        var value = tag.Trim();
        if (value.StartsWith('v') || value.StartsWith('V')) value = value[1..];
        var plus = value.IndexOf('+');
        if (plus >= 0) value = value[..plus];
        return value;
    }
}
