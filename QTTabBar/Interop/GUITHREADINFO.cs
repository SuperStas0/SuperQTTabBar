using System;

namespace QTTabBarLib.Interop
{
	struct GUITHREADINFO
	{
		public int cbSize;

		public int flags;

		public IntPtr hwndActive;

		public IntPtr hwndFocus;

		public IntPtr hwndCapture;

		public IntPtr hwndMenuOwner;

		public IntPtr hwndMoveSize;

		public IntPtr hwndCaret;

		public RECT rcCaret;
	}
}
