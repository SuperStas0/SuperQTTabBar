using System;
using System.Runtime.InteropServices;

namespace QTTabBarLib.Interop
{
	struct WTS_THUMBNAILID
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		public byte[] rgbKey;
	}
}
