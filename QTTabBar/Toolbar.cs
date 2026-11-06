using System;

namespace QTTabBarLib
{
	enum Toolbar
	{
		TabBar,
		CommandBar1,
		CommandBar2,
		CommandBarVertical,
		[Obsolete]
		MenuBar,
		[Obsolete]
		StatusBar,
		BottomTabBar,
		ManagementBar,
		SecondViewBar,
		ThirdViewBar,
		[Obsolete]
		ButtonBar = 1,
		[Obsolete]
		HorizontalVersatileBar,
		[Obsolete]
		VerticalVersatileBar,
		ExtraViewBottom = 8,
		ExtraViewLeft
	}
}
