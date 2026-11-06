using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("00021500-0000-0000-c000-000000000046")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IQueryInfo
	{
		[PreserveSig]
		int GetInfoTip(int dwFlags, [MarshalAs(UnmanagedType.LPWStr)] out string ppwszTip);

		[PreserveSig]
		int GetInfoFlags(out int pdwFlags);
	}
}
