using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace KeySwitchWidgetCs;

internal sealed class ToastForm : Form
{
    private readonly Label _label;

    private readonly System.Windows.Forms.Timer _holdTimer;
    private readonly System.Windows.Forms.Timer _fadeTimer;
    private bool _fadingOut;
    private const double TargetOpacity = 0.92;
    private const double FadeStep = 0.12;
    private const int CornerRadius = 18;

    public ToastForm()
    {
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        TopMost = true;
        StartPosition = FormStartPosition.Manual;
        BackColor = Color.FromArgb(0x11, 0x11, 0x11);
        ForeColor = Color.White;
        Opacity = TargetOpacity;
        DoubleBuffered = true;

        Padding = new Padding(26, 18, 26, 18);

        _label = new Label
        {
            AutoSize = false,
            BackColor = BackColor,
            ForeColor = ForeColor,
            Font = new Font("Segoe UI", 28, FontStyle.Bold),
            Text = "",
            TextAlign = ContentAlignment.MiddleCenter,
            Margin = Padding.Empty,
        };

        Controls.Add(_label);

        _holdTimer = new System.Windows.Forms.Timer { Interval = 700 };
        _holdTimer.Tick += (_, _) =>
        {
            _holdTimer.Stop();
            BeginFadeOut();
        };

        _fadeTimer = new System.Windows.Forms.Timer { Interval = 15 };
        _fadeTimer.Tick += (_, _) =>
        {
            if (_fadingOut)
            {
                Opacity = Math.Max(0.0, Opacity - FadeStep);
                if (Opacity <= 0.01)
                {
                    _fadeTimer.Stop();
                    Hide();
                    Opacity = TargetOpacity;
                    _fadingOut = false;
                }
            }
        };

        Shown += (_, _) => UpdateRoundedRegion();
        Resize += (_, _) => UpdateRoundedRegion();
    }

    public void ShowText(string text, int durationMs)
        => ShowText(text, durationMs, null);

    public void ShowText(string text, int durationMs, Color? textColor)
    {
        if (durationMs <= 0) durationMs = 500;

        _fadeTimer.Stop();
        _holdTimer.Stop();
        _fadingOut = false;

        _label.Text = text;
        _label.ForeColor = textColor ?? ForeColor;

        // 텍스트 크기에 맞춰 폼/라벨 크기를 직접 맞춤(클리핑 방지)
        // MeasureText는 환경/폰트/스케일에 따라 약간 작게 잡힐 때가 있어 여유 픽셀을 더한다.
        var textSize = TextRenderer.MeasureText(text, _label.Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.SingleLine);
        textSize = new Size(textSize.Width + 10, textSize.Height + 6);

        _label.Location = new Point(Padding.Left, Padding.Top);
        _label.Size = textSize;

        ClientSize = new Size(
            textSize.Width + Padding.Left + Padding.Right,
            textSize.Height + Padding.Top + Padding.Bottom
        );

        UpdateRoundedRegion();

        // 화면 중앙 상단 쪽
        var screen = Screen.PrimaryScreen?.Bounds ?? new Rectangle(0, 0, 1920, 1080);
        int x = screen.Left + (screen.Width - Width) / 2;
        int y = screen.Top + (int)(screen.Height * 0.18);
        Location = new Point(x, y);

        if (!Visible) Show();
        BringToFront();

        _holdTimer.Interval = durationMs;
        _holdTimer.Start();
    }

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            var cp = base.CreateParams;
            cp.ExStyle |= NativeMethods.WS_EX_TOOLWINDOW | NativeMethods.WS_EX_NOACTIVATE | NativeMethods.WS_EX_TRANSPARENT;
            return cp;
        }
    }

    private void BeginFadeOut()
    {
        _fadingOut = true;
        _fadeTimer.Start();
    }

    private void UpdateRoundedRegion()
    {
        if (Width <= 0 || Height <= 0) return;

        using var path = new GraphicsPath();
        int r = CornerRadius;
        int d = r * 2;
        var rect = new Rectangle(0, 0, Width, Height);

        path.AddArc(rect.Left, rect.Top, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Top, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.Left, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();

        Region?.Dispose();
        Region = new Region(path);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        using var pen = new Pen(Color.FromArgb(0x55, 0xFF, 0xFF, 0xFF), 1);
        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        DrawRoundedRect(e.Graphics, pen, rect, CornerRadius);
    }

    private static void DrawRoundedRect(Graphics g, Pen pen, Rectangle rect, int radius)
    {
        int d = radius * 2;
        using var path = new GraphicsPath();
        path.AddArc(rect.Left, rect.Top, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Top, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.Left, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        g.DrawPath(pen, path);
    }
}


