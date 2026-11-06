using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("091162a4-bc96-411f-aae8-c5122cd03363")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface ISharedBitmap
	{
		[PreserveSig]
		int GetSharedBitmap(out IntPtr phbm);

		[PreserveSig]
		int GetSize(out Size pSize);

		[PreserveSig]
		int GetFormat(out uint pat);

		[PreserveSig]
		int InitializeBitmap(IntPtr hbm, uint wtsAT);

		[PreserveSig]
		int Detach(out IntPtr phbm);
	}
}
