using System;

namespace QTTabBarLib
{
	[Flags]
	enum DebugOutputRestriction : uint
	{
		Dpi = 1U,
		Window = 2U,
		No = 4294967295U
	}
}
