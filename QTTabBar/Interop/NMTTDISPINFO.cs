using System;
using System.Runtime.InteropServices;

namespace QTTabBarLib.Interop
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	struct NMTTDISPINFO
	{
		public NMHDR hdr;

		public IntPtr lpszText;

		public unsafe fixed char szText[80];

		public IntPtr hinst;

		public int uFlags;

		public IntPtr lParam;
	}
}