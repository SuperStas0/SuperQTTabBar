using System;
using System.Runtime.InteropServices;

namespace QTTabBarLib.Interop
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	struct SHSTOCKICONINFO
	{
		public int cbSize;

		public IntPtr hIcon;

		public int iSysImageIndex;

		public int iIcon;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string szPath;
	}
}
