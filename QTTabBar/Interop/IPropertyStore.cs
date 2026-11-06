using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("886d8eeb-8cf2-4446-8d02-cdba1dbdcf99")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IPropertyStore
	{
		[PreserveSig]
		int GetCount(out int cProps);

		[PreserveSig]
		int GetAt(int iProp, out PROPERTYKEY pkey);

		[PreserveSig]
		int GetValue([In] ref PROPERTYKEY key, out PROPVARIANT pv);

		[PreserveSig]
		int SetValue([In] ref PROPERTYKEY key, [In] ref PROPVARIANT propvar);

		[PreserveSig]
		int Commit();
	}
}
