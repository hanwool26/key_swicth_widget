using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace KeySwitchWidgetCs;

internal static class AppIcon
{
    private static Icon? _cached;
    private static nint _hIcon;

    public static Icon Get()
    {
        if (_cached is not null) return _cached;

        // 64x64 트레이용 심플 아이콘을 코드로 생성 (바이너리 .ico 파일 없이)
        using var bmp = new Bitmap(64, 64);
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);

            var bg = Color.FromArgb(0x11, 0x11, 0x11);
            using var bgBrush = new SolidBrush(bg);
            using var borderPen = new Pen(Color.FromArgb(0xAA, 0xFF, 0xFF, 0xFF), 3);

            var r = new Rectangle(6, 6, 52, 52);
            using (var path = RoundedRect(r, 14))
            {
                g.FillPath(bgBrush, path);
                g.DrawPath(borderPen, path);
            }

            using var font = new Font("Segoe UI", 18, FontStyle.Bold, GraphicsUnit.Pixel);
            var text = "한/영";
            var size = g.MeasureString(text, font);
            float x = (bmp.Width - size.Width) / 2f;
            float y = (bmp.Height - size.Height) / 2f - 1f;

            using var shadow = new SolidBrush(Color.FromArgb(0xAA, 0x00, 0x00, 0x00));
            using var fg = new SolidBrush(Color.White);
            g.DrawString(text, font, shadow, x + 1, y + 1);
            g.DrawString(text, font, fg, x, y);
        }

        _hIcon = bmp.GetHicon();
        _cached = Icon.FromHandle(_hIcon);
        return _cached;
    }

    public static void Dispose()
    {
        try { _cached?.Dispose(); } catch { /* ignore */ }
        _cached = null;

        if (_hIcon != 0)
        {
            NativeMethods.DestroyIcon(_hIcon);
            _hIcon = 0;
        }
    }

    private static GraphicsPath RoundedRect(Rectangle bounds, int radius)
    {
        int d = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(bounds.Left, bounds.Top, d, d, 180, 90);
        path.AddArc(bounds.Right - d, bounds.Top, d, d, 270, 90);
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
        path.AddArc(bounds.Left, bounds.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}


