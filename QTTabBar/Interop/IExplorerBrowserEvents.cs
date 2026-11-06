using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("361bbdc7-e6ee-4e13-be58-58e2240c810f")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IExplorerBrowserEvents
	{
		[PreserveSig]
		int OnNavigationPending(IntPtr pidlFolder);

		[PreserveSig]
		int OnViewCreated(IShellView psv);

		[PreserveSig]
		int OnNavigationComplete(IntPtr pidlFolder);

		[PreserveSig]
		int OnNavigationFailed(IntPtr pidlFolder);
	}
}
