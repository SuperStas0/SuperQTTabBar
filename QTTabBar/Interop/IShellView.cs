using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("000214E3-0000-0000-C000-000000000046")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IShellView
	{
		[PreserveSig]
		int GetWindow(out IntPtr phwnd);

		[PreserveSig]
		int ContextSensitiveHelp([MarshalAs(UnmanagedType.Bool)] bool fEnterMode);

		[PreserveSig]
		int TranslateAccelerator([In] ref MSG pmsg);

		[PreserveSig]
		int EnableModeless([MarshalAs(UnmanagedType.Bool)] bool fEnable);

		[PreserveSig]
		int UIActivate(uint uState);

		[PreserveSig]
		int Refresh();

		[PreserveSig]
		int CreateViewWindow(IShellView psvPrevious, [In] ref FOLDERSETTINGS lpfs, IShellBrowser psb, [In] ref RECT prcView, out IntPtr phWnd);

		[PreserveSig]
		int DestroyViewWindow();

		[PreserveSig]
		int GetCurrentInfo(ref FOLDERSETTINGS lpfs);

		[PreserveSig]
		int AddPropertySheetPages(int dwReserved, IntPtr pfn, IntPtr lparam);

		[PreserveSig]
		int SaveViewState();

		[PreserveSig]
		int SelectItem(IntPtr pidlItem, SVSIF uFlags);

		[PreserveSig]
		int GetItemObject(SVGIO uItem, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppv);
	}
}
