using System;
using System.Runtime.InteropServices;

namespace QTTabBarLib.Interop
{
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	struct NMLVKEYDOWN
	{
		public NMHDR hdr;

		public short wVKey;

		public uint flags;
	}
}
