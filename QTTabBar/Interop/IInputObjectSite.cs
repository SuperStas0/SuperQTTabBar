using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("f1db8392-7331-11d0-8c99-00a0c92dbfe8")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	public interface IInputObjectSite
	{
		[PreserveSig]
		int OnFocusChangeIS([MarshalAs(UnmanagedType.IUnknown)] object punkObj, [MarshalAs(UnmanagedType.Bool)] bool fSetFocus);
	}
}
