using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("00000109-0000-0000-C000-000000000046")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IPersistStream
	{
		[PreserveSig]
		int GetClassID(out Guid pClassID);

		[PreserveSig]
		int IsDirty();

		[PreserveSig]
		int LoadPS(IStream pStm);

		[PreserveSig]
		int SavePS(IStream pStm, [MarshalAs(UnmanagedType.Bool)] bool fClearDirty);

		[PreserveSig]
		int GetSizeMax(out ulong pcbSize);
	}
}
