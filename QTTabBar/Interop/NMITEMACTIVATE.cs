using System;

namespace QTTabBarLib.Interop
{
	struct NMITEMACTIVATE
	{
		public NMHDR hdr;

		public int iItem;

		public int iSubItem;

		public int uNewState;

		public int uOldState;

		public int uChanged;

		public POINT ptAction;

		public IntPtr lParam;

		public int uKeyFlags;
	}
}
