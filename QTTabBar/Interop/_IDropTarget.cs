using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Security;
using System.Windows.Forms;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("00000122-0000-0000-C000-000000000046")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface _IDropTarget
	{
		[PreserveSig]
		int OleDragEnter(System.Runtime.InteropServices.ComTypes.IDataObject pDataObj, int grfKeyState, POINT pt, ref DragDropEffects pdwEffect);

		[PreserveSig]
		int OleDragOver(int grfKeyState, POINT pt, ref DragDropEffects pdwEffect);

		[PreserveSig]
		int OleDragLeave();

		[PreserveSig]
		int OleDrop(System.Runtime.InteropServices.ComTypes.IDataObject pDataObj, int grfKeyState, POINT pt, ref DragDropEffects pdwEffect);
	}
}
