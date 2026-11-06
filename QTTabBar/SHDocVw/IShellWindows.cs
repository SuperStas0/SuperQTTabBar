using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SHDocVw
{
	[CompilerGenerated]
	[DefaultMember("Item")]
	[Guid("85CB6900-4D95-11CF-960C-0080C7F4EE85")]
	[TypeIdentifier]
	[ComImport]
	public interface IShellWindows : IEnumerable
	{
		void _VtblGap1_1();

		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Item([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object index);

		void _VtblGap2_6();

		[DispId(1610743816)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object FindWindowSW([MarshalAs(UnmanagedType.Struct)] [In] ref object pvarloc, [MarshalAs(UnmanagedType.Struct)] [In] ref object pvarlocRoot, [In] int swClass, out int pHWND, [In] int swfwOptions);
	}
}
