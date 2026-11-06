using System;
using System.Runtime.InteropServices;

namespace QTTabBarLib.Interop
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct SHELLEXECUTEINFO
	{
		public int cbSize;

		public SEEMASK fMask;

		public IntPtr hwnd;

		public IntPtr lpVerb;

		public IntPtr lpFile;

		public IntPtr lpParameters;

		public IntPtr lpDirectory;

		public SHOWWINDOW nShow;

		public IntPtr hInstApp;

		public IntPtr lpIDList;

		public IntPtr lpClass;

		public IntPtr hkeyClass;

		public int dwHotKey;

		public IntPtr hIconhMonitor;

		public IntPtr hProcess;
	}
}
