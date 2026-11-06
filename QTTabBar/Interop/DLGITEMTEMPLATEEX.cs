using System;
using System.Runtime.InteropServices;

namespace QTTabBarLib.Interop
{
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	struct DLGITEMTEMPLATEEX
	{
		public uint helpID;

		public uint exStyle;

		public uint style;

		public short x;

		public short y;

		public short cx;

		public short cy;

		public uint id;
	}
}
