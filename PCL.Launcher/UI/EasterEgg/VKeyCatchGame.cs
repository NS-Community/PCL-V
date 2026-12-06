using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Threading;
using PCL.Core.App.Localization;

namespace PCL.UI.EasterEgg;

/// <summary>关于页隐藏小游戏：15 秒内尽可能多地接住乱跑的 V。</summary>
public static class VKeyCatchGame
{
    public static void Show()
    {
        var score = 0;
        var remaining = 15;
        var random = new Random();

        var info = new TextBlock
        {
            FontSize = 14d,
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Avalonia.Thickness(0, 12, 0, 6),
            Text = Lang.Text("Setup.About.EasterEgg.Game.Hint", remaining)
        };
        var canvas = new Canvas
        {
            Width = 420d,
            Height = 230d,
            HorizontalAlignment = HorizontalAlignment.Center
        };
        var target = new Button
        {
            Content = "V",
            Width = 56d,
            Height = 56d,
            FontSize = 28d,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top
        };
        canvas.Children.Add(target);

        void MoveTarget()
        {
            Canvas.SetLeft(target, random.Next(0, 360));
            Canvas.SetTop(target, random.Next(0, 170));
        }

        target.Click += (_, _) =>
        {
            if (remaining <= 0) return;
            score++;
            info.Text = Lang.Text("Setup.About.EasterEgg.Game.Hint", remaining);
            MoveTarget();
        };

        var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        timer.Tick += (_, _) =>
        {
            remaining--;
            if (remaining <= 0)
            {
                timer.Stop();
                target.IsVisible = false;
                info.Text = Lang.Text("Setup.About.EasterEgg.Game.Result", score);
                return;
            }
            info.Text = Lang.Text("Setup.About.EasterEgg.Game.Hint", remaining);
            MoveTarget();
        };

        var root = new StackPanel
        {
            Orientation = Orientation.Vertical,
            HorizontalAlignment = HorizontalAlignment.Center
        };
        root.Children.Add(info);
        root.Children.Add(canvas);

        var window = new Window
        {
            Title = Lang.Text("Setup.About.EasterEgg.Game.Title"),
            Width = 470d,
            Height = 320d,
            CanResize = false,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            Content = root
        };
        window.Closed += (_, _) => timer.Stop();
        window.Show();
        MoveTarget();
        timer.Start();
    }
}
