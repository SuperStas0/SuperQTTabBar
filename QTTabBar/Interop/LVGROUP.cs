using System;
using System.Runtime.InteropServices;

namespace QTTabBarLib.Interop
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	struct LVGROUP
	{
		public int cbSize;

		public int mask;

		public IntPtr pszHeader;

		public int cchHeader;

		public IntPtr pszFooter;

		public int cchFooter;

		public int iGroupId;

		public int stateMask;

		public int state;

		public int uAlign;

		public IntPtr pszSubtitle;

		public int cchSubtitle;

		public IntPtr pszTask;

		public int cchTask;

		public IntPtr pszDescriptionTop;

		public int cchDescriptionTop;

		public IntPtr pszDescriptionBottom;

		public int cchDescriptionBottom;

		public int iTitleImage;

		public int iExtendedImage;

		public int iFirstItem;

		public int cItems;

		public IntPtr pszSubsetTitle;

		public int cchSubsetTitle;
	}
}
