using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("43826d1e-e718-42ee-bc55-a1e261c37bfe")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IShellItem
	{
		[PreserveSig]
		int BindToHandler(IntPtr pbc, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid bhid, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppvOut);

		[PreserveSig]
		int GetParent(out IShellItem ppsi);

		[PreserveSig]
		int GetDisplayName(int sigdnName, [MarshalAs(UnmanagedType.LPWStr)] out string ppszName);

		[PreserveSig]
		int GetAttributes(SFGAO sfgaoMask, out SFGAO psfgaoAttribs);

		[PreserveSig]
		int Compare(IShellItem psi, int hint, out int piOrder);
	}
}
