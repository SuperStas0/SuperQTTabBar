using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("000214F4-0000-0000-c000-000000000046")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IContextMenu2
	{
		[PreserveSig]
		int QueryContextMenu(IntPtr hMenu, int indexMenu, uint idCmdFirst, uint idCmdLast, CMF uFlags);

		[PreserveSig]
		int InvokeCommand([In] ref CMINVOKECOMMANDINFO pici);

		[PreserveSig]
		int GetCommandString(IntPtr idCmd, uint uFlags, ref int pwReserved, IntPtr commandstring, uint cch);

		[PreserveSig]
		int HandleMenuMsg(int uMsg, IntPtr wParam, IntPtr lParam);
	}
}
