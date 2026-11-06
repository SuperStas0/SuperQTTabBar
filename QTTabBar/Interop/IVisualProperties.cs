using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("e693cf68-d967-4112-8763-99172aee5e5a")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IVisualProperties
	{
		[PreserveSig]
		int SetWatermark(IntPtr hbmp, VPWATERMARKFLAGS vpwf);

		[PreserveSig]
		int SetColor(VPCOLORFLAGS vpcf, int cr);

		[PreserveSig]
		int GetColor(VPCOLORFLAGS vpcf, out int pcr);

		[PreserveSig]
		int SetItemHeight(int cyItemInPixels);

		[PreserveSig]
		int GetItemHeight(out int cyItemInPixels);

		[PreserveSig]
		int SetFont(IntPtr plf, [MarshalAs(UnmanagedType.Bool)] bool bRedraw);

		[PreserveSig]
		int GetFont(out IntPtr plf);

		[PreserveSig]
		int SetTheme([MarshalAs(UnmanagedType.LPWStr)] string pszSubAppName, [MarshalAs(UnmanagedType.LPWStr)] string pszSubIdList);
	}
}
