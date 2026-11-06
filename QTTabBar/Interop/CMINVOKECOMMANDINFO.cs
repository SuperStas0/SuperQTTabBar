using System;

namespace QTTabBarLib.Interop
{
	public struct CMINVOKECOMMANDINFO
	{
		public int cbSize;

		public int fMask;

		public IntPtr hwnd;

		public IntPtr lpVerb;

		public IntPtr lpParameters;

		public IntPtr lpDirectory;

		public int nShow;

		public int dwHotKey;

		public IntPtr hIcon;
	}
}
