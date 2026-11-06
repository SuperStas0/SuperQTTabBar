using System;

namespace QTTabBarLib.Interop
{
	struct NMLVODSTATECHANGE
	{
		public NMHDR hdr;

		public int iFrom;

		public int iTo;

		public LVIS uNewState;

		public LVIS uOldState;
	}
}
