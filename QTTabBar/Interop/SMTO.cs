using System;

namespace QTTabBarLib.Interop
{
	[Flags]
	enum SMTO
	{
		NORMAL = 0,
		BLOCK = 1,
		ABORTIFHUNG = 2,
		NOTIMEOUTIFNOTHUNG = 8,
		ERRORONEXIT = 32
	}
}
