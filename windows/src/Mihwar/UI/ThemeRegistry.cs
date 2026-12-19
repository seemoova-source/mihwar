using System.Linq;
using Mihwar.Themes;

namespace Mihwar.UI;

public static class ThemeRegistry
{
    public static IWheelTheme[] All { get; } =
    {
        new NightGold(),
        new Porcelain(),
        new CalligraphyRing(),
        new StarEight(),
        new Mercury(),
        new Vortex(),
        new CrackedGlass(),
        new Lantern(),
        new Compass(),
        new Kaleidoscope(),

        // ---- the twenty: each its own ring silhouette, icon shape and moving element ----
        new GenericTheme("neon", "النيون", "أخضر نيون على أسود", Pal(0xFF05040C, 0xFF120A22, 0xFF00FFC6, 0xFFB6FFE9, 0xFFEAFFF9, 0xFF7FA99E, 0x22FFFFFF, 0x8800FFC6), Rings.Wave, Rings.MSparks, 0),
        new GenericTheme("ocean", "المحيط", "أزرق عميق وفقاعات", Pal(0xFF03121C, 0xFF062736, 0xFF3FC8E4, 0xFFBFF0FA, 0xFFE8FBFF, 0xFF7FA3B0, 0x22FFFFFF, 0x883FC8E4), Rings.Wave, Rings.MBubbles, 4),
        new GenericTheme("space", "الفضاء", "نجوم بتلمع", Pal(0xFF03030A, 0xFF0B0A1E, 0xFF9BB0FF, 0xFFDDE4FF, 0xFFF2F4FF, 0xFF9A9CC0, 0x22FFFFFF, 0x889BB0FF), Rings.Circle, Rings.MStars, 0),
        new GenericTheme("manuscript", "المخطوطة", "ورق قديم وفرشاة", Pal(0xFF1A1206, 0xFF2B1E0C, 0xFFD8B87A, 0xFFF3E3C0, 0xFFF7EEDA, 0xFFB3A183, 0x2AFFFFFF, 0x88D8B87A), Rings.Squircle, Rings.MBrush, 6),
        new GenericTheme("hourglass", "الساعة الرملية", "رمل بينزل", Pal(0xFF100B06, 0xFF221709, 0xFFE0B875, 0xFFFFE6B8, 0xFFFFF6E4, 0xFFB9A582, 0x22FFFFFF, 0x88E0B875), Rings.Squircle, Rings.MSand, 2),
        new GenericTheme("honey", "خلية النحل", "خلايا بتنوّر", Pal(0xFF120C03, 0xFF241705, 0xFFFFB300, 0xFFFFE08A, 0xFFFFF7E2, 0xFFC0A472, 0x22FFFFFF, 0x99FFB300), Rings.Hex, Rings.MHoney, 3),
        new GenericTheme("snake", "الثعبان", "بيلف حوالين الحلقة", Pal(0xFF07120A, 0xFF0E2413, 0xFF7BD86A, 0xFFD2F5C4, 0xFFEFFBE9, 0xFF88A882, 0x22FFFFFF, 0x887BD86A), Rings.Spiral, Rings.MSnake, 4),
        new GenericTheme("stair", "الدرج الحلزوني", "حلزون بيتنزّل", Pal(0xFF0A0714, 0xFF1A1030, 0xFFC9A0FF, 0xFFEBDCFF, 0xFFF7F2FF, 0xFFA99CC4, 0x22FFFFFF, 0x88C9A0FF), Rings.Spiral, Rings.MSpiralDots, 2),
        new GenericTheme("ink-water", "الحبر في الماية", "حبر بينتشر", Pal(0xFF04080C, 0xFF0A1A22, 0xFF5FB4D8, 0xFFCBEAF7, 0xFFEEF9FD, 0xFF88A4B0, 0x22FFFFFF, 0x665FB4D8), Rings.Wave, Rings.MInk, 0),
        new GenericTheme("snowglobe", "كرة الثلج", "تلج بينزل", Pal(0xFF0A0F18, 0xFF17243A, 0xFFBBD8FF, 0xFFEAF3FF, 0xFFFFFFFF, 0xFF9FB0C6, 0x2AFFFFFF, 0x88BBD8FF), Rings.Circle, Rings.MSnow, 0),
        new GenericTheme("leaves", "أوراق الشجر", "ورق بيطير", Pal(0xFF0B1206, 0xFF1C2A0E, 0xFFA8C96A, 0xFFE4F3C4, 0xFFF4FAE8, 0xFF9DAA84, 0x22FFFFFF, 0x88A8C96A), Rings.Petal, Rings.MLeaves, 7),
        new GenericTheme("scales", "الميزان", "كفّة بتميل", Pal(0xFF0D0B08, 0xFF1E1910, 0xFFD9C08A, 0xFFF5E8C8, 0xFFFAF4E8, 0xFFB0A48C, 0x22FFFFFF, 0x88D9C08A), Rings.Squircle, Rings.MScale, 6),
        new GenericTheme("desert", "الصحراء", "رمل ورمال", Pal(0xFF1A1008, 0xFF34200E, 0xFFE8A85C, 0xFFFFD9A8, 0xFFFFF1DE, 0xFFC3A583, 0x22FFFFFF, 0x88E8A85C), Rings.Wave, Rings.MSand, 4),
        new GenericTheme("rain", "المطر", "حلقة متقطّعة ومطر", Pal(0xFF060B10, 0xFF101C26, 0xFF8FC4DE, 0xFFD6ECF7, 0xFFF0F8FC, 0xFF90A6B3, 0x22FFFFFF, 0x668FC4DE), Rings.Dashed, Rings.MRain, 0),
        new GenericTheme("diamond", "الماس", "أوجه بتلمع", Pal(0xFF07090E, 0xFF141A26, 0xFFDCEBFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFA3B2C6, 0x2AFFFFFF, 0x99DCEBFF), Rings.Star, Rings.MDiamond, 2),
        new GenericTheme("candelabra", "الشمعدان", "لهب بيرفرف", Pal(0xFF120804, 0xFF24100A, 0xFFFFC061, 0xFFFFE7B0, 0xFFFFF5E2, 0xFFC79A63, 0x22FFFFFF, 0x88FFC061), Rings.Hex, Rings.MCandle, 3),
        new GenericTheme("anthill", "بيت النمل", "نمل بيمشي", Pal(0xFF140E08, 0xFF2A1C0E, 0xFFC9944E, 0xFFF0D9AE, 0xFFF8EFE0, 0xFFB39A78, 0x22FFFFFF, 0x88C9944E), Rings.Spiral, Rings.MAnts, 0),
        new GenericTheme("rainbow", "قوس قزح", "قوس بيلف", Pal(0xFF08080F, 0xFF151426, 0xFF9B7BFF, 0xFFE6DCFF, 0xFFF8F5FF, 0xFFA79FC4, 0x22FFFFFF, 0x889B7BFF), Rings.Circle, Rings.MRainbow, 7),
        new GenericTheme("chinese-ink", "الحبر الصيني", "فرشاة على ورق", Pal(0xFF0B0B0B, 0xFF191919, 0xFFE8E8E8, 0xFFFFFFFF, 0xFFF5F5F5, 0xFFA0A0A0, 0x1AFFFFFF, 0x66FFFFFF), Rings.Dashed, Rings.MBrush, 6),
        new GenericTheme("cracked-2", "الزجاج المتششق ٢", "شقوق بتلمع", Pal(0xFF080D12, 0xFF0F1A22, 0xFF9FD8F0, 0xFFE6F7FF, 0xFFEAF6FB, 0xFF93A9B8, 0x2AFFFFFF, 0x669FD8F0), Rings.Circle, Rings.MGlass, 2),
    };

    static Palette Pal(uint bg0, uint bg1, uint gold, uint goldSoft, uint text, uint muted, uint tileFill, uint tileLine)
        => new(bg0, bg1, gold, goldSoft, text, muted, tileFill, tileLine, gold, false);

    public static IWheelTheme ById(string id)
        => All.FirstOrDefault(t => t.Id == id) ?? All[0];
}
