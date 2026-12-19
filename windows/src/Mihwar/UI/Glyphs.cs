using System.Collections.Generic;

namespace Mihwar.UI;

/// <summary>Vector glyphs on a 24x24 grid. Every path is stroked; Fill=true paints it solid.</summary>
public static class Glyphs
{
    public static readonly Dictionary<string, (string Path, bool Fill)[]> Map = new()
    {
        ["app"] = new[] { ("M4.5 4.5h15v15h-15z", false), ("M8.5 9h7M8.5 12h7M8.5 15h4", false) },
        ["files"] = new[] { ("M3.5 6.5h5.5l2 2h9.5v10h-17z", false) },
        ["browser"] = new[]
        {
            ("M12 3.6a8.4 8.4 0 1 0 0 16.8 8.4 8.4 0 0 0 0-16.8z", false),
            ("M12 3.6c2.6 2.4 2.6 14.4 0 16.8M12 3.6c-2.6 2.4-2.6 14.4 0 16.8", false),
            ("M4.2 9.4h15.6M4.2 14.6h15.6", false)
        },
        ["word"] = new[] { ("M5 3.6h10.5L19 7.1v13.3H5z", false), ("M8 8h8M8 11.5h8M8 15h5", false) },
        ["code"] = new[] { ("M9.6 8 5.6 12l4 4M14.4 8l4 4-4 4", false) },
        ["chat"] = new[] { ("M4 6.5h16v9.5h-8l-5 4v-4H4z", false) },
        ["music"] = new[] { ("M12 3.4a8.6 8.6 0 1 0 0 17.2 8.6 8.6 0 0 0 0-17.2z", false), ("M10 8.6 16 12l-6 3.4z", true) },
        ["settings"] = new[]
        {
            ("M12 8.9a3.1 3.1 0 1 0 0 6.2 3.1 3.1 0 0 0 0-6.2z", false),
            ("M12 3.4v2.2M12 18.4v2.2M20.6 12h-2.2M5.6 12H3.4M17.9 6.1l-1.6 1.6M7.7 16.3l-1.6 1.6M17.9 17.9l-1.6-1.6M7.7 7.7 6.1 6.1", false)
        },
        ["wifi"] = new[]
        {
            ("M4 9.4a12 12 0 0 1 16 0M7 12.7a7.6 7.6 0 0 1 10 0M10 16a3.4 3.4 0 0 1 4 0", false),
            ("M12 18.4a1.2 1.2 0 1 0 0 2.4 1.2 1.2 0 0 0 0-2.4z", true)
        },
        ["volume"] = new[]
        {
            ("M5 9.6h3l4-3.4v11.6l-4-3.4H5z", false),
            ("M15.4 9a4.6 4.6 0 0 1 0 6M17.8 6.6a8 8 0 0 1 0 10.8", false)
        },
        ["bluetooth"] = new[] { ("M9 7.5 15 16.5 12 19V5l3 2.5L9 16.5", false) },
        ["search"] = new[] { ("M10.8 4.6a6.2 6.2 0 1 0 0 12.4 6.2 6.2 0 0 0 0-12.4z", false), ("m15.4 15.4 4 4", false) },
        ["timer"] = new[] { ("M12 6.2a7 7 0 1 0 0 14 7 7 0 0 0 0-14z", false), ("M12 9.8v3.6l2.4 1.6M9.6 3.6h4.8", false) },
        ["lock"] = new[] { ("M5.4 10.4h13.2v9.4H5.4z", false), ("M8.6 10.4V8a3.4 3.4 0 0 1 6.8 0v2.4", false) },
        ["power"] = new[] { ("M12 3.8v8", false), ("M7.2 6.6a7.2 7.2 0 1 0 9.6 0", false) },
        ["calc"] = new[] { ("M5.5 3.8h13v16.4h-13z", false), ("M8.5 7.5h7M8.5 12h1.6M12 12h1.6M15.4 12h.1M8.5 16h1.6M12 16h1.6M15.4 16h.1", false) },
        ["note"] = new[] { ("M5 4h14v16H5z", false), ("M8 8.5h8M8 12h8M8 15.5h5", false) },
        ["shot"] = new[] { ("M3.6 8.4h3.2l1.6-2.4h7.2l1.6 2.4h3.2v11.2H3.6z", false), ("M12 10.6a3.2 3.2 0 1 0 0 6.4 3.2 3.2 0 0 0 0-6.4z", false) },
        ["paint"] = new[] { ("M12 3.8a8.2 8.2 0 0 0 0 16.4c1.6 0 1.8-1.4 1-2.4-.8-1 .2-2.4 1.6-2.4h2.2A3.4 3.4 0 0 0 20.2 12 8.2 8.2 0 0 0 12 3.8z", false), ("M8 10.4h.1M11 8.2h.1M15 9.4h.1", false) },
        ["video"] = new[] { ("M3.8 6.4h11v11.2h-11z", false), ("m14.8 10.4 5.4-3v9.2l-5.4-3z", false) },
        ["mail"] = new[] { ("M3.6 6h16.8v12H3.6z", false), ("m3.6 6.8 8.4 6 8.4-6", false) },
        ["calendar"] = new[] { ("M4 6.4h16v13.2H4z", false), ("M4 10.4h16M8.4 3.8v3.2M15.6 3.8v3.2", false) },
        ["store"] = new[] { ("M4.4 8.4h15.2v11.2H4.4z", false), ("M4.4 8.4 6.6 4h10.8l2.2 4.4", false), ("M9 12.4a3 3 0 0 0 6 0", false) },
        ["terminal"] = new[] { ("M3.8 5h16.4v14H3.8z", false), ("m7 10 2.4 2.4L7 14.8M12.6 15.2h4", false) },
        ["book"] = new[] { ("M4 5.4c2.8-1 5.2-1 8 .4 2.8-1.4 5.2-1.4 8-.4v13c-2.8-1-5.2-1-8 .4-2.8-1.4-5.2-1.4-8-.4z", false), ("M12 5.8v12.6", false) },
        ["game"] = new[] { ("M8.2 8.4h7.6a4.6 4.6 0 0 1 4.4 6.2l-.9 2.6a1.8 1.8 0 0 1-3 .6l-1.6-1.6H9.3l-1.6 1.6a1.8 1.8 0 0 1-3-.6l-.9-2.6A4.6 4.6 0 0 1 8.2 8.4z", false), ("M8.6 12.6v2M7.6 13.6h2M15.4 13h.1M17 14.4h.1", false) },
        ["camera"] = new[] { ("M3.8 8.6h3.4l1.6-2.4h6.4l1.6 2.4h3.4v11H3.8z", false), ("M12 11a3 3 0 1 0 0 6 3 3 0 0 0 0-6z", false) },
        ["globe"] = new[] { ("M12 3.6a8.4 8.4 0 1 0 0 16.8 8.4 8.4 0 0 0 0-16.8z", false), ("M3.8 12h16.4M12 3.6c3 3 3 13.8 0 16.8M12 3.6c-3 3-3 13.8 0 16.8", false) },
        ["flag"] = new[] { ("M6 3.8v16.4", false), ("M6 5h11l-2 3.6 2 3.6H6", false) }
    };

    public static (string Path, bool Fill)[] Get(string key) => Map.TryGetValue(key, out var v) ? v : Map["app"];
}
