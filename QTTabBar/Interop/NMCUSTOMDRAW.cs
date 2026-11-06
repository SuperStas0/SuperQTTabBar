using System;

namespace QTTabBarLib.Interop
{
	struct NMCUSTOMDRAW
	{
		public NMHDR hdr;

		public int dwDrawStage;

		public IntPtr hdc;

		public RECT rc;

		public IntPtr dwItemSpec;

		public CDIS uItemState;

		public IntPtr lItemlParam;
	}
}
