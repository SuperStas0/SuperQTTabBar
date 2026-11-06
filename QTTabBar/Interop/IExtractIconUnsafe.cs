using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("000214fa-0000-0000-c000-000000000046")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IExtractIconUnsafe
	{
		[PreserveSig]
		unsafe int GetIconLocation(int uFlags, char* pszIconFile, int cchMax, out int piIndex, out int pwFlags);

		[PreserveSig]
		unsafe int Extract([MarshalAs(UnmanagedType.LPWStr)] string pszFile, int nIconIndex, IntPtr* phiconLarge, IntPtr* phiconSmall, uint nIconSize);
	}
}
