using System;

namespace QTTabBarLib.Interop
{
	unsafe delegate bool EnumResNameProc(IntPtr hModule, IntPtr lpszType, IntPtr lpszName, void* lParam);
}
