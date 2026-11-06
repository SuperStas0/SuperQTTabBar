using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("83E07D0D-0C5F-4163-BF1A-60B274051E40")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IDragSourceHelper2
	{
		[PreserveSig]
		int InitializeFromBitmap(ref SHDRAGIMAGE pshdi, IDataObject pDataObject);

		[PreserveSig]
		int InitializeFromWindow(IntPtr hwnd, ref Point ppt, IDataObject pDataObject);

		[PreserveSig]
		int SetFlags(int dwFlags);
	}
}
