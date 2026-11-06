using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("93F2F68C-1D1B-11d3-A30E-00C04F79ABD1")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IShellFolder2
	{
		[PreserveSig]
		int ParseDisplayName(IntPtr hwnd, IBindCtx pbc, [MarshalAs(UnmanagedType.LPWStr)] string pszDisplayName, IntPtr pchEaten, out IntPtr ppidl, IntPtr pdwAttributes);

		[PreserveSig]
		int EnumObjects(IntPtr hwnd, SHCONTF grfFlags, out IEnumIDList ppenumIDList);

		[PreserveSig]
		int BindToObject(IntPtr pidl, IntPtr pbc, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppv);

		[PreserveSig]
		int BindToStorage(IntPtr pidl, IntPtr pbc, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid riid, out IntPtr ppv);

		[PreserveSig]
		int CompareIDs(IntPtr lParam, IntPtr pidl1, IntPtr pidl2);

		[PreserveSig]
		int CreateViewObject(IntPtr hwndOwner, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid riid, out IShellView ppv);

		[PreserveSig]
		int GetAttributesOf(int cidl, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] IntPtr[] apidl, ref SFGAO rgfInOut);

		[PreserveSig]
		int GetUIObjectOf(IntPtr hwndOwner, int cidl, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] [In] IntPtr[] apidl, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid riid, ref uint rgfReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppv);

		[PreserveSig]
		int GetDisplayNameOf(IntPtr pidl, SHGDNF uFlags, out STRRET pName);

		[PreserveSig]
		int SetNameOf(IntPtr hwnd, IntPtr pidl, [MarshalAs(UnmanagedType.LPWStr)] string pszName, uint uFlags, out IntPtr ppidlOut);

		[PreserveSig]
		int GetDefaultSearchGUID(out Guid pguid);

		[PreserveSig]
		int EnumSearches(out IntPtr ppenum);

		[PreserveSig]
		int GetDefaultColumn(int dwRes, out int pSort, out int pDisplay);

		[PreserveSig]
		int GetDefaultColumnState(int iColumn, out int pcsFlags);

		[PreserveSig]
		unsafe int GetDetailsEx(IntPtr pidl, ref PROPERTYKEY pscid, VARIANT* pv);

		[PreserveSig]
		unsafe int GetDetailsOf(IntPtr pidl, int iColumn, SHELLDETAILS* psd);

		[PreserveSig]
		int MapColumnToSCID(int iColumn, out PROPERTYKEY pscid);
	}
}
