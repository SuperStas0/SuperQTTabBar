using System;
using System.Runtime.InteropServices;

namespace QTTabBarLib.Interop
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	struct LVITEM
	{
		public uint mask;

		public int iItem;

		public int iSubItem;

		public LVIS state;

		public LVIS stateMask;

		public IntPtr pszText;

		public int cchTextMax;

		public int iImage;

		public IntPtr lParam;

		public int iIndent;

		public int iGroupId;

		public uint cColumns;

		public IntPtr puColumns;

		public IntPtr piColFmt;

		public int iGroup;
	}
}
