using System;
using System.Runtime.InteropServices;

namespace QTTabBarLib
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	struct CommandOptionItemInfo
	{
		public int type;

		public int commandID;

		public int id;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string pluginID;
	}
}
