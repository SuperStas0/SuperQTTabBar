using System;

namespace QTTabBarLib.Interop
{
	[Flags]
	enum LVIS
	{
		FOCUSED = 1,
		SELECTED = 2,
		CUT = 4,
		DROPHILITED = 8,
		GLOW = 16,
		ACTIVATING = 32,
		ALL = -1
	}
}
