using System;

namespace QTTabBarLib
{
	[Flags]
	enum ConfigExportParts
	{
		None = 0,
		Config = 1,
		Group = 2,
		AppLauncher = 4,
		Plugins = 8,
		ButtonBar = 16,
		VersatileBar = 32,
		CommandBar = 64,
		Events = 128,
		All = 65535
	}
}
