using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace QTTabBarLib.Interop
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	struct NMTTDISPINFO
	{
		public NMHDR hdr;

		public IntPtr lpszText;

		[FixedBuffer(typeof(char), 80)]
		public NMTTDISPINFO.<szText>e__FixedBuffer szText;

		public IntPtr hinst;

		public int uFlags;

		public IntPtr lParam;

		[CompilerGenerated]
		[UnsafeValueType]
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Size = 160)]
		public struct <szText>e__FixedBuffer
		{
			public char FixedElementField;
		}
	}
}
