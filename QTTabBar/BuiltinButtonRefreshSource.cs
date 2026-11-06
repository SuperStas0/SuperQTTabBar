using System;

namespace QTTabBarLib
{
	[Flags]
	enum BuiltinButtonRefreshSource
	{
		None = 0,
		Default = 1,
		Second = 2,
		Third = 4,
		All = 7
	}
}
