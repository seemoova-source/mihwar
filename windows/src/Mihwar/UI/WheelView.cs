using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using Mihwar.Model;
using Mihwar.Services;

namespace Mihwar.UI;

public sealed class WheelView : Control
{
    public WheelState State { get; }
    public IWheelTheme Skin { get; set; }

    public event Action<AppEntry>? AppChosen;
    public event Action<WindowEntry>? WindowChosen;
    public event Action? Dismissed;
    public event Action<int>? VolumeStep;
    public event Action<string>? ThemeChanged;
    public bool SettingsOpen;

    readonly DispatcherTimer _timer;
    List<AppEntry> _all = new();

    public WheelView(WheelState state, IWheelTheme theme)
    {
        State = state;
        Skin = theme;
        ClipToBounds = true;
        Focusable = true;

        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
        _timer.Tick += (_, _) =>
        {
            State.Time += 0.016;
            InvalidateVisual();
        };
    }

    public void Start()
    {
        _all = State.Apps.ToList();
        State.AllApps = State.Apps.ToList();
        BuildCategories();
        State.Time = 0;
        State.Search = "";
        ShowCategories();
        _timer.Start();
        Focus();
        InvalidateVisual();
    }

    // ---------- categories ----------

    void BuildCategories()
    {
        State.CategoryEntries = _all
            .GroupBy(a => string.IsNullOrEmpty(a.Category) ? "أخرى" : a.Category)
            .OrderByDescending(g => g.Count())
            .Select(g => new AppEntry
            {
                Name = g.Key + " · " + g.Count(),
                IsCategory = true,
                CategoryKey = g.Key,
                Category = g.Key,
                AppCount = g.Count(),
                Glyph = "app"
            })
            .ToList();
    }

    public void ShowCategories()
    {
        State.TurnStart = State.Time;
        State.TurnDir = -1;
        State.Level = 0;
        State.CategoryKey = null;
        State.Source = State.CategoryEntries;
        SetPage(0);
    }

    public void EnterCategory(AppEntry cat)
    {
        State.Level = 1;
        State.CategoryKey = cat.CategoryKey;
        State.Source = _all.Where(a => (string.IsNullOrEmpty(a.Category) ? "أخرى" : a.Category) == cat.CategoryKey).ToList();
        SetPage(0);
    }

    public void Back()
    {
        if (State.Level == 1) ShowCategories();
        else Dismissed?.Invoke();
    }

    public void SetPage(int page)
    {
        State.TurnStart = State.Time;
        State.TurnDir = page >= State.Page ? 1 : -1;
        State.Page = Math.Clamp(page, 0, State.PageCount - 1);
        State.Apps = State.Source.Skip(State.Page * WheelState.PageSize).Take(WheelState.PageSize).ToList();
        State.Hover = State.Apps.Count > 0 ? 0 : -1;
        State.HoverActive = State.Apps.Count > 0;
        InvalidateVisual();
    }

    public void Stop() => _timer.Stop();

    public override void Render(DrawingContext context)
    {
        // no background and no dim: the wheel floats over the desktop/apps behind it
        if (State.ShowChrome) Stage.Back(context, State, Skin.Palette);
        Skin.DrawWheel(context, State);
        DrawLevelChrome(context);
        if (State.ShowChrome) Stage.Front(context, State, Skin.Palette);
        if (SettingsOpen) SettingsPanel.Draw(context, State, Skin.Palette, ThemeIndex());
    }

    double K => State.Size.Width / 1600.0;
    Rect BackRect => new(46 * K, 58 * K, 64 * K, 64 * K);

