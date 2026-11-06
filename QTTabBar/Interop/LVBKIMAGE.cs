using System;
using System.Runtime.InteropServices;

namespace QTTabBarLib.Interop
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	struct LVBKIMAGE
	{
		public int ulFlags;

		public IntPtr hbm;

		public IntPtr pszImage;

		public int cchImageMax;

		public int xOffsetPercent;

		public int yOffsetPercent;
	}
}
