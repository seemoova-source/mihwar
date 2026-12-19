using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Mihwar.Model;
using Mihwar.UI;

namespace Mihwar.Services;

public static class Platform
{
    // ---------------- apps from the Start Menu ----------------

    public static List<AppEntry> LoadApps()
    {
        if (!OperatingSystem.IsWindows()) return WheelState.Sample().Apps;
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var list = new List<AppEntry>();
        var roots = new[]
        {
            Environment.GetFolderPath(Environment.SpecialFolder.StartMenu),
            Environment.GetFolderPath(Environment.SpecialFolder.CommonStartMenu)
        };
        foreach (var root in roots)
        {
            if (string.IsNullOrEmpty(root) || !Directory.Exists(root)) continue;
            IEnumerable<string> files;
            try { files = Directory.EnumerateFiles(root, "*.lnk", SearchOption.AllDirectories); }
            catch { continue; }
            foreach (var f in files)
            {
                var name = Path.GetFileNameWithoutExtension(f);
                if (string.IsNullOrWhiteSpace(name)) continue;
                if (name.Contains("uninstall", StringComparison.OrdinalIgnoreCase)) continue;
                if (!seen.Add(name)) continue;
                list.Add(new AppEntry
                {
                    Name = name,
                    Target = f,
                    Glyph = GlyphFor(name),
                    Category = CategoryFor(name, f),
                    Icon = IconLoader.Extract(f)
                });
                if (list.Count >= 240) break;
            }
        }
        list.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.CurrentCulture));
        return list;
    }

    /// <summary>Start Menu folders give the real grouping; names fill the rest.</summary>
    public static string CategoryFor(string name, string path)
    {
        try
        {
            var idx = path.IndexOf("Start Menu", StringComparison.OrdinalIgnoreCase);
            var tail = idx >= 0 ? path.Substring(idx) : path;
            var parts = tail.Split(Path.DirectorySeparatorChar, StringSplitOptions.RemoveEmptyEntries);
            // parts: Start Menu / Programs / [folder...] / name.lnk
            if (parts.Length >= 4)
            {
                var folder = parts[2];
                var mapped = MapFolder(folder);
                if (mapped != null) return mapped;
            }
        }
        catch { }
        return GuessCategory(name);
    }

    static string? MapFolder(string folder)
    {
        var f = folder.ToLowerInvariant();
        if (f.Contains("game")) return "ألعاب";
        if (f.Contains("office") || f.Contains("word") || f.Contains("excel")) return "إنتاجية";
        if (f.Contains("accessor") || f.Contains("tool")) return "أدوات";
        if (f.Contains("develop") || f.Contains("visual studio") || f.Contains("jetbrains")) return "برمجة";
        if (f.Contains("media") || f.Contains("music") || f.Contains("video")) return "وسائط";
        if (f.Contains("browser") || f.Contains("chrome") || f.Contains("firefox")) return "إنترنت";
        if (f.Contains("system") || f.Contains("windows")) return "النظام";
        return null;
    }

    static string GuessCategory(string name)
    {
        var n = name.ToLowerInvariant();
        if (n.Contains("game") || n.Contains("steam") || n.Contains("epic")) return "ألعاب";
        if (n.Contains("chrome") || n.Contains("edge") || n.Contains("firefox") || n.Contains("browser")) return "إنترنت";
        if (n.Contains("whatsapp") || n.Contains("telegram") || n.Contains("discord") || n.Contains("slack") || n.Contains("teams")) return "تواصل";
        if (n.Contains("word") || n.Contains("excel") || n.Contains("powerpoint") || n.Contains("onenote") || n.Contains("office") || n.Contains("acrobat")) return "إنتاجية";
        if (n.Contains("code") || n.Contains("studio") || n.Contains("terminal") || n.Contains("powershell") || n.Contains("cmd") || n.Contains("git")) return "برمجة";
        if (n.Contains("spotify") || n.Contains("music") || n.Contains("vlc") || n.Contains("media") || n.Contains("photo") || n.Contains("paint")) return "وسائط";
        if (n.Contains("setting") || n.Contains("control") || n.Contains("task") || n.Contains("explorer") || n.Contains("files")) return "النظام";
        if (n.Contains("calc") || n.Contains("note") || n.Contains("clock") || n.Contains("snipping") || n.Contains("store")) return "أدوات";
        return "أخرى";
    }

    public static string GlyphFor(string name)
    {
        var n = name.ToLowerInvariant();
        if (n.Contains("explorer") || n.Contains("files") || n.Contains("ملفات")) return "files";
        if (n.Contains("chrome") || n.Contains("edge") || n.Contains("firefox") || n.Contains("browser")) return "browser";
        if (n.Contains("word")) return "word";
        if (n.Contains("code") || n.Contains("studio")) return "code";
        if (n.Contains("whatsapp") || n.Contains("telegram") || n.Contains("discord")) return "chat";
        if (n.Contains("spotify") || n.Contains("music") || n.Contains("media")) return "music";
        if (n.Contains("setting") || n.Contains("control")) return "settings";
        if (n.Contains("calc")) return "calc";
        if (n.Contains("note")) return "note";
        if (n.Contains("paint")) return "paint";
        if (n.Contains("terminal") || n.Contains("powershell") || n.Contains("cmd")) return "terminal";
        if (n.Contains("store")) return "store";
        if (n.Contains("mail") || n.Contains("outlook")) return "mail";
        if (n.Contains("calendar")) return "calendar";
        if (n.Contains("camera")) return "camera";
        if (n.Contains("game") || n.Contains("steam")) return "game";
        return "app";
    }

    public static void Launch(AppEntry app)
    {
        try
        {
            if (!string.IsNullOrEmpty(app.Target))
                Process.Start(new ProcessStartInfo(app.Target) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"launch failed: {ex.Message}");
        }
    }

    // ---------------- open windows ----------------

    public static List<WindowEntry> LoadWindows()
    {
        var result = new List<WindowEntry>();
        if (!OperatingSystem.IsWindows()) return result;
        var self = Environment.ProcessId;
        var buf = new StringBuilder(512);

        EnumWindows((h, l) =>
        {
            if (!IsWindowVisible(h)) return true;
            int len = GetWindowTextLength(h);
            if (len == 0) return true;
            buf.Clear();
            GetWindowText(h, buf, 512);
            var title = buf.ToString();
            if (string.IsNullOrWhiteSpace(title)) return true;
            if ((GetWindowLong(h, -20) & 0x00000080) != 0) return true; // WS_EX_TOOLWINDOW

            GetWindowThreadProcessId(h, out uint pid);
            if (pid == self) return true;
            string proc = "";
            try { proc = Process.GetProcessById((int)pid).ProcessName; } catch { }
            if (string.IsNullOrEmpty(proc)) return true;

            result.Add(new WindowEntry
            {
                Handle = h.ToInt64(),
                Title = title,
                AppName = proc,
                Glyph = GlyphFor(proc)
            });
            return true;
        }, IntPtr.Zero);

        return result;
    }

    public static void FocusWindow(long handle)
    {
        if (!OperatingSystem.IsWindows()) return;
        var h = new IntPtr(handle);
        ShowWindow(h, 9); // SW_RESTORE
        SetForegroundWindow(h);
    }

    // ---------------- volume (system keys) ----------------

    public static void VolumeStep(bool up)
    {
        if (!OperatingSystem.IsWindows()) return;
        keybd_event(0xAF, 0, 0, UIntPtr.Zero); // VK_VOLUME_UP
        keybd_event(0xAF, 0, 2, UIntPtr.Zero);
        keybd_event(0xAE, 0, 0, UIntPtr.Zero); // VK_VOLUME_DOWN
        keybd_event(0xAE, 0, 2, UIntPtr.Zero);
    }

    [DllImport("user32.dll")] static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

    // ---------------- interop ----------------

    public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

    [DllImport("user32.dll")] public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);
    [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr hWnd);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int count);
    [DllImport("user32.dll")] public static extern int GetWindowTextLength(IntPtr hWnd);
    [DllImport("user32.dll")] public static extern int GetWindowLong(IntPtr hWnd, int nIndex);
    [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint pid);
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
    [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr hWnd, int cmd);
    [DllImport("user32.dll")] public static extern bool GetCursorPos(out POINT p);
    [DllImport("user32.dll")] public static extern short GetAsyncKeyState(int vKey);
    [DllImport("user32.dll")] public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
    [DllImport("user32.dll")] public static extern bool UnregisterHotKey(IntPtr hWnd, int id);
    [DllImport("user32.dll", SetLastError = true)] public static extern IntPtr CreateWindowEx(uint exStyle, string cls, string name, uint style, int x, int y, int w, int h, IntPtr parent, IntPtr menu, IntPtr inst, IntPtr param);
    [DllImport("user32.dll")] public static extern IntPtr DefWindowProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);
    [DllImport("user32.dll")] public static extern bool DestroyWindow(IntPtr hWnd);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr GetModuleHandle(string? name);
    [DllImport("user32.dll")] public static extern ushort RegisterClass(ref WNDCLASS wc);
    [DllImport("user32.dll")] public static extern int GetMessage(out MSG msg, IntPtr hWnd, uint min, uint max);
    [DllImport("user32.dll")] public static extern bool TranslateMessage(ref MSG msg);
    [DllImport("user32.dll")] public static extern IntPtr DispatchMessage(ref MSG msg);

    [StructLayout(LayoutKind.Sequential)]
    public struct POINT { public int X, Y; }

    [StructLayout(LayoutKind.Sequential)]
    public struct MSG { public IntPtr hwnd; public uint message; public IntPtr wParam, lParam; public uint time; public POINT pt; }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct WNDCLASS
    {
        public uint style;
        public IntPtr lpfnWndProc;
        public int cbClsExtra, cbWndExtra;
        public IntPtr hInstance, hIcon, hCursor, hbrBackground;
        public string? lpszMenuName;
        public string lpszClassName;
    }
}

