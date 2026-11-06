using System;

namespace QTTabBarLib.Interop
{
	struct TVHITTESTINFO
	{
		public POINT pt;

		public int flags;

		public IntPtr hItem;
	}
}
