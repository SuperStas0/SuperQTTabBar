using System;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
    static class LaunchFilter
    {
        static readonly Regex uriPattern = new Regex("^[A-Za-z][A-Za-z0-9+.-]+:");

        public static bool skip(ref SHELLEXECUTEINFO sei)
        {
            try
            {
                if (sei.lpFile == IntPtr.Zero || sei.lpParameters == IntPtr.Zero)
                {
                    return false;
                }
                var file = Marshal.PtrToStringUni(sei.lpFile);
                if (!string.Equals(file, "explorer.exe", StringComparison.OrdinalIgnoreCase) && !string.Equals(file, QEnvironment.ExplorerPath, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
                var argument = Marshal.PtrToStringUni(sei.lpParameters);
                if (string.IsNullOrEmpty(argument))
                {
                    return false;
                }
                argument = argument.Trim().Trim('"');
                if (!uriPattern.IsMatch(argument))
                {
                    return false;
                }
                using (var item = new ShellItem(argument))
                {
                    return !item.Available || !item.IsFolder;
                }
            }
            catch (Exception ex)
            {
                DebugUtil.AppendToCriticalExceptionLog(ex, null);
            }
            return false;
        }
    }
}
