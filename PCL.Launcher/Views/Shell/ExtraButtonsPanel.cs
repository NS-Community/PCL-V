using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Threading;
using PCL.Core.App;
using PCL.Core.App.Localization;
using PCL.Core.App.Media;
using PCL.Core.Logging;
using PCL.Core.Minecraft.Profile;
using PCL.Core.Minecraft.Profile.Models;
using PCL.Core.Minecraft.Watcher;
using PCL.Navigation;
using PCL.Network;
using PCL.UI;
using PCL.UI.Addons;
using PCL.UI.Controls;

namespace PCL.Views.Shell;

/// <summary>
/// 主窗口右下角的快捷按钮组：更新重启、返回顶部、任务管理、愚人节、关闭游戏、游戏日志、背景音乐。 每个按钮通过
/// <see cref="MyExtraButton.showCheck" /> 按实时状态显隐，状态在页面切换与定时轮询时刷新。
/// </summary>
public sealed class ExtraButtonsPanel : StackPanel
{
    private static readonly TimeSpan StateRefreshInterval = TimeSpan.FromSeconds(1d);

    private readonly MyExtraButton _account;
    private readonly MyExtraButton _addons;
    private readonly MyExtraButton _april;
    private readonly MyExtraButton _backToTop;
    private readonly MyExtraButton _download;
    private readonly MyExtraButton _log;
    private readonly MyExtraButton _memory;
    private readonly MyExtraButton _music;
    private readonly MyExtraButton _shutdown;
    private readonly DispatcherTimer _stateTimer;

    private readonly MyExtraButton _updateRestart;
    private ScrollViewer? _hookedScroll;
    private DateTime _lastMemoryOptimize;
    private object?[]? _updateRestartTooltipArgs;

    private string? _updateRestartTooltipKey;

    public ExtraButtonsPanel()
    {
        Current = this;
        Orientation = Orientation.Vertical;
        Spacing = 0d;
        HorizontalAlignment = HorizontalAlignment.Right;
        VerticalAlignment = VerticalAlignment.Bottom;
        Margin = new Thickness(15d);

        _updateRestart = CreateButton(
            "lucide/refresh-cw",
            "Main.Extra.UpdateRestart.ToolTip",
            UpdateRestart);
        _account = CreateButton(
            "lucide/user-round",
            "Main.Extra.AccountSwitch.ToolTip",
            SwitchAccount);
        _addons = CreateButton(
            "lucide/puzzle",
            "Main.Extra.Addons.ToolTip",
            ApplyAddon);
        _backToTop = CreateButton(
            "lucide/arrow-up-to-line",
            "Main.Extra.BackToTop.ToolTip",
            BackToTop);
        _download = CreateButton(
            "lucide/download",
            "Main.Extra.TaskManager.ToolTip",
            ShowTaskManager);
        _april = CreateButton("lucide/flag", "Main.Extra.GiveUp.ToolTip", AprilGiveUp);
        _shutdown = CreateButton(
            "lucide/power",
            "Main.Extra.ShutdownMinecraft.ToolTip",
            ShutdownMinecraft);
        _log = CreateButton("lucide/scroll-text", "Main.Extra.GameLog.ToolTip", ShowGameLog);
        _memory = CreateButton(
            "lucide/gauge",
            "Main.Extra.MemoryOptimize.ToolTip",
            OptimizeMemory);
        _music = CreateButton(string.Empty, string.Empty, ToggleMusic);
        _music.CanRightClick = true;
        _music.RightClick += (_, _) => MusicNextAction?.Invoke();

        _updateRestart.showCheck = () => UpdateManager.isUpdateWaitingRestart;
        _account.showCheck = () => ProfileService.Profiles.Count(
            p => p.ProfileType == ProfileType.Microsoft) > 1;
        _addons.showCheck = () => PclvAddonService.LoadAll().Count > 0;
        _backToTop.showCheck = CanScrollToTop;
        _download.showCheck = () => NetFacade.HasDownloadingTask()
            && PageRouter.Current.Page != PageIds.TaskManager;
        _april.showCheck = () => Basics.IsAprilFool
            && !IsAprilGiveup
            && PageRouter.Current.Page == PageIds.Launch;
        _shutdown.showCheck = () => GameWatcherService.HasLiveSessions;
        _log.showCheck = ShowLogButton;
        _memory.showCheck = () => true;
        _music.showCheck = () => MusicStateProvider?.Invoke() is { Visible: true }
            && MediaService.Current?.IsAvailable == true;

        _stateTimer = new DispatcherTimer
        {
            Interval = StateRefreshInterval
        };
        _stateTimer.Tick += (_, _) => RefreshAllStates();
        Loaded += (_, _) =>
        {
            RefreshAllStates();
            _stateTimer.Start();
        };
    }

    public static ExtraButtonsPanel? Current { get; private set; }

    public static bool IsAprilGiveup { get; private set; }

