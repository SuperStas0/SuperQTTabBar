using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("68284faa-6a48-11d0-8c78-00c04fd918b4")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IInputObject
	{
		[PreserveSig]
		unsafe int UIActivateIO([MarshalAs(UnmanagedType.Bool)] bool fActivate, [In] MSG* msg);

		[PreserveSig]
		int HasFocusIO();

		[PreserveSig]
		int TranslateAcceleratorIO([In] ref MSG msg);
	}
}
