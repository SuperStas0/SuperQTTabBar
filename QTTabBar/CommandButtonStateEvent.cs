using System;

namespace QTTabBarLib
{
	[Flags]
	enum CommandButtonStateEvent
	{
		AlwaysEnabled = 0,
		NoSelection = 1,
		Selection = 2,
		NoBackHistory = 4,
		NoForwardHistory = 8,
		FileSystem = 16,
		NotFileSystem = 32
	}
}
