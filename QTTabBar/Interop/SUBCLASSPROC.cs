using System;

namespace QTTabBarLib.Interop
{
	delegate IntPtr SUBCLASSPROC(IntPtr hWnd, int uMsg, IntPtr wParam, IntPtr lParam, IntPtr uIdSubclass, IntPtr dwRefData);
}
