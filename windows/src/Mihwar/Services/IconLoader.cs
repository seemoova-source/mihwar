using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace Mihwar.Services;

/// <summary>
/// Pulls the real Windows shell icon and turns the raw DIB into an Avalonia bitmap.
/// Deliberately avoids System.Drawing so a trimmed build keeps working.
/// </summary>
public static class IconLoader
{
    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    static extern IntPtr SHGetFileInfo(string path, uint attrs, ref SHFILEINFO info, uint size, uint flags);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    struct SHFILEINFO
    {
        public IntPtr hIcon;
        public int iIcon;
        public uint dwAttributes;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string szDisplayName;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)] public string szTypeName;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct ICONINFO
    {
        public int fIcon;
        public int xHotspot, yHotspot;
        public IntPtr hbmMask, hbmColor;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct BITMAP
    {
        public int bmType, bmWidth, bmHeight, bmWidthBytes;
        public ushort bmPlanes, bmBitCount;
        public IntPtr bmBits;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct BITMAPINFOHEADER
    {
        public uint biSize;
        public int biWidth, biHeight;
        public ushort biPlanes, biBitCount;
        public uint biCompression, biSizeImage;
        public int biXPelsPerMeter, biYPelsPerMeter;
        public uint biClrUsed, biClrImportant;
    }

    [DllImport("user32.dll")] static extern bool GetIconInfo(IntPtr hIcon, out ICONINFO ii);
    [DllImport("user32.dll")] static extern bool DestroyIcon(IntPtr hIcon);
    [DllImport("user32.dll")] static extern IntPtr GetDC(IntPtr hWnd);
    [DllImport("user32.dll")] static extern int ReleaseDC(IntPtr hWnd, IntPtr hdc);
    [DllImport("gdi32.dll")] static extern int GetObject(IntPtr h, int size, ref BITMAP bm);
    [DllImport("gdi32.dll")] static extern int GetDIBits(IntPtr hdc, IntPtr hbm, uint start, uint lines, byte[] bits, ref BITMAPINFOHEADER bmi, uint usage);
    [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr o);

    static readonly Dictionary<string, Bitmap?> Cache = new();

    public static Bitmap? Extract(string path)
    {
        if (!OperatingSystem.IsWindows()) return null;
        if (Cache.TryGetValue(path, out var cached)) return cached;

        Bitmap? result = null;
        IntPtr hIcon = IntPtr.Zero;
        try
        {
            var info = new SHFILEINFO();
            const uint SHGFI_ICON = 0x100;
            if (SHGetFileInfo(path, 0, ref info, (uint)Marshal.SizeOf<SHFILEINFO>(), SHGFI_ICON) != IntPtr.Zero)
                hIcon = info.hIcon;

            if (hIcon != IntPtr.Zero && GetIconInfo(hIcon, out var ii))
            {
                try
                {
                    if (ii.hbmColor != IntPtr.Zero)
                    {
                        var bm = new BITMAP();
                        GetObject(ii.hbmColor, Marshal.SizeOf<BITMAP>(), ref bm);
                        int w = bm.bmWidth, h = bm.bmHeight;
                        if (w > 0 && h > 0 && w <= 256 && h <= 256)
                        {
                            var bmi = new BITMAPINFOHEADER
                            {
                                biSize = (uint)Marshal.SizeOf<BITMAPINFOHEADER>(),
                                biWidth = w,
                                biHeight = -h,
                                biPlanes = 1,
                                biBitCount = 32,
                                biCompression = 0
                            };
                            var buf = new byte[w * h * 4];
                            var hdc = GetDC(IntPtr.Zero);
                            int lines = GetDIBits(hdc, ii.hbmColor, 0, (uint)h, buf, ref bmi, 0);
                            ReleaseDC(IntPtr.Zero, hdc);
                            if (lines > 0)
                            {
                                var wb = new WriteableBitmap(new PixelSize(w, h), new Vector(96, 96),
                                    PixelFormat.Bgra8888, AlphaFormat.Unpremul);
                                using (var fb = wb.Lock())
                                {
                                    for (int y = 0; y < h; y++)
                                        Marshal.Copy(buf, y * w * 4, fb.Address + y * fb.RowBytes, w * 4);
                                }
                                result = wb;
                            }
                        }
                    }
                }
                finally
                {
                    if (ii.hbmColor != IntPtr.Zero) DeleteObject(ii.hbmColor);
                    if (ii.hbmMask != IntPtr.Zero) DeleteObject(ii.hbmMask);
                }
            }
        }
        catch { result = null; }
        finally
        {
            if (hIcon != IntPtr.Zero) DestroyIcon(hIcon);
        }

        Cache[path] = result;
        return result;
    }
}