public sealed class ChordListener : IDisposable
{
    const int WH_KEYBOARD_LL = 13;
    const int WM_KEYDOWN = 0x0100, WM_SYSKEYDOWN = 0x0104, WM_KEYUP = 0x0101, WM_SYSKEYUP = 0x0105;
    const int VK_CONTROL = 0x11, VK_MENU = 0x12;

    delegate IntPtr HookProc(int nCode, IntPtr wParam, IntPtr lParam);

    [StructLayout(LayoutKind.Sequential)]
    struct KBDLLHOOKSTRUCT { public uint vkCode, scanCode, flags, time; public IntPtr dwExtraInfo; }

    [DllImport("user32.dll", SetLastError = true)]
    static extern IntPtr SetWindowsHookEx(int idHook, HookProc lpfn, IntPtr hMod, uint threadId);
    [DllImport("user32.dll")] static extern bool UnhookWindowsHookEx(IntPtr hhk);
    [DllImport("user32.dll")] static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

    HookProc _proc = null!;
    IntPtr _hook = IntPtr.Zero;
    readonly System.Threading.Thread _thread;
    Action? _onChord;
    bool _fired;

    public ChordListener() { _thread = new System.Threading.Thread(Loop) { IsBackground = true, Name = "mihwar-chord" }; }

