using System;

namespace QTTabBarLib
{
	[Flags]
	enum ViewSynchronizationLevel
	{
		None = 0,
		Scroll = 1,
		Navigation = 2,
		All = -1
	}
}
