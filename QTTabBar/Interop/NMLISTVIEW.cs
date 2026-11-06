using System;

namespace QTTabBarLib.Interop
{
	struct NMLISTVIEW
	{
		public NMHDR hdr;

		public int iItem;

		public int iSubItem;

		public LVIS uNewState;

		public LVIS uOldState;

		public int uChanged;

		public POINT ptAction;

		public IntPtr lParam;
	}
}
