using System;

namespace QTTabBarLib
{
	[Flags]
	enum BuiltinButtonRefreshes
	{
		TravelBack = 1,
		TravelForward = 2,
		CloseLeft = 4,
		CloseRight = 8,
		CloseAllButActive = 16,
		CloseActive = 32,
		Topmost = 64,
		DisableGoUpOneLevel = 128,
		CloseWindow = 256,
		ActiveView = 512,
		NoTabBar = 1024,
		TravelButtons = 3,
		TabCloseButtons = 60,
		CloseButtons = 316
	}
}
