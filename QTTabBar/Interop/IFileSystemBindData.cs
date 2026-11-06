using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("01E18D10-4D8B-11d2-855D-006008059367")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IFileSystemBindData
	{
		[PreserveSig]
		int SetFindData([In] ref WIN32_FIND_DATA pfd);

		[PreserveSig]
		int GetFindData(out WIN32_FIND_DATA pfd);
	}
}
