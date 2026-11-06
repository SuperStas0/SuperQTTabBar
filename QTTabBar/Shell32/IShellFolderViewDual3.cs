using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32
{
	[CompilerGenerated]
	[Guid("29EC8E6C-46D3-411F-BAAA-611A6C9CAC66")]
	[TypeIdentifier]
	[ComImport]
	public interface IShellFolderViewDual3 : IShellFolderViewDual2
	{
		void _VtblGap1_14();

		[DispId(1610874882)]
		uint FolderFlags { [DispId(1610874882)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874882)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		void _VtblGap2_4();

		[DispId(1610874888)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FilterView([MarshalAs(UnmanagedType.BStr)] [In] string bstrFilterText);
	}
}