    void DrawLevelChrome(DrawingContext c)
    {
        var pal = Skin.Palette;
        var title = State.Level == 0 ? "اختار فئة" : (State.CategoryKey ?? "نتيجة البحث");
        var ft = P.Txt(title, 20, new SolidColorBrush(P.Col(pal.GoldSoft)), FontWeight.SemiBold);
        c.DrawText(ft, new Point(State.Center.X - ft.Width / 2, 42 * K));

        if (State.Level == 1)
        {
            var r = BackRect;
            var mid = r.Center;
            c.DrawEllipse(new SolidColorBrush(P.Col(0x66000000)), new Pen(P.CA(pal.Gold, 0.8), 1.6), mid, r.Width / 2, r.Height / 2);
            var pen = new Pen(new SolidColorBrush(P.Col(0xFFF0D49A)), 2.4);
            double rr = r.Width * 0.22;
            c.DrawLine(pen, new Point(mid.X + rr * 0.7, mid.Y - rr), new Point(mid.X - rr * 0.5, mid.Y));
            c.DrawLine(pen, new Point(mid.X - rr * 0.5, mid.Y), new Point(mid.X + rr * 0.7, mid.Y + rr));
        }

        if (State.PageCount > 1)
        {
            double gap = 22 * K;
            double y = State.Center.Y + State.Radius * 1.18;
            double startX = State.Center.X - (State.PageCount - 1) * gap / 2;
            for (int i = 0; i < State.PageCount; i++)
            {
                var brush = new SolidColorBrush(P.Col(i == State.Page ? pal.Gold : 0x55FFFFFF));
                double rad = i == State.Page ? 6 * K : 4 * K;
                c.DrawEllipse(brush, null, new Point(startX + i * gap, y), rad, rad);
            }
            var pt = P.Txt((State.Page + 1) + " / " + State.PageCount, 14, new SolidColorBrush(P.Col(pal.Muted)));
            c.DrawText(pt, new Point(State.Center.X - pt.Width / 2, y + 12 * K));
        }
    }

    // ---------- pointer ----------

    int HitTest(Point p)
    {
        var c = State.Center;
        double dx = p.X - c.X, dy = p.Y - c.Y;
        double dist = Math.Sqrt(dx * dx + dy * dy);
        if (dist < State.Radius * 0.55 || dist > State.Radius * 1.32) return -1;
        double ang = Math.Atan2(dy, dx) * 180 / Math.PI;
        double seg = 360.0 / Math.Max(1, State.Apps.Count);
        double rel = (ang + 90 + seg / 2 + 720) % 360;
        int idx = (int)(rel / seg);
        return idx >= 0 && idx < State.Apps.Count ? idx : -1;
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        int idx = HitTest(e.GetPosition(this));
        if (idx != State.Hover)
        {
            State.Hover = idx;
            State.HoverActive = idx >= 0;
            InvalidateVisual();
        }
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        var p = e.GetPosition(this);

        if (SettingsOpen)
        {
            int t = SettingsPanel.Hit(p, State);
            if (t >= 0)
            {
                Skin = ThemeRegistry.All[t];
                State.ThemeName = Skin.Name;
                ThemeChanged?.Invoke(Skin.Id);
                InvalidateVisual();
                return;
            }
            if (!SettingsPanel.Panel(State).Contains(p))
            {
                SettingsOpen = false;
                InvalidateVisual();
            }
            return;
        }

        // 1) the window fan on the left: click a card to switch to that window
        double k = State.Size.Width / 1600.0;
        for (int i = 0; i < State.Windows.Count && i < 3; i++)
        {
            var card = new Rect(64 * k, (262 + i * 112) * k, 428 * k, 98 * k);
            if (card.Contains(p))
            {
                WindowChosen?.Invoke(State.Windows[i]);
                return;
            }
        }

        if (State.Level == 1 && BackRect.Contains(p)) { Back(); return; }

        if (State.PageCount > 1)
        {
            double gap = 22 * K;
            double y = State.Center.Y + State.Radius * 1.18;
            double startX = State.Center.X - (State.PageCount - 1) * gap / 2;
            for (int i = 0; i < State.PageCount; i++)
            {
                if (Math.Abs(p.X - (startX + i * gap)) < 14 * K && Math.Abs(p.Y - y) < 20 * K) { SetPage(i); return; }
            }
        }

        // 2) the wheel itself
        int idx = HitTest(p);
        if (idx >= 0)
        {
            var entry = State.Apps[idx];
            if (entry.IsCategory) EnterCategory(entry);
            else AppChosen?.Invoke(entry);
            return;
        }

        // 3) the hub: left half quieter, right half louder
        var c = State.Center;
        double dist = Math.Sqrt((p.X - c.X) * (p.X - c.X) + (p.Y - c.Y) * (p.Y - c.Y));
        if (dist < State.Radius * 0.56)
        {
            VolumeStep?.Invoke(p.X > c.X ? 1 : -1);
            return;
        }

        Dismissed?.Invoke();
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        base.OnPointerWheelChanged(e);
        VolumeStep?.Invoke(e.Delta.Y > 0 ? 1 : -1);
        e.Handled = true;
    }

