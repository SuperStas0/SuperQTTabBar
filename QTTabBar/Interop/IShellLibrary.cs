using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("11a66efa-382e-451a-9234-1e0e12ef3085")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IShellLibrary
	{
		[PreserveSig]
		int LoadLibraryFromItem(IShellItem psiLibrary, int grfMode);

		[PreserveSig]
		int LoadLibraryFromKnownFolder([MarshalAs(UnmanagedType.LPStruct)] [In] Guid kfidLibrary, int grfMode);

		[PreserveSig]
		int AddFolder(IShellItem psiLocation);

		[PreserveSig]
		int RemoveFolder(IShellItem psiLocation);

		[PreserveSig]
		int GetFolders(LIBRARYFOLDERFILTER lff, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppv);

		[PreserveSig]
		int ResolveFolder(IShellItem psiFolderToResolve, int dwTimeout, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppv);

		[PreserveSig]
		int GetDefaultSaveFolder(DEFAULTSAVEFOLDERTYPE dsft, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppv);

		[PreserveSig]
		int SetDefaultSaveFolder(DEFAULTSAVEFOLDERTYPE dsft, IShellItem psi);

		[PreserveSig]
		int GetOptions(out LIBRARYOPTIONFLAGS plofOptions);

		[PreserveSig]
		int SetOptions(LIBRARYOPTIONFLAGS lofMask, LIBRARYOPTIONFLAGS lofOptions);

		[PreserveSig]
		int GetFolderType([MarshalAs(UnmanagedType.LPStruct)] out Guid pftid);

		[PreserveSig]
		int SetFolderType([MarshalAs(UnmanagedType.LPStruct)] [In] Guid ftid);

		[PreserveSig]
		int GetIcon([MarshalAs(UnmanagedType.LPWStr)] out string ppszIcon);

		[PreserveSig]
		int SetIcon([MarshalAs(UnmanagedType.LPWStr)] string pszIcon);

		[PreserveSig]
		int Commit();

		[PreserveSig]
		int Save(IShellItem psiFolderToSaveIn, [MarshalAs(UnmanagedType.LPWStr)] [In] string pszLibraryName, LIBRARYSAVEFLAGS lsf, out IShellItem ppsiSavedTo);

		[PreserveSig]
		int SaveInKnownFolder([MarshalAs(UnmanagedType.LPStruct)] [In] Guid kfidToSaveIn, [MarshalAs(UnmanagedType.LPWStr)] string pszLibraryName, LIBRARYSAVEFLAGS lsf, out IShellItem ppsiSavedTo);
	}
}
