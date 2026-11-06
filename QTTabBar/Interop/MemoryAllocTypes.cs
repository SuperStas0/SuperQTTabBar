using System;

namespace QTTabBarLib.Interop
{
	[Flags]
	enum MemoryAllocTypes
	{
		MEM_COMMIT = 4096,
		MEM_RESERVE = 8192,
		MEM_RESET = 524288,
		MEM_LARGE_PAGES = 536870912,
		MEM_PHYSICAL = 4194304,
		MEM_TOP_DOWN = 1048576
	}
}
