using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
    static class DialogSizer
    {
        const uint dialogStart = 0x0010;
        const int styleIndex = -16;
        const int maximizeBox = 0x10000;
        const int sizingBorder = 0x40000;

        delegate void WinEventProc(IntPtr hook, uint eventType, IntPtr hwnd, int idObject, int idChild, uint thread, uint time);

        [DllImport("user32.dll")]
        static extern IntPtr SetWinEventHook(uint eventMin, uint eventMax, IntPtr module, WinEventProc callback, uint process, uint thread, uint flags);

        [DllImport("user32.dll", EntryPoint = "GetWindowLongW")]
        static extern int GetWindowLong(IntPtr hwnd, int index);

        [DllImport("user32.dll", EntryPoint = "SetWindowLongW")]
        static extern int SetWindowLong(IntPtr hwnd, int index, int value);

        static readonly object sync = new object();
        static Thread worker;
        static WinEventProc callback;

        public static void start()
        {
            lock (sync)
            {
                if (worker != null)
                {
                    return;
                }
                worker = new Thread(run);
                worker.IsBackground = true;
                worker.SetApartmentState(ApartmentState.STA);
                worker.Start();
            }
        }

        static void run()
        {
            try
            {
                callback = new WinEventProc(onEvent);
                if (SetWinEventHook(dialogStart, dialogStart, IntPtr.Zero, callback, 0, 0, 0) == IntPtr.Zero)
                {
                    return;
                }
                Application.Run();
            }
            catch (Exception ex)
            {
                DebugUtil.AppendToCriticalExceptionLog(ex, null);
            }
        }

        static void onEvent(IntPtr hook, uint eventType, IntPtr hwnd, int idObject, int idChild, uint thread, uint time)
        {
            try
            {
                if (idObject != 0 || idChild != 0 || hwnd == IntPtr.Zero)
                {
                    return;
                }
                if (PInvoke.GetClassName(hwnd) != "#32770" || PInvoke.IsZoomed(hwnd))
                {
                    return;
                }
                var style = GetWindowLong(hwnd, styleIndex);
                if ((style & sizingBorder) == 0)
                {
                    return;
                }
                if (PInvoke.FindWindowEx(hwnd, IntPtr.Zero, "DUIViewWndClassName", null) == IntPtr.Zero && PInvoke.FindWindowEx(hwnd, IntPtr.Zero, "SHBrowseForFolder ShellNameSpace Control", null) == IntPtr.Zero)
                {
                    return;
                }
                if ((style & maximizeBox) == 0)
                {
                    SetWindowLong(hwnd, styleIndex, style | maximizeBox);
                }
                PInvoke.ShowWindow(hwnd, SHOWWINDOW.MAXIMIZE);
            }
            catch (Exception ex)
            {
                DebugUtil.AppendToCriticalExceptionLog(ex, null);
            }
        }
    }
}
