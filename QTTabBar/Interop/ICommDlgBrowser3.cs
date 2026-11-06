using System;
using System.Runtime.InteropServices;

namespace QTTabBarLib.Interop
{
	[Guid("c8ad25a1-3294-41ee-8165-71174bd01c57")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	interface ICommDlgBrowser3
	{
		[PreserveSig]
		int OnDefaultCommand(IntPtr ppshv);

		[PreserveSig]
		int OnStateChange(IntPtr ppshv, CommDlgBrowserStateChange uChange);

		[PreserveSig]
		int IncludeObject(IntPtr ppshv, IntPtr pidl);

		[PreserveSig]
		int GetDefaultMenuText(IShellView shellView, IntPtr buffer, int bufferMaxLength);

		[PreserveSig]
		int GetViewFlags(out CommDlgBrowser2ViewFlags pdwFlags);

		[PreserveSig]
		int Notify(IntPtr pshv, int notifyType);

		[PreserveSig]
		int GetCurrentFilter(IntPtr pszFileSpec, int cchFileSpec);

		[PreserveSig]
		int OnColumnClicked(IShellView ppshv, int iColumn);

		[PreserveSig]
		int OnPreViewCreated(IShellView ppshv);
	}
}
