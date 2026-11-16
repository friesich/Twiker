using System;
using System.Runtime.InteropServices;
using Twiker.Core;

namespace Twiker.Services
{
    public static class WindowBoundsService
    {
        private const int Margin = 14;

        public static bool TryClampMovingRect(IntPtr hwnd, IntPtr rectPtr)
        {
            NativeMethods.RECT workArea;
            if (!NativeMethods.TryGetMonitorWorkArea(hwnd, out workArea))
            {
                return false;
            }

            NativeMethods.RECT rc = (NativeMethods.RECT)Marshal.PtrToStructure(rectPtr, typeof(NativeMethods.RECT));
            int w = rc.Right - rc.Left;
            int h = rc.Bottom - rc.Top;

            int minLeft = workArea.Left - Margin;
            int maxRight = workArea.Right + Margin;
            int minTop = workArea.Top - Margin;
            int maxBottom = workArea.Bottom + Margin;

            if (rc.Left < minLeft) { rc.Left = minLeft; rc.Right = rc.Left + w; }
            if (rc.Top < minTop) { rc.Top = minTop; rc.Bottom = rc.Top + h; }
            if (rc.Right > maxRight) { rc.Right = maxRight; rc.Left = rc.Right - w; }
            if (rc.Bottom > maxBottom) { rc.Bottom = maxBottom; rc.Top = rc.Bottom - h; }

            Marshal.StructureToPtr(rc, rectPtr, true);
            return true;
        }
    }
}
