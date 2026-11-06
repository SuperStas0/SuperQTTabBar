using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("85075acf-231f-40ea-9610-d26b7b58f638")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IInitializeCommand
	{
		[PreserveSig]
		int Initialize([MarshalAs(UnmanagedType.LPWStr)] string pszCommandName, IntPtr ppb);
	}
}
