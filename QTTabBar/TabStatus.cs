using System;

namespace QTTabBarLib
{
	[Flags]
	enum TabStatus
	{
		None = 0,
		Created = 1,
		SelectionPending = 2,
		Cloned = 4,
		Loaded = 16,
		GoneBack = 48,
		GoneForward = 80,
		RemovePending = 256,
		Dropped = 512
	}
}
