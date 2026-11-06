using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Security;
using System.Windows.Forms;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("4657278B-411B-11D2-839A-00C04FD918D0")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IDropTargetHelper
	{
		[PreserveSig]
		int DragEnter(IntPtr hwndTarget, System.Runtime.InteropServices.ComTypes.IDataObject pDataObject, [In] ref POINT ppt, DragDropEffects dwEffect);

		[PreserveSig]
		int DragLeave();

		[PreserveSig]
		int DragOver([In] ref POINT ppt, DragDropEffects dwEffect);

		[PreserveSig]
		int Drop(System.Runtime.InteropServices.ComTypes.IDataObject pDataObject, [In] ref POINT ppt, DragDropEffects dwEffect);

		[PreserveSig]
		int Show([MarshalAs(UnmanagedType.Bool)] bool fShow);
	}
}
