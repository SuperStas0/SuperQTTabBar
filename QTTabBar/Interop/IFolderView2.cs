using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("1af3a467-214f-4298-908e-06b03e0b39f9")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IFolderView2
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

		[PreserveSig]
		int SetGroupBy([In] ref PROPERTYKEY key, [MarshalAs(UnmanagedType.Bool)] bool fAscending);

		[PreserveSig]
		int GetGroupBy(out PROPERTYKEY pkey, [MarshalAs(UnmanagedType.Bool)] out bool pfAscending);

		[Obsolete]
		[PreserveSig]
		int SetViewProperty(IntPtr pidl, [In] ref PROPERTYKEY propkey, [In] ref PROPVARIANT propvar);

		[Obsolete]
		[PreserveSig]
		int GetViewProperty(IntPtr pidl, [In] ref PROPERTYKEY propkey, out PROPVARIANT ppropvar);

		[Obsolete]
		[PreserveSig]
		int SetTileViewProperties(IntPtr pidl, [MarshalAs(UnmanagedType.LPWStr)] string pszPropList);

		[Obsolete]
		[PreserveSig]
		int SetExtendedTileViewProperties(IntPtr pidl, [MarshalAs(UnmanagedType.LPWStr)] string pszPropList);

		[PreserveSig]
		int SetText(int iType, [MarshalAs(UnmanagedType.LPWStr)] string pwszText);

		[PreserveSig]
		int SetCurrentFolderFlags(FOLDERFLAGS dwMask, FOLDERFLAGS dwFlags);

		[PreserveSig]
		int GetCurrentFolderFlags(out FOLDERFLAGS pdwFlags);

		[PreserveSig]
		int GetSortColumnCount(out int pcColumns);

		[PreserveSig]
		unsafe int SetSortColumns(SORTCOLUMN* rgSortColumns, int cColumns);

		[PreserveSig]
		unsafe int GetSortColumns(SORTCOLUMN* rgSortColumns, int cColumns);

		[PreserveSig]
		int GetItem(int iItem, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppv);

		[PreserveSig]
		int GetVisibleItem(int iStart, [MarshalAs(UnmanagedType.Bool)] bool fPrevious, out int piItem);

		[PreserveSig]
		int GetSelectedItem(int iStart, out int piItem);

		[PreserveSig]
		int GetSelection([MarshalAs(UnmanagedType.Bool)] bool fNoneImpliesFolder, out IShellItemArray ppsia);

		[PreserveSig]
		int GetSelectionState(IntPtr pidl, out SVSIF pdwFlags);

		[PreserveSig]
		int InvokeVerbOnSelection([MarshalAs(UnmanagedType.LPWStr)] string pszVerb);

		[PreserveSig]
		int SetViewModeAndIconSize(FOLDERVIEWMODE uViewMode, int iImageSize);

		[PreserveSig]
		int GetViewModeAndIconSize(out FOLDERVIEWMODE puViewMode, out int piImageSize);

		[PreserveSig]
		int SetGroupSubsetCount(uint cVisibleRows);

		[PreserveSig]
		int GetGroupSubsetCount(out uint pcVisibleRows);

		[PreserveSig]
		int SetRedraw([MarshalAs(UnmanagedType.Bool)] bool fRedrawOn);

		[PreserveSig]
		int IsMoveInSameFolder();

		[PreserveSig]
		int DoRename();
	}
}
