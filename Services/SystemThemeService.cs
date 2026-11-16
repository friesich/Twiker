using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Windows.Media;
using Microsoft.Win32;
using Twiker.Core;
using Twiker.Helpers;

namespace Twiker.Services
{
    public static class SystemThemeService
    {
        public static readonly Color DefaultFillColor = Color.FromRgb(0, 120, 215);
        public static readonly Color DefaultBorderColor = Color.FromRgb(0, 102, 204);

        private static readonly int[] SysColorElements = { NativeMethods.COLOR_HIGHLIGHT, NativeMethods.COLOR_HOTLIGHT };
        private static int isApplying;

        public static void ReadColors(out Color fillColor, out Color borderColor)
        {
            fillColor = DefaultFillColor;
            borderColor = DefaultBorderColor;

            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Control Panel\Colors"))
                {
                    if (key != null)
                    {
                        object hilightVal = key.GetValue("Hilight");
                        if (hilightVal != null)
                        {
                            fillColor = ColorHelper.ParseRgbString(hilightVal.ToString(), DefaultFillColor);
                        }

                        object hotTrackingVal = key.GetValue("HotTrackingColor");
                        if (hotTrackingVal != null)
                        {
                            borderColor = ColorHelper.ParseRgbString(hotTrackingVal.ToString(), DefaultBorderColor);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error reading registry: " + ex.Message);
            }
        }

        public static void ApplyColors(Color fillColor, Color borderColor, Action onExplorerRestarted = null)
        {
            if (Interlocked.CompareExchange(ref isApplying, 1, 0) != 0)
            {
                return;
            }

            string fillStr = ColorHelper.ToRgbString(fillColor);
            string borderStr = ColorHelper.ToRgbString(borderColor);

            if (!TryWriteRegistryColors(@"Control Panel\Colors", fillStr, borderStr))
            {
                Interlocked.Exchange(ref isApplying, 0);
                return;
            }

            TryWriteRegistryColors(@"Control Panel\Desktop\Colors", fillStr, borderStr);

            try
            {
                uint[] colors = { ColorHelper.ToWin32Color(fillColor), ColorHelper.ToWin32Color(borderColor) };
                NativeMethods.SetSysColors(2, SysColorElements, colors);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("SetSysColors error: " + ex.Message);
            }

            try
            {
                UIntPtr dummy;
                NativeMethods.SendMessageTimeout(NativeMethods.HWND_BROADCAST, NativeMethods.WM_SYSCOLORCHANGE, UIntPtr.Zero, null, NativeMethods.SMTO_ABORTIFHUNG, 1000, out dummy);
                NativeMethods.SendMessageTimeout(NativeMethods.HWND_BROADCAST, NativeMethods.WM_SETTINGCHANGE, UIntPtr.Zero, "Colors", NativeMethods.SMTO_ABORTIFHUNG, 1000, out dummy);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Broadcast error: " + ex.Message);
            }

            ThreadPool.QueueUserWorkItem(delegate
            {
                try
                {
                    int currentSessionId = Process.GetCurrentProcess().SessionId;
                    foreach (Process p in Process.GetProcessesByName("explorer"))
                    {
                        using (p)
                        {
                            try
                            {
                                if (p.SessionId == currentSessionId)
                                {
                                    p.Kill();
                                    p.WaitForExit(1000);
                                }
                            }
                            catch (Exception ex)
                            {
                                Debug.WriteLine("Explorer kill error: " + ex.Message);
                            }
                        }
                    }

                    Thread.Sleep(200);

                    bool explorerRunning = false;
                    foreach (Process p in Process.GetProcessesByName("explorer"))
                    {
                        using (p)
                        {
                            if (!explorerRunning && p.SessionId == currentSessionId)
                            {
                                explorerRunning = true;
                            }
                        }
                    }

                    if (!explorerRunning)
                    {
                        Process.Start(new ProcessStartInfo
                        {
                            FileName = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe"),
                            UseShellExecute = true
                        });
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Explorer restart error: " + ex.Message);
                }
                finally
                {
                    Interlocked.Exchange(ref isApplying, 0);
                    if (onExplorerRestarted != null)
                    {
                        onExplorerRestarted();
                    }
                }
            });
        }

        private static bool TryWriteRegistryColors(string subKey, string fillStr, string borderStr)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(subKey, true))
                {
                    if (key != null)
                    {
                        key.SetValue("Hilight", fillStr, RegistryValueKind.String);
                        key.SetValue("HotTrackingColor", borderStr, RegistryValueKind.String);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Registry error (" + subKey + "): " + ex.Message);
                return false;
            }
        }
    }
}
