using System;
using System.Runtime.InteropServices;

namespace QTTabBarLib.Interop
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	struct CM_COLUMNINFO
	{
		public int cbSize;

		public CM_MASK dwMask;

		public int dwState;

		public int uWidth;

		public int uDefaultWidth;

		public int uIdealWidth;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
		public string wszName;
	}
}
