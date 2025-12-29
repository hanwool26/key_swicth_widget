using System;
using System.Runtime.InteropServices;

namespace KeySwitchWidgetCs;

internal sealed class KeyboardHook : IDisposable
{
    private nint _hook = 0;
    private NativeMethods.LowLevelKeyboardProc? _proc; // keep delegate alive
    private bool _installed;

    public event EventHandler<int>? KeyPressed;

    public void Install()
    {
        if (_installed) return;

        _proc = HookCallback;
        nint hMod = NativeMethods.GetModuleHandleW(null);
        _hook = NativeMethods.SetWindowsHookExW(NativeMethods.WH_KEYBOARD_LL, _proc, hMod, 0);
        if (_hook == 0)
        {
            throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error(), "SetWindowsHookExW 실패");
        }

        _installed = true;
    }

    public void Dispose()
    {
        if (_hook != 0)
        {
            NativeMethods.UnhookWindowsHookEx(_hook);
            _hook = 0;
        }

        _installed = false;
        _proc = null;
        GC.SuppressFinalize(this);
    }

    private nint HookCallback(int nCode, nint wParam, nint lParam)
    {
        if (nCode == 0 && (wParam == NativeMethods.WM_KEYDOWN || wParam == NativeMethods.WM_SYSKEYDOWN))
        {
            var kb = Marshal.PtrToStructure<NativeMethods.KBDLLHOOKSTRUCT>(lParam);
            KeyPressed?.Invoke(this, unchecked((int)kb.vkCode));
        }

        return NativeMethods.CallNextHookEx(_hook, nCode, wParam, lParam);
    }
}


