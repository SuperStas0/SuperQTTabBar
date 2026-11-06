using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("b63ea76d-1f85-456f-a19c-48159efa858b")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IShellItemArray
	{
		[PreserveSig]
		int BindToHandler(IntPtr pbc, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid bhid, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppvOut);

		[PreserveSig]
		int GetPropertyStore(int flags, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppv);

		[PreserveSig]
		int GetPropertyDescriptionList(ref PROPERTYKEY keyType, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppv);

		[PreserveSig]
		int GetAttributes(SIATTRIBFLAGS AttribFlags, SFGAO sfgaoMask, out SFGAO psfgaoAttribs);

		[PreserveSig]
		int GetCount(out int pdwNumItems);

		[PreserveSig]
		int GetItemAt(int dwIndex, out IShellItem ppsi);

		[PreserveSig]
		int EnumItems(out IntPtr ppenumShellItems);
	}
}
