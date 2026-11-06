using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("FC4801A3-2BA9-11CF-A229-00AA003D7352")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IObjectWithSite
	{
		[PreserveSig]
		int SetSite([MarshalAs(UnmanagedType.IUnknown)] object pUnkSite);

		[PreserveSig]
		int GetSite([MarshalAs(UnmanagedType.LPStruct)] [In] Guid riid, out IntPtr ppvSite);
	}
}
