using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32
{
	[CompilerGenerated]
	[InterfaceType(2)]
	[Guid("62112AA2-EBE4-11CF-A5FB-0020AFE7292D")]
	[TypeIdentifier]
	[ComImport]
	public interface DShellFolderViewEvents
	{
		[DispId(200)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SelectionChanged();

		[DispId(201)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void EnumDone();

		void _VtblGap1_2();

		[DispId(204)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		bool BeginDrag();
	}
}
