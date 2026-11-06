using System;

namespace QTTabBarLib.Interop
{
	struct MOUSEHOOKSTRUCT
	{
		public POINT pt;

		public IntPtr hwnd;

		public uint wHitTestCode;

		public IntPtr dwExtraInfo;
	}
}
