using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("6d5140c1-7436-11ce-8034-00aa006009fa")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface _IServiceProvider
	{
		[PreserveSig]
		int QueryService([MarshalAs(UnmanagedType.LPStruct)] [In] Guid guidService, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppvObject);
	}
}
