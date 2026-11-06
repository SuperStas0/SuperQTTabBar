using System;

namespace QTTabBarLib.Interop
{
	struct LVHITTESTINFO
	{
		public POINT pt;

		public uint flags;

		public int iItem;

		public int iSubItem;

		public int iGroup;
	}
}