    // ---------- keyboard ----------

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        switch (e.Key)
        {
            case Key.S:
                SettingsOpen = !SettingsOpen;
                InvalidateVisual();
                e.Handled = true;
                break;
            case Key.Escape:
                if (SettingsOpen) { SettingsOpen = false; InvalidateVisual(); e.Handled = true; break; }
                Back();
                e.Handled = true;
                break;
            case Key.Left:
                if (State.PageCount > 1) SetPage(State.Page - 1);
                e.Handled = true;
                break;
            case Key.Right:
                if (State.PageCount > 1) SetPage(State.Page + 1);
                e.Handled = true;
                break;
            case Key.Back:
                if (State.Search.Length > 0)
                {
                    State.Search = State.Search[..^1];
                    ApplySearch();
                }
                else Back();
                e.Handled = true;
                break;
            case Key.Enter:
                if (State.Hover >= 0 && State.Hover < State.Apps.Count)
                {
                    var en = State.Apps[State.Hover];
                    if (en.IsCategory) EnterCategory(en); else AppChosen?.Invoke(en);
                }
                e.Handled = true;
                break;
            case Key.T:
                var all = ThemeRegistry.All;
                int at = System.Array.IndexOf(all, Skin);
                Skin = all[(at + 1) % all.Length];
                State.ThemeName = Skin.Name;
                ThemeChanged?.Invoke(Skin.Id);
                InvalidateVisual();
                e.Handled = true;
                break;
            case Key.D1: case Key.D2: case Key.D3: case Key.D4: case Key.D5:
            case Key.D6: case Key.D7: case Key.D8: case Key.D9:
                int n = (int)e.Key - (int)Key.D1;
                if (n < State.Apps.Count)
                {
                    var en = State.Apps[n];
                    if (en.IsCategory) EnterCategory(en); else AppChosen?.Invoke(en);
                }
                e.Handled = true;
                break;
        }
    }

    protected override void OnTextInput(TextInputEventArgs e)
    {
        base.OnTextInput(e);
        if (string.IsNullOrEmpty(e.Text)) return;
        State.Search += e.Text;
        ApplySearch();
    }

    public int ThemeIndex()
    {
        int i = System.Array.IndexOf(ThemeRegistry.All, Skin);
        return i < 0 ? 0 : i;
    }

    void ApplySearch()
    {
        var q = State.Search.Trim();
        if (string.IsNullOrEmpty(q))
        {
            if (State.Level == 1 && State.CategoryKey != null)
            {
                State.Source = _all.Where(a => (string.IsNullOrEmpty(a.Category) ? "أخرى" : a.Category) == State.CategoryKey).ToList();
                SetPage(State.Page);
            }
            else ShowCategories();
            return;
        }
        State.Level = 1;
        State.CategoryKey = null;
        State.Source = _all.Where(a => a.Name.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
        SetPage(0);
    }
}