    public void Start(Action onChord)
    {
        if (!OperatingSystem.IsWindows()) return;
        _onChord = onChord;
        _thread.Start();
    }

    IntPtr Callback(int nCode, IntPtr wParam, IntPtr lParam)
    {
        try
        {
            if (nCode >= 0)
            {
                var info = Marshal.PtrToStructure<KBDLLHOOKSTRUCT>(lParam);
                int msg = (int)wParam;
                bool down = msg == WM_KEYDOWN || msg == WM_SYSKEYDOWN;
                bool up = msg == WM_KEYUP || msg == WM_SYSKEYUP;
                if (down && (info.vkCode == VK_CONTROL || info.vkCode == VK_MENU))
                {
                    bool ctrl = (Platform.GetAsyncKeyState(VK_CONTROL) & 0x8000) != 0;
                    bool alt = (Platform.GetAsyncKeyState(VK_MENU) & 0x8000) != 0;
                    if (ctrl && alt && !_fired) { _fired = true; _onChord?.Invoke(); }
                }
                else if (up && (info.vkCode == VK_CONTROL || info.vkCode == VK_MENU))
                {
                    _fired = false;
                }
            }
        }
        catch { }
        return CallNextHookEx(_hook, nCode, wParam, lParam);
    }

    void Loop()
    {
        _proc = Callback;
        _hook = SetWindowsHookEx(WH_KEYBOARD_LL, _proc, Platform.GetModuleHandle(null), 0);
        if (_hook == IntPtr.Zero) return;
        while (Platform.GetMessage(out var msg, IntPtr.Zero, 0, 0) > 0)
        {
            Platform.TranslateMessage(ref msg);
            Platform.DispatchMessage(ref msg);
        }
    }

