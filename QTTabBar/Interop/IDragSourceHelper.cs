using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("DE5BF786-477A-11D2-839D-00C04FD918D0")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IDragSourceHelper
	{
		[PreserveSig]
		int InitializeFromBitmap(ref SHDRAGIMAGE pshdi, IDataObject pDataObject);

		[PreserveSig]
		int InitializeFromWindow(IntPtr hwnd, ref Point ppt, IDataObject pDataObject);
	}
}
