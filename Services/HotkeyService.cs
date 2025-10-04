using System;
using System.Runtime.InteropServices;
using System.Windows.Input;

namespace HibernateNow.Services
{
    public class HotkeyService : IDisposable
    {
        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        private const int HOTKEY_ID = 9000;
        private IntPtr _windowHandle;
        private bool _isRegistered;

        public event EventHandler? HotkeyPressed;

        public bool RegisterHotkey(IntPtr windowHandle, string modifiers, string key)
        {
            if (_isRegistered)
            {
                UnregisterHotkey();
            }

            _windowHandle = windowHandle;
            uint modifierFlags = ParseModifiers(modifiers);
            uint vkCode = ParseKey(key);

            _isRegistered = RegisterHotKey(_windowHandle, HOTKEY_ID, modifierFlags, vkCode);
            return _isRegistered;
        }

        public void UnregisterHotkey()
        {
            if (_isRegistered && _windowHandle != IntPtr.Zero)
            {
                UnregisterHotKey(_windowHandle, HOTKEY_ID);
                _isRegistered = false;
            }
        }

        public void OnHotkeyMessage(IntPtr wParam)
        {
            if (wParam.ToInt32() == HOTKEY_ID)
            {
                HotkeyPressed?.Invoke(this, EventArgs.Empty);
            }
        }

        private uint ParseModifiers(string modifiers)
        {
            uint result = 0;
            var parts = modifiers.Split('+', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            foreach (var part in parts)
            {
                result |= part.ToLowerInvariant() switch
                {
                    "alt" => 0x0001u,
                    "control" => 0x0002u,
                    "ctrl" => 0x0002u,
                    "shift" => 0x0004u,
                    "win" => 0x0008u,
                    "windows" => 0x0008u,
                    _ => 0u
                };
            }

            return result;
        }

        private uint ParseKey(string key)
        {
            // Convert string to virtual key code
            if (key.Length == 1)
            {
                char c = char.ToUpper(key[0]);
                if (c >= 'A' && c <= 'Z')
                    return (uint)c;
                if (c >= '0' && c <= '9')
                    return (uint)c;
            }

            return key.ToLowerInvariant() switch
            {
                "f1" => 0x70,
                "f2" => 0x71,
                "f3" => 0x72,
                "f4" => 0x73,
                "f5" => 0x74,
                "f6" => 0x75,
                "f7" => 0x76,
                "f8" => 0x77,
                "f9" => 0x78,
                "f10" => 0x79,
                "f11" => 0x7A,
                "f12" => 0x7B,
                "space" => 0x20,
                "enter" => 0x0D,
                "escape" => 0x1B,
                "esc" => 0x1B,
                "tab" => 0x09,
                _ => 0
            };
        }

        public void Dispose()
        {
            UnregisterHotkey();
        }
    }
}
