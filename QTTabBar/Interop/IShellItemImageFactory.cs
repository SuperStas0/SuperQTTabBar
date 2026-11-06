using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("bcc18b79-ba16-442f-80c4-8a59c30c463b")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IShellItemImageFactory
	{
		[PreserveSig]
		int GetImage(Size size, SIIGBF flags, out IntPtr phbm);
	}
}
