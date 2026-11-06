using System;

namespace QTTabBarLib.Interop
{
	[Flags]
	enum SND
	{
		SYNC = 0,
		ASYNC = 1,
		NODEFAULT = 2,
		MEMORY = 4,
		LOOP = 8,
		NOSTOP = 16,
		ALIAS = 65536,
		ALIAS_ID = 1114112,
		FILENAME = 131072,
		RESOURCE = 262148,
		APPLICATION = 128,
		SENTRY = 524288,
		RING = 1048576,
		SYSTEM = 2097152
	}
}
