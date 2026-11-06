using System;
using System.Runtime.InteropServices;

namespace QTTabBarLib.Interop
{
	[StructLayout(LayoutKind.Explicit, Size = 260)]
	struct STRRETinternal
	{
		[FieldOffset(0)]
		public IntPtr pOleStr;

		[FieldOffset(0)]
		public IntPtr pStr;

		[FieldOffset(0)]
		public uint uOffset;

		[FieldOffset(0)]
		public IntPtr cStr;
	}
}
