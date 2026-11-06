using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("1079acfc-29bd-11d3-8e0d-00c04f6837d5")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IPersistIDList
	{
		[PreserveSig]
		int GetClassID(out Guid pClassID);

		[PreserveSig]
		int SetIDList(IntPtr pidl);

		[PreserveSig]
		int GetIDList(out IntPtr ppidl);
	}
}
