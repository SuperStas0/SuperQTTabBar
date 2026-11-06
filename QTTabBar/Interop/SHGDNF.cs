using System;

namespace QTTabBarLib.Interop
{
	[Flags]
	enum SHGDNF
	{
		NORMAL = 0,
		INFOLDER = 1,
		FOREDITING = 4096,
		FORADDRESSBAR = 16384,
		FORPARSING = 32768
	}
}
