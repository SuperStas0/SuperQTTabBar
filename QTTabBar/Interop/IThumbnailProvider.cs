using System;
using System.Runtime.InteropServices;

namespace QTTabBarLib.Interop
{
	[Guid("e357fccd-a995-4576-b01f-234630154e96")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	interface IThumbnailProvider
	{
		[PreserveSig]
		int GetThumbnail(int cx, out IntPtr phbmp, out int pdwAlpha);
	}
}
