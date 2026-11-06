using System;
using System.Runtime.InteropServices;

namespace QTTabBarLib.Interop
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 8)]
	struct BROWSEINFO
	{
		public IntPtr hwndOwner;

		public IntPtr pidlRoot;

		public IntPtr pszDisplayName;

		public IntPtr lpszTitle;

		public BrowseInfoFlags ulFlags;

		public IntPtr lpfn;

		public IntPtr lParam;

		public int iImage;
	}
}
