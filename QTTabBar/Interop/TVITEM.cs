using System;

namespace QTTabBarLib.Interop
{
	struct TVITEM
	{
		public int mask;

		public IntPtr hItem;

		public int state;

		public int stateMask;

		public IntPtr pszText;

		public int cchTextMax;

		public int iImage;

		public int iSelectedImage;

		public int cChildren;

		public IntPtr lParam;
	}
}
