using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("cde725b0-ccc9-4519-917e-325d72fab4ce")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IFolderView
	{
		[PreserveSig]
		int GetCurrentViewMode(ref FOLDERVIEWMODE pViewMode);

		[PreserveSig]
		int SetCurrentViewMode(FOLDERVIEWMODE ViewMode);

		[PreserveSig]
		int GetFolder([MarshalAs(UnmanagedType.LPStruct)] [In] Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppv);

		[PreserveSig]
		int Item(int iItemIndex, out IntPtr ppidl);

		[PreserveSig]
		int ItemCount(SVGIO uFlags, out int pcItems);

		[PreserveSig]
		int Items(SVGIO uFlags, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppv);

		[PreserveSig]
		int GetSelectionMarkedItem(out int piItem);

		[PreserveSig]
		int GetFocusedItem(out int piItem);

		[PreserveSig]
		int GetItemPosition(IntPtr pidl, out POINT ppt);

		[PreserveSig]
		int GetSpacing(ref POINT ppt);

		[PreserveSig]
		int GetDefaultSpacing(out POINT ppt);

		[PreserveSig]
		int GetAutoArrange();

		[PreserveSig]
		int SelectItem(int iItem, SVSIF dwFlags);

		[PreserveSig]
		int SelectAndPositionItems(int cidl, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] IntPtr[] apidl, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] POINT[] apt, int dwFlags);
	}
}
