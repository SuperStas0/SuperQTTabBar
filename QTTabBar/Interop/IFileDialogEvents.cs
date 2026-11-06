using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("973510db-7d7f-452b-8975-74a85828d354")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IFileDialogEvents
	{
		[PreserveSig]
		int OnFileOk(IFileOpenDialog pfd);

		[PreserveSig]
		int OnFolderChanging(IFileOpenDialog pfd, IShellItem psiFolder);

		[PreserveSig]
		int OnFolderChange(IFileOpenDialog pfd);

		[PreserveSig]
		int OnSelectionChange(IFileOpenDialog pfd);

		[PreserveSig]
		int OnShareViolation(IFileOpenDialog pfd, IShellItem psi, out FDE_SHAREVIOLATION_RESPONSE pResponse);

		[PreserveSig]
		int OnTypeChange(IFileOpenDialog pfd);

		[PreserveSig]
		int OnOverwrite(IFileOpenDialog pfd, IShellItem psi, out FDE_OVERWRITE_RESPONSE pResponse);
	}
}
