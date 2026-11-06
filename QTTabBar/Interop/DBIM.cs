using System;

namespace QTTabBarLib.Interop
{
	[Flags]
	public enum DBIM
	{
		MINSIZE = 1,
		MAXSIZE = 2,
		INTEGRAL = 4,
		ACTUAL = 8,
		TITLE = 16,
		MODEFLAGS = 32,
		BKCOLOR = 64
	}
}
