using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("B722BCCB-4E68-101B-A2BC-00AA00404770")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IOleCommandTarget
	{
		[PreserveSig]
		int QueryStatus([MarshalAs(UnmanagedType.LPStruct)] [In] Guid pguidCmdGroup, int cCmds, IntPtr prgCmds, IntPtr pCmdText);

		[PreserveSig]
		int Exec([MarshalAs(UnmanagedType.LPStruct)] [In] Guid pguidCmdGroup, int nCmdID, int nCmdExecOpt, IntPtr pvaIn, IntPtr pvaOut);
	}
}
