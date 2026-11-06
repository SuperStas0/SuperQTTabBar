using System;

namespace QTTabBarLib.Interop
{
	struct KEYBDINPUT
	{
		public short wVk;

		public short wScan;

		public int dwFlags;

		public int time;

		public IntPtr dwExtraInfo;
	}
}
