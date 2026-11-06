using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("7f73be3f-fb79-493c-a6c7-7ee14e245841")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IInitializeWithItem
	{
		[PreserveSig]
		int Initialize([MarshalAs(UnmanagedType.IUnknown)] object psi, int grfMode);
	}
}
