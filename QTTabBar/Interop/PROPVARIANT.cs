using System;
using System.Runtime.InteropServices;

namespace QTTabBarLib.Interop
{
	[StructLayout(LayoutKind.Explicit)]
	struct PROPVARIANT
	{
		[FieldOffset(0)]
		public short vt;

		[FieldOffset(8)]
		public IntPtr pwszVal;

		[FieldOffset(8)]
		public int intVal;

		[FieldOffset(12)]
		IntPtr pDummy;
	}
}
