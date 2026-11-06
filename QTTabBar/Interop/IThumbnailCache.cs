using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("F676C15D-596A-4ce2-8234-33996F445DB1")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IThumbnailCache
	{
		[PreserveSig]
		int GetThumbnail(IShellItem pShellItem, uint cxyRequestedThumbSize, uint flags, out ISharedBitmap ppvThumb, ref uint pOutFlags, ref WTS_THUMBNAILID pThumbnailID);

		[PreserveSig]
		int GetThumbnailByID(WTS_THUMBNAILID thumbnailID, uint cxyRequestedThumbSize, out ISharedBitmap ppvThumb, ref uint pOutFlags);
	}
}
