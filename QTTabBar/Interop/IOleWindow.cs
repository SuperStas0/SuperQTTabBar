using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("00000114-0000-0000-C000-000000000046")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IOleWindow
	{
		[PreserveSig]
		int GetWindow(out IntPtr phwnd);

		[PreserveSig]
		int ContextSensitiveHelp([MarshalAs(UnmanagedType.Bool)] bool fEnterMode);
	}
}
