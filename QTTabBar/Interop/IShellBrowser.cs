using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("000214E2-0000-0000-C000-000000000046")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IShellBrowser
	{
		[PreserveSig]
		int GetWindow(out IntPtr phwnd);

		[PreserveSig]
		int ContextSensitiveHelp([MarshalAs(UnmanagedType.Bool)] bool fEnterMode);

		[PreserveSig]
		int InsertMenusSB(IntPtr hmenuShared, [MarshalAs(UnmanagedType.LPArray, SizeConst = 6)] [In] [Out] int[] lpMenuWidths);

		[PreserveSig]
		int SetMenuSB(IntPtr hmenuShared, IntPtr holemenuRes, IntPtr hwndActiveObject);

		[PreserveSig]
		int RemoveMenusSB(IntPtr hmenuShared);

		[PreserveSig]
		int SetStatusTextSB([MarshalAs(UnmanagedType.LPWStr)] string pszStatusText);

		[PreserveSig]
		int EnableModelessSB([MarshalAs(UnmanagedType.Bool)] bool fEnable);

		[PreserveSig]
		int TranslateAcceleratorSB([In] ref MSG pmsg, short wID);

		[PreserveSig]
		int BrowseObject(IntPtr pidl, SBSP wFlags);

		[PreserveSig]
		int GetViewStateStream(int grfMode, out object ppStrm);

		[PreserveSig]
		int GetControlWindow(uint id, out IntPtr phwnd);

		[PreserveSig]
		int SendControlMsg(uint id, uint uMsg, IntPtr wParam, IntPtr lParam, out IntPtr pret);

		[PreserveSig]
		int QueryActiveShellView(out IShellView ppshv);

		[PreserveSig]
		int OnViewWindowActive(IShellView pshv);

		[PreserveSig]
		int SetToolbarItems(IntPtr lpButtons, uint nButtons, uint uFlags);
	}
}
