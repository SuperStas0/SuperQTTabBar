using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("012dd920-7b26-11d0-8ca9-00a0c92dbfe8")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IDockingWindow
	{
		[PreserveSig]
		int GetWindow(out IntPtr phwnd);

		[PreserveSig]
		int ContextSensitiveHelp([MarshalAs(UnmanagedType.Bool)] bool fEnterMode);

		[PreserveSig]
		int ShowDW([MarshalAs(UnmanagedType.Bool)] bool fShow);

		[PreserveSig]
		int CloseDW(uint dwReserved);

		[PreserveSig]
		int ResizeBorderDW([In] ref RECT prcBorder, [MarshalAs(UnmanagedType.IUnknown)] object punkToolbarSite, [MarshalAs(UnmanagedType.Bool)] bool fReserved);
	}
}
