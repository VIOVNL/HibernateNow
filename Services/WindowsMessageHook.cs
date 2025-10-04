using System;
using System.Runtime.InteropServices;

namespace HibernateNow.Services
{
    public class WindowsMessageHook
    {
        private const int WM_HOTKEY = 0x0312;

        [DllImport("user32.dll")]
        private static extern IntPtr CallWindowProc(IntPtr lpPrevWndFunc, IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr GetWindowLongPtr(IntPtr hWnd, int nIndex);

        private const int GWL_WNDPROC = -4;

        private delegate IntPtr WndProcDelegate(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

        private IntPtr _oldWndProc;
        private WndProcDelegate? _newWndProc;
        private IntPtr _windowHandle;

        public event EventHandler<IntPtr>? HotkeyMessageReceived;

        public void InstallHook(IntPtr windowHandle)
        {
            _windowHandle = windowHandle;
            _newWndProc = WndProc;

            // Keep the delegate alive
            _oldWndProc = GetWindowLongPtr(_windowHandle, GWL_WNDPROC);
            
            IntPtr newWndProcPtr = Marshal.GetFunctionPointerForDelegate(_newWndProc);
            SetWindowLongPtr(_windowHandle, GWL_WNDPROC, newWndProcPtr);
        }

        public void UninstallHook()
        {
            if (_oldWndProc != IntPtr.Zero && _windowHandle != IntPtr.Zero)
            {
                SetWindowLongPtr(_windowHandle, GWL_WNDPROC, _oldWndProc);
                _oldWndProc = IntPtr.Zero;
            }
        }

        private IntPtr WndProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam)
        {
            if (msg == WM_HOTKEY)
            {
                HotkeyMessageReceived?.Invoke(this, wParam);
            }

            return CallWindowProc(_oldWndProc, hWnd, msg, wParam, lParam);
        }
    }
}
