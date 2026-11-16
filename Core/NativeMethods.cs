using System;
using System.Runtime.InteropServices;

namespace Twiker.Core
{
    public static class NativeMethods
    {
        public const int COLOR_HIGHLIGHT = 13;
        public const int COLOR_HOTLIGHT = 26;
        public const uint WM_SYSCOLORCHANGE = 0x0015;
        public const uint WM_SETTINGCHANGE = 0x001A;
        public static readonly IntPtr HWND_BROADCAST = new IntPtr(0xFFFF);
        public const uint SMTO_ABORTIFHUNG = 0x0002;

        public const int WM_MOVING = 0x0216;
        public const int WM_SYSCOMMAND = 0x0112;
        public const int SC_MINIMIZE = 0xF020;
        public const int SC_RESTORE = 0xF120;
        public const int SC_CLOSE = 0xF060;
        public const uint MONITOR_DEFAULTTONEAREST = 2;

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SetSysColors(int cElements, int[] lpaElements, uint[] lpaRgbValues);

        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        public static extern IntPtr SendMessageTimeout(
            IntPtr hWnd,
            uint Msg,
            UIntPtr wParam,
            string lParam,
            uint fuFlags,
            uint uTimeout,
            out UIntPtr lpdwResult);

        [DllImport("user32.dll")]
        public static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint dwFlags);

        [DllImport("user32.dll")]
        public static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO lpmi);

        public static bool TryGetMonitorWorkArea(IntPtr hwnd, out RECT workArea)
        {
            IntPtr hMonitor = MonitorFromWindow(hwnd, MONITOR_DEFAULTTONEAREST);
            MONITORINFO mi = new MONITORINFO { cbSize = Marshal.SizeOf(typeof(MONITORINFO)) };
            if (GetMonitorInfo(hMonitor, ref mi))
            {
                workArea = mi.rcWork;
                return true;
            }
            workArea = default(RECT);
            return false;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MONITORINFO
        {
            public int cbSize;
            public RECT rcMonitor;
            public RECT rcWork;
            public uint dwFlags;
        }
    }
}
