using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("d8ec27bb-3f3b-4042-b10a-4acfd924d453")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IColumnManager
	{
		[PreserveSig]
		unsafe int SetColumnInfo(PROPERTYKEY* propkey, ref CM_COLUMNINFO pcmci);

		[PreserveSig]
		unsafe int GetColumnInfo(PROPERTYKEY* propkey, ref CM_COLUMNINFO pcmci);

		[PreserveSig]
		int GetColumnCount(CM_ENUM_FLAGS dwFlags, out int puCount);

		[PreserveSig]
		unsafe int GetColumns(CM_ENUM_FLAGS dwFlags, PROPERTYKEY* rgkeyOrder, int cColumns);

		[PreserveSig]
		unsafe int SetColumns(PROPERTYKEY* rgkeyOrder, int cVisible);
	}
}
