using System;

namespace QTTabBarLib
{
	[Flags]
	enum FolderViewColorEnabledConditions
	{
		Disabled = 0,
		Type = 1,
		View = 2,
		Index = 4,
		Location = 8,
		ZeroMeansAll = 2147483646,
		All = 2147483647
	}
}
