using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("000214E4-0000-0000-c000-000000000046")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IContextMenu
	{
		[PreserveSig]
		int QueryContextMenu(IntPtr hMenu, int indexMenu, uint idCmdFirst, uint idCmdLast, CMF uFlags);

		[PreserveSig]
		unsafe int InvokeCommand(void* pici);

		[PreserveSig]
		int GetCommandString(IntPtr idCmd, uint uFlags, ref int pwReserved, IntPtr commandstring, uint cch);
	}
}
