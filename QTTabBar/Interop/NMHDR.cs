using System;

namespace QTTabBarLib.Interop
{
	struct NMHDR
	{
		public IntPtr hwndFrom;

		public IntPtr idFrom;

		public int code;
	}
}
