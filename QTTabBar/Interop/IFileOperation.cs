using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("947aab5f-0a5c-4c13-b4d6-4bf7836fc9f8")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IFileOperation
	{
		[PreserveSig]
		int Advise(IFileOperationProgressSink pfops, out int pdwCookie);

		[PreserveSig]
		int Unadvise(int dwCookie);

		[PreserveSig]
		int SetOperationFlags(int dwOperationFlags);

		[PreserveSig]
		int SetProgressMessage(IntPtr pszMessage);

		[PreserveSig]
		int SetProgressDialog(IntPtr popd);

		[PreserveSig]
		int SetProperties(IntPtr pproparray);

		[PreserveSig]
		int SetOwnerWindow(IntPtr hwndOwner);

		[PreserveSig]
		int ApplyPropertiesToItem(IShellItem psiItem);

		[PreserveSig]
		int ApplyPropertiesToItems([MarshalAs(UnmanagedType.IUnknown)] object punkItems);

		[PreserveSig]
		int RenameItem(IShellItem psiItem, [MarshalAs(UnmanagedType.LPWStr)] string pszNewName, IFileOperationProgressSink pfopsItem);

		[PreserveSig]
		int RenameItems([MarshalAs(UnmanagedType.IUnknown)] object pUnkItems, [MarshalAs(UnmanagedType.LPWStr)] string pszNewName);

		[PreserveSig]
		int MoveItem(IShellItem psiItem, IShellItem psiDestinationFolder, [MarshalAs(UnmanagedType.LPWStr)] string pszNewName, IFileOperationProgressSink pfopsItem);

		[PreserveSig]
		int MoveItems([MarshalAs(UnmanagedType.IUnknown)] object punkItems, IShellItem psiDestinationFolder);

		[PreserveSig]
		int CopyItem(IShellItem psiItem, IShellItem psiDestinationFolder, [MarshalAs(UnmanagedType.LPWStr)] string pszCopyName, IFileOperationProgressSink pfopsItem);

		[PreserveSig]
		int CopyItems([MarshalAs(UnmanagedType.IUnknown)] object punkItems, IShellItem psiDestinationFolder);

		[PreserveSig]
		int DeleteItem(IShellItem psiItem, IFileOperationProgressSink pfopsItem);

		[PreserveSig]
		int DeleteItems([MarshalAs(UnmanagedType.IUnknown)] object punkItems);

		[PreserveSig]
		int NewItem(IShellItem psiDestinationFolder, int dwFileAttributes, [MarshalAs(UnmanagedType.LPWStr)] string pszName, [MarshalAs(UnmanagedType.LPWStr)] string pszTemplateName, IFileOperationProgressSink pfopsItem);

		[PreserveSig]
		int PerformOperations();

		[PreserveSig]
		int GetAnyOperationsAborted([MarshalAs(UnmanagedType.Bool)] out bool pfAnyOperationsAborted);
	}
}
