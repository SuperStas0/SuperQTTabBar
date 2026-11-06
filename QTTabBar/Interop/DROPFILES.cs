using System;
using System.Drawing;
using System.Runtime.InteropServices;

namespace QTTabBarLib.Interop
{
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	struct DROPFILES
	{
		public int pFiles;

		public Point pt;

		public bool fNC;

		public bool fWide;
	}
}
