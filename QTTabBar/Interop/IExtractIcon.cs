using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("000214fa-0000-0000-c000-000000000046")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IExtractIcon
	{
		[PreserveSig]
		int GetIconLocation(int uFlags, [MarshalAs(UnmanagedType.LPWStr)] [Out] StringBuilder pszIconFile, int cchMax, out int piIndex, out int pwFlags);

		[PreserveSig]
		int Extract([MarshalAs(UnmanagedType.LPWStr)] string pszFile, int nIconIndex, out IntPtr phiconLarge, out IntPtr phiconSmall, uint nIconSize);
	}
}
