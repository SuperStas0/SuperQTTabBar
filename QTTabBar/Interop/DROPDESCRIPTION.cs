using System;
using System.Runtime.InteropServices;

namespace QTTabBarLib.Interop
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Size = 1044)]
	struct DROPDESCRIPTION
	{
		public DROPIMAGETYPE type;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string szMessage;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string szInsert;
	}
}
