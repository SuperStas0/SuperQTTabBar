using System;
using System.Runtime.InteropServices;

namespace QTTabBarLib.Interop
{
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	struct SHChangeNotifyEntry
	{
		public IntPtr pidl;

		public bool fRecursive;
	}
}
