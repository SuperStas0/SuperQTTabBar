using System;

namespace QTTabBarLib.Interop
{
	struct CWPSTRUCT
	{
		public IntPtr lParam;

		public IntPtr wParam;

		public int message;

		public IntPtr hwnd;
	}
}
