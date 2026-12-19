using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media;
using Avalonia.Threading;
using Mihwar.Model;
using Mihwar.Services;
using Mihwar.UI;

namespace Mihwar;

public sealed class App : Application
{
    public override void Initialize() { }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var state = WheelState.Sample();
            var theme = ThemeRegistry.ById(Settings.Load());
            state.ThemeName = theme.Name;

            var apps = Platform.LoadApps();
            if (apps.Count > 0) state.Apps = apps;
            state.Windows = Platform.LoadWindows();

            var window = new WheelWindow(state, theme);
            desktop.MainWindow = window;
            desktop.ShutdownMode = ShutdownMode.OnExplicitShutdown;

            var controller = new WheelController(window, state);
            controller.Attach();
            window.Hide();
            if (Program.Demo || Program.ShotPath != null)
                Dispatcher.UIThread.Post(() => controller.Open(), DispatcherPriority.Background);

            if (Program.ShotPath != null)
            {
                var shotTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
                shotTimer.Tick += (_, _) =>
                {
                    shotTimer.Stop();
                    try
                    {
                        var size = new PixelSize((int)window.Bounds.Width, (int)window.Bounds.Height);
                        var rtb = new Avalonia.Media.Imaging.RenderTargetBitmap(size, new Vector(96, 96));
                        rtb.Render(window);
                        rtb.Save(Program.ShotPath!);
                        Console.WriteLine("shot saved: " + Program.ShotPath);
                    }
                    catch (Exception ex) { Console.WriteLine("shot failed: " + ex.Message); }
                    Environment.Exit(0);
                };
                shotTimer.Start();
            }
        }

        base.OnFrameworkInitializationCompleted();
    }
}

/// <summary>Borderless, transparent, always-on-top stage that holds the wheel.</summary>
public sealed class WheelWindow : Window
{
    public WheelView View { get; }

    public WheelWindow(WheelState state, IWheelTheme theme)
    {
        Width = 1600;
        Height = 1000;
        SystemDecorations = SystemDecorations.None;
        TransparencyLevelHint = new[] { WindowTransparencyLevel.Transparent };
        Background = Brushes.Transparent;
        Topmost = true;
        CanResize = false;
        ShowInTaskbar = false;
        WindowStartupLocation = WindowStartupLocation.Manual;
        View = new WheelView(state, theme);
        Content = View;
    }
}

public sealed class WheelController
{
    readonly WheelWindow _window;
    readonly WheelView _view;
    readonly WheelState _state;
    readonly ChordListener _chord = new();
    readonly HotkeyListener _hotkey = new();
    readonly DispatcherTimer _release;
    bool _open;
    DateTime _openedAt;

    public WheelController(WheelWindow window, WheelState state)
    {
        _window = window;
        _view = window.View;
        _state = state;
        _release = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(60) };
        _release.Tick += (_, _) => CheckRelease();
    }

    public void Attach()
    {
        _view.AppChosen += app => { Platform.Launch(app); Close(); };
        _view.WindowChosen += w => { Platform.FocusWindow(w.Handle); Close(); };
        _view.Dismissed += Close;
        _view.VolumeStep += d => { for (int i = 0; i < 3; i++) Platform.VolumeStep(d > 0); };
        _view.ThemeChanged += Settings.Save;

        _chord.Start(Open);
        _hotkey.Start(0x0002 | 0x0001, 0x20 /* Ctrl+Alt+Space */, Open);
    }

    public void Open()
    {
        if (_open) return;
        var screen = _window.Screens.Primary ?? _window.Screens.All.FirstOrDefault();
        if (screen != null)
        {
            double scale = screen.Scaling <= 0 ? 1 : screen.Scaling;
            double w = Math.Min(1600, screen.WorkingArea.Width / scale);
            double h = Math.Min(1000, screen.WorkingArea.Height / scale);
            _window.Width = w;
            _window.Height = h;
            _state.Size = new Size(w, h);

            Platform.POINT pt = default;
            if (OperatingSystem.IsWindows()) Platform.GetCursorPos(out pt);
            double cx = w * 0.695, cy = h * 0.515;
            int x = (int)Math.Round(pt.X - cx * scale);
            int y = (int)Math.Round(pt.Y - cy * scale);
            int minX = screen.WorkingArea.X, minY = screen.WorkingArea.Y;
            int maxX = screen.WorkingArea.Right - (int)(w * scale);
            int maxY = screen.WorkingArea.Bottom - (int)(h * scale);
            x = Math.Clamp(x, minX, Math.Max(minX, maxX));
            y = Math.Clamp(y, minY, Math.Max(minY, maxY));
            _window.Position = new PixelPoint(x, y);
        }

        _state.Windows = Platform.LoadWindows();
        _state.HoverActive = false;
        _window.Show();
        _window.Activate();
        _view.Start();
        _open = true;
        _openedAt = DateTime.UtcNow;
        _release.Start();
    }

    void CheckRelease()
    {
        if (!_open) return;
        if ((DateTime.UtcNow - _openedAt).TotalMilliseconds < 250) return;
        if (!OperatingSystem.IsWindows()) return;
        bool ctrl = (Platform.GetAsyncKeyState(0x11) & 0x8000) != 0;
        bool alt = (Platform.GetAsyncKeyState(0x12) & 0x8000) != 0;
        if (ctrl && alt) return;
        // the chord was released: commit the highlighted app, or close
        if (_state.HoverActive && _state.Hover >= 0 && _state.Hover < _state.Apps.Count)
            Platform.Launch(_state.Apps[_state.Hover]);
        Close();
    }

    void Close()
    {
        if (!_open) return;
        _release.Stop();
        _view.Stop();
        _window.Hide();
        _open = false;
    }
}
