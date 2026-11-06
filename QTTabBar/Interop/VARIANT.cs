using System;
using System.Runtime.InteropServices;

namespace QTTabBarLib.Interop
{
	[StructLayout(LayoutKind.Explicit)]
	struct VARIANT
	{
		[FieldOffset(0)]
		public short vt;

		[FieldOffset(8)]
		public long lValue;

		[FieldOffset(8)]
		public double dValue;

		[FieldOffset(12)]
		IntPtr pDummy;
	}
}
