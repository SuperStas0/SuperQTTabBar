using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("dfd3b6b5-c10c-4be9-85f6-a66969f402f6")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IExplorerBrowser
	{
		[PreserveSig]
		int Initialize(IntPtr hwndParent, [In] ref RECT prc, [In] ref FOLDERSETTINGS pfs);

		[PreserveSig]
		int Destroy();

		[PreserveSig]
		int SetRect(IntPtr phdwp, RECT rcBrowser);

		[PreserveSig]
		int SetPropertyBag([MarshalAs(UnmanagedType.LPWStr)] [In] string pszPropertyBag);

		[PreserveSig]
		int SetEmptyText([MarshalAs(UnmanagedType.LPWStr)] [In] string pszEmptyText);

		[PreserveSig]
		int SetFolderSettings([In] ref FOLDERSETTINGS pfs);

		[PreserveSig]
		int Advise(IntPtr psbe, out int pdwCookie);

		[PreserveSig]
		int Unadvise(int dwCookie);

		[PreserveSig]
		int SetOptions(EXPLORER_BROWSER_OPTIONS dwFlag);

		[PreserveSig]
		int GetOptions(out EXPLORER_BROWSER_OPTIONS pdwFlag);

		[PreserveSig]
		int BrowseToIDList(IntPtr pidlRltv, int uFlags);

		[PreserveSig]
		int BrowseToObject([MarshalAs(UnmanagedType.IUnknown)] object punk, int uFlags);

		[PreserveSig]
		int FillFromObject([MarshalAs(UnmanagedType.IUnknown)] object punk, int dwFlags);

		[PreserveSig]
		int RemoveAll();

		[PreserveSig]
		int GetCurrentView([MarshalAs(UnmanagedType.LPStruct)] [In] Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppv);
	}
}
