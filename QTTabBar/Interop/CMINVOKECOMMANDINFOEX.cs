using System;

namespace QTTabBarLib.Interop
{
	public struct CMINVOKECOMMANDINFOEX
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

		public IntPtr lpTitle;

		public IntPtr lpVerbW;

		public IntPtr lpParametersW;

		public IntPtr lpDirectoryW;

		public IntPtr lpTitleW;

		public POINT ptInvoke;
	}
}
