using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("000214E8-0000-0000-C000-000000000046")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IShellExtInit
	{
		[PreserveSig]
		int Initialize(IntPtr pidlFolder, IDataObject pdtobj, IntPtr hkeyProgID);
	}
}
