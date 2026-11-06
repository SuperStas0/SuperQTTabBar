using System;

namespace QTTabBarLib.Interop
{
	struct NMREBARCHILDSIZE
	{
		public NMHDR hdr;

		public int uBand;

		public int wID;

		public RECT rcChild;

		public RECT rcBand;
	}
}
