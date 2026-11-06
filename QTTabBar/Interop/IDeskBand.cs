using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("EB0FE172-1A3A-11D0-89B3-00A0C90A90AC")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IDeskBand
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

		[PreserveSig]
		int GetBandInfo(int dwBandID, uint dwViewMode, ref DESKBANDINFO pdbi);
	}
}
