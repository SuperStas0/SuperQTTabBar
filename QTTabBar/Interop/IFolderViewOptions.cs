using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("3cc974d2-b302-4d36-ad3e-06d93f695d3f")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IFolderViewOptions
	{
		[PreserveSig]
		int SetFolderViewOptions(FOLDERVIEWOPTIONS fvoMask, FOLDERVIEWOPTIONS fvoFlags);

		[PreserveSig]
		int GetFolderViewOptions(out FOLDERVIEWOPTIONS pfvoFlags);
	}
}
