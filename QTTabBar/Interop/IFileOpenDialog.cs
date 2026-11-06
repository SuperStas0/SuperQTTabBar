using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("d57c7288-d4ad-4768-be02-9d969532d960")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IFileOpenDialog
	{
		[PreserveSig]
		int Show(IntPtr hwndOwner);

		[PreserveSig]
		int SetFileTypes(int cFileTypes, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] COMDLG_FILTERSPEC[] rgFilterSpec);

		[PreserveSig]
		int SetFileTypeIndex(int iFileType);

		[PreserveSig]
		int GetFileTypeIndex(out int piFileType);

		[PreserveSig]
		int Advise(IFileDialogEvents pfde, out int pdwCookie);

		[PreserveSig]
		int Unadvise(int dwCookie);

		[PreserveSig]
		int SetOptions(FILEOPENDIALOGOPTIONS fos);

		[PreserveSig]
		int GetOptions(out FILEOPENDIALOGOPTIONS pfos);

		[PreserveSig]
		int SetDefaultFolder(IShellItem psi);

		[PreserveSig]
		int SetFolder(IShellItem psi);

		[PreserveSig]
		int GetFolder(out IShellItem ppsi);

		[PreserveSig]
		int GetCurrentSelection(out IShellItem ppsi);

		[PreserveSig]
		int SetFileName([MarshalAs(UnmanagedType.LPWStr)] string pszName);

		[PreserveSig]
		int GetFileName([MarshalAs(UnmanagedType.LPWStr)] out string pszName);

		[PreserveSig]
		int SetTitle([MarshalAs(UnmanagedType.LPWStr)] string pszTitle);

		[PreserveSig]
		int SetOkButtonLabel([MarshalAs(UnmanagedType.LPWStr)] string pszText);

		[PreserveSig]
		int SetFileNameLabel([MarshalAs(UnmanagedType.LPWStr)] string pszLabel);

		[PreserveSig]
		int GetResult(out IShellItem ppsi);

		[PreserveSig]
		int AddPlace(IShellItem psi, int fdap);

		[PreserveSig]
		int SetDefaultExtension([MarshalAs(UnmanagedType.LPWStr)] string pszDefaultExtension);

		[PreserveSig]
		int Close(int hr);

		[PreserveSig]
		int SetClientGuid([MarshalAs(UnmanagedType.LPStruct)] [In] Guid guid);

		[PreserveSig]
		int ClearClientData();

		[PreserveSig]
		int SetFilter(IntPtr pFilter);

		[PreserveSig]
		int GetResults(out IShellItemArray ppenum);

		[PreserveSig]
		int GetSelectedItems(out IShellItemArray ppsai);
	}
}
