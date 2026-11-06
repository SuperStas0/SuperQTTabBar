using System;

namespace QTTabBarLib
{
	[Flags]
	enum TabLayoutChanges
	{
		None = 0,
		ActivePosition = 1,
		Count = 2,
		ActiveHistory = 4,
		TabText = 8,
		TabLock = 16
	}
}
