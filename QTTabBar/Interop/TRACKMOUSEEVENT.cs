using System;

namespace QTTabBarLib.Interop
{
	struct TRACKMOUSEEVENT
	{
		public int cbSize;

		public int dwFlags;

		public IntPtr hwndTrack;

		public uint dwHoverTime;
	}
}
