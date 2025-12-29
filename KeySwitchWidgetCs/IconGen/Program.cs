using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;

namespace IconGen;

internal static class Program
{
    private static readonly int[] Sizes = [16, 24, 32, 48, 64, 128, 256];

    private static int Main(string[] args)
    {
        string outPath = args.Length >= 1 ? args[0] : Path.Combine("..", "Resources", "app.ico");
        outPath = Path.GetFullPath(outPath);

        Directory.CreateDirectory(Path.GetDirectoryName(outPath)!);

        var images = new List<(int size, byte[] pngBytes)>();
        foreach (int s in Sizes)
        {
            using var bmp = RenderIcon(s);
            images.Add((s, ToPngBytes(bmp)));
        }

        WriteIcoWithPng(outPath, images);
        Console.WriteLine($"OK: {outPath}");
        return 0;
    }

    private static Bitmap RenderIcon(int size)
    {
        var bmp = new Bitmap(size, size, PixelFormat.Format32bppArgb);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.Transparent);

        // 스타일: 다크 라운드 + 네온 그라데이션 테두리 + "한/영"
        float pad = size * 0.10f;
        float radius = size * 0.26f;
        var rect = new RectangleF(pad, pad, size - pad * 2, size - pad * 2);

        using (var bgPath = RoundedRect(rect, radius))
        using (var bgBrush = new SolidBrush(Color.FromArgb(0x18, 0x18, 0x1C)))
        {
            g.FillPath(bgBrush, bgPath);
        }

        using (var borderPath = RoundedRect(rect, radius))
        using (var borderBrush = new LinearGradientBrush(
                   new PointF(rect.Left, rect.Top),
                   new PointF(rect.Right, rect.Bottom),
                   Color.FromArgb(0xFF, 0x20, 0xE3, 0xB2), // mint
                   Color.FromArgb(0xFF, 0x6A, 0x5C, 0xFF)  // purple
               ))
        using (var pen = new Pen(borderBrush, Math.Max(1f, size * 0.06f)))
        {
            pen.Alignment = PenAlignment.Inset;
            g.DrawPath(pen, borderPath);
        }

        // subtle glow
        using (var glowPath = RoundedRect(new RectangleF(rect.Left + 1, rect.Top + 1, rect.Width - 2, rect.Height - 2), radius * 0.92f))
        using (var glowBrush = new SolidBrush(Color.FromArgb(0x22, 0xFF, 0xFF, 0xFF)))
        {
            g.FillPath(glowBrush, glowPath);
        }

        string text = "한/영";
        float fontPx = size switch
        {
            <= 16 => 8.0f,
            <= 24 => 11.0f,
            <= 32 => 14.0f,
            <= 48 => 20.0f,
            <= 64 => 26.0f,
            <= 128 => 54.0f,
            _ => 96.0f
        };

        using var font = new Font("Segoe UI", fontPx, FontStyle.Bold, GraphicsUnit.Pixel);
        var fmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        var center = new RectangleF(0, 0, size, size);

        using var shadow = new SolidBrush(Color.FromArgb(0xB0, 0x00, 0x00, 0x00));
        using var fg = new SolidBrush(Color.White);

        var shadowRect = new RectangleF(center.X + size * 0.02f, center.Y + size * 0.02f, center.Width, center.Height);
        g.DrawString(text, font, shadow, shadowRect, fmt);
        g.DrawString(text, font, fg, center, fmt);

        return bmp;
    }

    private static GraphicsPath RoundedRect(RectangleF bounds, float radius)
    {
        float d = radius * 2f;
        var path = new GraphicsPath();
        path.AddArc(bounds.Left, bounds.Top, d, d, 180, 90);
        path.AddArc(bounds.Right - d, bounds.Top, d, d, 270, 90);
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
        path.AddArc(bounds.Left, bounds.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    private static byte[] ToPngBytes(Bitmap bmp)
    {
        using var ms = new MemoryStream();
        bmp.Save(ms, ImageFormat.Png);
        return ms.ToArray();
    }

    private static void WriteIcoWithPng(string outPath, List<(int size, byte[] pngBytes)> images)
    {
        // ICO 포맷(ICONDIR + ICONDIRENTRY들 + 이미지 데이터들)
        // PNG를 그대로 넣는 방식(알파 유지, 멀티사이즈 지원)
        images = images.OrderBy(x => x.size).ToList();

        using var fs = new FileStream(outPath, FileMode.Create, FileAccess.Write, FileShare.Read);
        using var bw = new BinaryWriter(fs);

        // ICONDIR
        bw.Write((ushort)0); // reserved
        bw.Write((ushort)1); // type = icon
        bw.Write((ushort)images.Count);

        int headerSize = 6;
        int entrySize = 16;
        int offset = headerSize + entrySize * images.Count;

        // entries
        foreach (var (size, png) in images)
        {
            bw.Write((byte)(size >= 256 ? 0 : size)); // width
            bw.Write((byte)(size >= 256 ? 0 : size)); // height
            bw.Write((byte)0); // color count
            bw.Write((byte)0); // reserved
            bw.Write((ushort)0); // planes (0 for PNG)
            bw.Write((ushort)0); // bitcount (0 for PNG)
            bw.Write(png.Length); // bytes in res
            bw.Write(offset);     // image offset
            offset += png.Length;
        }

        // image data
        foreach (var (_, png) in images)
        {
            bw.Write(png);
        }
    }
}


