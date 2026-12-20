using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
    static class FastPath
    {
        const int callWndProcHook = 4;
        const int inMenuMode = 4;

        [ThreadStatic]
        static ImageList.ImageCollection iconSource;

        [ThreadStatic]
        static Dictionary<int, Image> icons;

        public static IntPtr setHook(int id, HookProc callback, IntPtr module, int thread)
        {
            if (id == callWndProcHook && !Config.Bool(Scts.FolderTreeForeColorEnabled) && !Config.Bool(Scts.FolderTreeBackColorEnabled))
            {
                return IntPtr.Zero;
            }
            return PInvoke.SetWindowsHookEx(id, callback, module, thread);
        }

        public static bool isMenuOpen()
        {
            var info = new GUITHREADINFO();
            info.cbSize = Marshal.SizeOf(typeof(GUITHREADINFO));
            return PInvoke.GetGUIThreadInfo(PInvoke.GetCurrentThreadId(), ref info) && (info.flags & inMenuMode) != 0;
        }

        public static Image getIcon(ImageList.ImageCollection images, string key)
        {
            var index = images.IndexOfKey(key);
            if (index < 0)
            {
                return null;
            }
            if (iconSource != images)
            {
                iconSource = images;
                icons = new Dictionary<int, Image>();
            }
            if (!icons.TryGetValue(index, out var icon))
            {
                icon = images[index];
                icons[index] = icon;
            }
            return icon;
        }
    }
}
