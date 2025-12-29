using System;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;

namespace KeySwitchWidgetCs;

internal static class Program
{
    private static bool? _lastImeOpen;

    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        Application.Run(new TrayAppContext());
    }

    internal static string ToImeText(bool? imeOpen)
    {
        if (imeOpen is not null)
        {
            _lastImeOpen = imeOpen.Value;
            return imeOpen.Value ? "한글" : "영어";
        }

        // IME 상태를 못 읽는 앱/상황이 있어도, 사용자 요구대로 "한/영" 대신 항상 한글/영어로 표시
        if (_lastImeOpen is null)
        {
            _lastImeOpen = false; // 기본값: 영어
            return "영어";
        }

        _lastImeOpen = !_lastImeOpen.Value; // 한/영키 입력을 토글로 간주
        return _lastImeOpen.Value ? "한글" : "영어";
    }

    internal static async Task DelayOnUi(Control ui, int ms, Action action)
    {
        await Task.Delay(ms).ConfigureAwait(false);
        if (ui.IsDisposed) return;
        try { ui.BeginInvoke(action); } catch { /* ignore */ }
    }
}

internal sealed class TrayAppContext : ApplicationContext
{
    private readonly ToastForm _toast;
    private readonly KeyboardHook _hook;
    private readonly NotifyIcon _tray;
    private readonly ToolStripMenuItem _pauseItem;
    private bool _paused;

    public TrayAppContext()
    {
        _toast = new ToastForm();
        _toast.Icon = AppIcon.Get();
        _toast.Hide();
        _ = _toast.Handle; // handle 생성(Invoke/BeginInvoke 안정화)

        _hook = new KeyboardHook();
        _hook.KeyPressed += OnKeyPressed;
        _hook.Install();

        _pauseItem = new ToolStripMenuItem("일시정지", null, (_, _) => TogglePause());
        var exitItem = new ToolStripMenuItem("종료", null, (_, _) => ExitThread());

        var menu = new ContextMenuStrip();
        menu.Items.Add(_pauseItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(exitItem);

        _tray = new NotifyIcon
        {
            Icon = AppIcon.Get(),
            Text = "Key Switch Widget",
            Visible = true,
            ContextMenuStrip = menu,
        };
        _tray.DoubleClick += (_, _) => TogglePause();
        _tray.ShowBalloonTip(1200, "Key Switch Widget", "실행 중입니다. (종료: Ctrl + Alt + Esc 또는 트레이 메뉴)", ToolTipIcon.Info);
    }

    private void TogglePause()
    {
        _paused = !_paused;
        _pauseItem.Text = _paused ? "재개" : "일시정지";

        var text = _paused ? "일시정지" : "재개";
        var color = _paused ? Color.FromArgb(0xFF, 0xB0, 0x00) : (Color?)null;
        _toast.ShowText(text, 800, color);
    }

    private void OnKeyPressed(object? sender, int vk)
    {
        if (_paused) return;

        // 종료: Ctrl + Alt + Esc
        if (vk == NativeMethods.VK_ESCAPE && NativeMethods.IsCtrlAltDown())
        {
            ExitThread();
            return;
        }

        if (vk == NativeMethods.VK_CAPITAL)
        {
            _ = Program.DelayOnUi(_toast, 30, () =>
            {
                bool capsOn = NativeMethods.IsCapsLockOn();
                var color = capsOn
                    ? Color.FromArgb(0x1B, 0xD7, 0x76) // green
                    : Color.FromArgb(0xFF, 0x4D, 0x4D); // red
                _toast.ShowText(capsOn ? "CAPSLOCK ON" : "CAPSLOCK OFF", 850, color);
            });
        }
        else if (vk == NativeMethods.VK_HANGUL)
        {
            _ = Program.DelayOnUi(_toast, 120, () =>
            {
                bool? imeOpen = NativeMethods.GetImeOpenStatusForeground();
                _toast.ShowText(Program.ToImeText(imeOpen), 850);
            });
        }
    }

    protected override void ExitThreadCore()
    {
        try { _tray.Visible = false; } catch { /* ignore */ }
        try { _tray.Dispose(); } catch { /* ignore */ }

        try { _hook.Dispose(); } catch { /* ignore */ }
        try { _toast.Close(); } catch { /* ignore */ }
        try { AppIcon.Dispose(); } catch { /* ignore */ }

        base.ExitThreadCore();
    }
}


