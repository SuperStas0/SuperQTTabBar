using System;

namespace QTTabBarLib
{
	[Flags]
	enum CommandBarSyncGenres
	{
		None = 0,
		Config = 1,
		Items = 2,
		Images = 4,
		Plugins = 8,
		All = 7
	}
}
