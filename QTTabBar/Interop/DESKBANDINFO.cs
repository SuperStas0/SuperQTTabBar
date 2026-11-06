using System;
using System.Drawing;
using System.Runtime.InteropServices;

namespace QTTabBarLib.Interop
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct DESKBANDINFO
	{
		public DBIM dwMask;

		public Point ptMinSize;

		public Point ptMaxSize;

		public Point ptIntegral;

		public Point ptActual;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public char[] wszTitle;

		public DBIMF dwModeFlags;

		public int crBkgnd;
	}
}
