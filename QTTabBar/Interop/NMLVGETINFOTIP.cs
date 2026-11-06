using System;

namespace QTTabBarLib.Interop
{
	struct NMLVGETINFOTIP
	{
		public NMHDR hdr;

		public int dwFlags;

		public IntPtr pszText;

		public int cchTextMax;

		public int iItem;

		public int iSubItem;

		public IntPtr lParam;
	}
}