    public void Dispose()
    {
        if (_hook != IntPtr.Zero && OperatingSystem.IsWindows())
        {
            UnhookWindowsHookEx(_hook);
            _hook = IntPtr.Zero;
        }
    }
}

public sealed class HotkeyListener : IDisposable
{
    const int WM_HOTKEY = 0x0312;
    const int WM_QUIT = 0x0012;
    public delegate IntPtr WndProcDelegate(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);
    WndProcDelegate _wndProc = null!;
    readonly System.Threading.Thread _thread;
    IntPtr _hwnd = IntPtr.Zero;
    int _id = 1;
    Action? _callback;
    volatile bool _running;

    public HotkeyListener()
    {
        _thread = new System.Threading.Thread(Loop) { IsBackground = true, Name = "mihwar-hotkey" };
        if (OperatingSystem.IsWindows()) _thread.SetApartmentState(System.Threading.ApartmentState.STA);
    }

    public void Start(uint modifiers, uint vk, Action onPressed)
    {
        if (!OperatingSystem.IsWindows()) return;
        _callback = onPressed;
        _running = true;
        _thread.Start((modifiers, vk));
    }

    IntPtr WndProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam)
    {
        if (msg == WM_HOTKEY) _callback?.Invoke();
        return Platform.DefWindowProc(hWnd, msg, wParam, lParam);
    }

    void Loop(object? state)
    {
        var (mods, vk) = ((uint, uint))state!;
        _wndProc = WndProc;
        var wc = new Platform.WNDCLASS
        {
            lpszClassName = "MihwarHotkey",
            lpfnWndProc = Marshal.GetFunctionPointerForDelegate(_wndProc),
            hInstance = Platform.GetModuleHandle(null)
        };
        Platform.RegisterClass(ref wc);
        _hwnd = Platform.CreateWindowEx(0, "MihwarHotkey", "mihwar", 0, 0, 0, 0, 0, IntPtr.Zero, IntPtr.Zero, wc.hInstance, IntPtr.Zero);
        if (_hwnd == IntPtr.Zero) return;
        if (!Platform.RegisterHotKey(_hwnd, _id, mods | 0x4000 /*MOD_NOREPEAT*/, vk)) return; // Ctrl+Alt by default

        while (_running && Platform.GetMessage(out var msg, IntPtr.Zero, 0, 0) > 0)
        {
            if (msg.message == WM_HOTKEY) _callback?.Invoke();
            Platform.TranslateMessage(ref msg);
            Platform.DispatchMessage(ref msg);
        }
    }

    public void Dispose()
    {
        _running = false;
        if (_hwnd != IntPtr.Zero && OperatingSystem.IsWindows())
        {
            Platform.UnregisterHotKey(_hwnd, _id);
            Platform.DestroyWindow(_hwnd);
        }
    }
}
