using System;
using System.Runtime.InteropServices;

namespace QTTabBarLib.Interop
{
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	struct DLGTEMPLATEEX
	{
		public ushort dlgVer;

		public ushort signature;

		public uint helpID;

		public uint exStyle;

		public uint style;

		public ushort cDlgItems;

		public short x;

		public short y;

		public short cx;

		public short cy;
	}
}
