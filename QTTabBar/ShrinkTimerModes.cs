using System;

namespace QTTabBarLib
{
	[Flags]
	enum ShrinkTimerModes
	{
		None = 0,
		Horizontal = 1,
		Vertical = 2,
		Bottom = 4,
		All = 7
	}
}
