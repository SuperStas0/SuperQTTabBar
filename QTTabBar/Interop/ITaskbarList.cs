using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("56FDF342-FD6D-11d0-958A-006097C9A090")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface ITaskbarList
	{
		[PreserveSig]
		int HrInit();

		[PreserveSig]
		int AddTab(IntPtr hwnd);

		[PreserveSig]
		int DeleteTab(IntPtr hwnd);

		[PreserveSig]
		int ActivateTab(IntPtr hwnd);

		[PreserveSig]
		int SetActiveAlt(IntPtr hwnd);
	}
}