    public static Func<MusicButtonState?>? MusicStateProvider { get; set; }

    public static Action? MusicToggleAction { get; set; }

    public static Action? MusicNextAction { get; set; }

    public static Func<bool>? GameLogProvider { get; set; }

    public static Action? AprilGiveupResetAction { get; set; }

    private static MyScrollViewer? CurrentScroll =>
        (PageRouter.CurrentPage as MyPageRight)?.PanScroll;

    public void RefreshDownloadButton()
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            Dispatcher.UIThread.Post(RefreshDownloadButton);
            return;
        }

        _download.ShowRefresh();
        _download.Progress = Math.Clamp(Loading.loaderTaskbarProgress, 0d, 1d);
    }

    public void ShowUpdateRestartButton(string tooltipKey, params object?[] args)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            Dispatcher.UIThread.Post(() => ShowUpdateRestartButton(tooltipKey, args));
            return;
        }

        _updateRestartTooltipKey = tooltipKey;
        _updateRestartTooltipArgs = args;
        _updateRestart.Show = true;
        ApplyUpdateRestartTooltip();
    }

    public void RefreshShutdownButton()
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            Dispatcher.UIThread.Post(RefreshShutdownButton);
            return;
        }

        _shutdown.ShowRefresh();
    }

    /// <summary>刷新右下角“游戏日志”快捷按钮的显示状态，供日志页进出时调用。</summary>
    public void RefreshGameLogButton()
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            Dispatcher.UIThread.Post(RefreshGameLogButton);
            return;
        }

        _log.ShowRefresh();
    }

    public void RefreshAllStates()
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            Dispatcher.UIThread.Post(RefreshAllStates);
            return;
        }

        try
        {
            UpdateScrollHook();
            _updateRestart.ShowRefresh();
            RefreshUpdateRestartTooltip();
            _account.ShowRefresh();
            _addons.ShowRefresh();
            _backToTop.ShowRefresh();
            _download.ShowRefresh();
            _april.ShowRefresh();
            _shutdown.ShowRefresh();
            _log.ShowRefresh();
            _memory.ShowRefresh();
            _music.ShowRefresh();
            RefreshMusicAppearance();
        }
        catch (Exception ex)
        {
            LogWrapper.Warn("UI", $"刷新快捷按钮失败：{ex.Message}");
        }
    }

    public void UpdateButtonProgress(double progress)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            Dispatcher.UIThread.Post(() => UpdateButtonProgress(progress));
            return;
        }

        _download.Progress = Math.Clamp(progress, 0d, 1d);
    }

    public void RefreshBackButton()
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            Dispatcher.UIThread.Post(RefreshBackButton);
            return;
        }

        _backToTop.ShowRefresh();
    }

    private MyExtraButton CreateButton(string icon, string tipKey, Action action)
    {
        var button = new MyExtraButton
        {
            SvgIcon = icon,
            Show = false
        };
        if (!string.IsNullOrEmpty(tipKey)) button.SetLocalizedValue(ToolTip.TipProperty, tipKey);
        button.Click += (_, _) => action();
        Children.Add(button);
        return button;
    }

    private void RefreshUpdateRestartTooltip()
    {
        if (_updateRestartTooltipKey is not null)
        {
            ApplyUpdateRestartTooltip();
            return;
        }

        _updateRestart.SetLocalizedValue(
            ToolTip.TipProperty,
            "Main.Extra.UpdateRestart.ToolTip");
    }

    private void ApplyUpdateRestartTooltip()
    {
        if (_updateRestartTooltipKey is null) return;

        var key = _updateRestartTooltipKey;
        var args = _updateRestartTooltipArgs ?? [];
        LocalizedText.Bind(
            _updateRestart,
            ToolTip.TipProperty,
            () => Lang.Text(key, args));
    }

    private void RefreshMusicAppearance()
    {
        var state = MusicStateProvider?.Invoke();
        if (state is null) return;

        _music.SvgIcon = state.Value.Playing ? "lucide/music" : "lucide/play";
        _music.LogoScale = state.Value.Playing ? 1d : 0.8d;
        if (!string.IsNullOrEmpty(state.Value.TipText))
            ToolTip.SetTip(_music, state.Value.TipText);
    }

    private void UpdateScrollHook()
    {
        var scroll = CurrentScroll;
        if (ReferenceEquals(scroll, _hookedScroll)) return;
        if (_hookedScroll is not null) _hookedScroll.ScrollChanged -= OnScrollChanged;
        _hookedScroll = scroll;
        if (_hookedScroll is not null) _hookedScroll.ScrollChanged += OnScrollChanged;
    }

    private void OnScrollChanged(object? sender, ScrollChangedEventArgs e)
    {
        _backToTop.ShowRefresh();
    }

    private static bool ShowLogButton()
    {
        if (GameLogProvider is null) return false;
        if (PageRouter.Current.Page == PageIds.GameLog) return false;
        return GameLogProvider?.Invoke() ?? GameWatcherService.Sessions.Count > 0;
    }

    private static bool CanScrollToTop()
    {
        var scroll = CurrentScroll;
        if (scroll is not { IsVisible: true }) return false;
        var windowHeight = (TopLevel.GetTopLevel(Current) as Window)?.Bounds.Height ?? 500d;
        return scroll.Offset.Y > windowHeight + (Current?._backToTop.Show == true ? 0d : 700d);
    }

    private static void BackToTop()
    {
        var scroll = CurrentScroll;
        if (scroll is null)
        {
            LogWrapper.Warn("UI", "无法返回顶部：当前页面没有可滚动区域");
            return;
        }

        scroll.PerformVerticalOffsetDelta(-scroll.Offset.Y);
    }

    private static void ShowTaskManager()
    {
        PageRouter.Navigate(PageIds.TaskManager);
    }

    private static void ShowGameLog()
    {
        PageRouter.Navigate(PageIds.GameLog);
    }

    private static async void SwitchAccount()
    {
        var profiles = ProfileService.Profiles
            .Where(p => p.ProfileType == ProfileType.Microsoft)
            .ToList();
        if (profiles.Count <= 1) return;

        var options = profiles
            .Select(p => string.IsNullOrWhiteSpace(p.UserName) ? p.Uuid : p.UserName)
            .ToList();
        var index = await LaunchUi.ShowSelectAsync(Lang.Text("Main.Extra.AccountSwitch.Title"), options);
        if (index is not { } selected || selected < 0 || selected >= profiles.Count) return;

        try
        {
            ProfileService.Select(profiles[selected]);
            UiInteraction.Hint(
                Lang.Text("Main.Extra.AccountSwitch.Success", options[selected]),
                NotificationType.Success);
        }
        catch (Exception ex)
        {
            LogWrapper.Error(ex, "UI", "切换正版账号失败");
        }
    }

    private static void UpdateRestart()
    {
        UpdateManager.UpdateRestart(true);
    }

    private static void AprilGiveUp()
    {
        if (!Basics.IsAprilFool || IsAprilGiveup) return;
        IsAprilGiveup = true;
        UiInteraction.Hint("=D", NotificationType.Success);
        try
        {
            AprilGiveupResetAction?.Invoke();
        }
        catch (Exception ex)
        {
            LogWrapper.Warn("UI", $"愚人节状态复位失败：{ex.Message}");
        }

        Current?.RefreshAllStates();
    }

    private static void ShutdownMinecraft()
    {
        try
        {
            GameWatcherService.KillAll();
            GameLaunch.mcLaunchLoaderReal?.Abort();
            UiInteraction.Hint(
                Lang.Text("Main.ShutdownMinecraft.Success"),
                NotificationType.Success);
        }
        catch (Exception ex)
        {
            LogWrapper.Error(ex, "UI", "强制关闭所有 Minecraft 失败");
        }
    }

    private static async void ApplyAddon()
    {
        var addons = PclvAddonService.LoadAll();
        if (addons.Count == 0)
        {
            UiInteraction.Hint(Lang.Text("Main.Extra.Addons.None"), NotificationType.Info);
            return;
        }

        var index = await LaunchUi.ShowSelectAsync(
            Lang.Text("Main.Extra.Addons.Title"),
            addons.Select(a => a.Manifest.Name).ToList());
        if (index is not { } selected || selected < 0 || selected >= addons.Count) return;

        try
        {
            PclvAddonService.Apply(addons[selected]);
            UiInteraction.Hint(
                Lang.Text("Main.Extra.Addons.Applied", addons[selected].Manifest.Name),
                NotificationType.Success);
        }
        catch (Exception ex)
        {
            LogWrapper.Warn(ex, "UI", "应用插件主题失败");
            UiInteraction.Hint(
                Lang.Text("Main.Extra.Addons.Failed"),
                NotificationType.Error);
        }
    }

    private void OptimizeMemory()
    {
        if (DateTime.Now - _lastMemoryOptimize < TimeSpan.FromSeconds(10)) return;
        _lastMemoryOptimize = DateTime.Now;

        try
        {
            var before = GC.GetTotalMemory(false);
            GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true, compacting: true);
            GC.WaitForPendingFinalizers();
            GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true, compacting: true);
            var after = GC.GetTotalMemory(false);
            var released = Math.Max(0, (before - after) / 1024d / 1024d);
            UiInteraction.Hint(
                Lang.Text("Main.Extra.MemoryOptimize.Success", Math.Round(released, 1)),
                NotificationType.Success);
        }
        catch (Exception ex)
        {
            LogWrapper.Warn("UI", $"内存优化失败：{ex.Message}");
        }
    }

    private static void ToggleMusic()
    {
        MusicToggleAction?.Invoke();
    }

    /// <summary>音乐按钮的展示状态。</summary>
    public readonly record struct MusicButtonState(
        bool Visible,
        bool Playing,
        string? TipText);
}