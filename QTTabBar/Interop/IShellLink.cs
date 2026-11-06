using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("000214F9-0000-0000-C000-000000000046")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IShellLink
	{
		[PreserveSig]
		int GetPath([MarshalAs(UnmanagedType.LPWStr)] [Out] StringBuilder pszFile, int cch, IntPtr pfd, int fFlags);

		[PreserveSig]
		int GetIDList(out IntPtr ppidl);

		[PreserveSig]
		int SetIDList(IntPtr pidl);

		[PreserveSig]
		int GetDescription([MarshalAs(UnmanagedType.LPWStr)] [Out] StringBuilder pszName, int cch);

		[PreserveSig]
		int SetDescription([MarshalAs(UnmanagedType.LPWStr)] string pszName);

		[PreserveSig]
		int GetWorkingDirectory([MarshalAs(UnmanagedType.LPWStr)] [Out] StringBuilder pszDir, int cch);

		[PreserveSig]
		int SetWorkingDirectory([MarshalAs(UnmanagedType.LPWStr)] string pszDir);

		[PreserveSig]
		int GetArguments([MarshalAs(UnmanagedType.LPWStr)] [Out] StringBuilder pszArgs, int cch);

		[PreserveSig]
		int SetArguments([MarshalAs(UnmanagedType.LPWStr)] string pszArgs);

		[PreserveSig]
		int GetHotkey(out ushort pwHotkey);

		[PreserveSig]
		int SetHotkey(ushort wHotkey);

		[PreserveSig]
		int GetShowCmd(out int piShowCmd);

		[PreserveSig]
		int SetShowCmd(int iShowCmd);

		[PreserveSig]
		int GetIconLocation([MarshalAs(UnmanagedType.LPWStr)] [Out] StringBuilder pszIconPath, int cch, out int piIcon);

		[PreserveSig]
		int SetIconLocation([MarshalAs(UnmanagedType.LPWStr)] string pszIconPath, int iIcon);

		[PreserveSig]
		int SetRelativePath([MarshalAs(UnmanagedType.LPWStr)] string pszPathRel, uint dwReserved);

		[PreserveSig]
		int Resolve(IntPtr hwnd, ShellLinkResolveFlags fFlags);

		[PreserveSig]
		int SetPath([MarshalAs(UnmanagedType.LPWStr)] string pszFile);
	}
}
