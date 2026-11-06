using System;

namespace QTTabBarLib
{
	[Flags]
	enum ScriptingTextFileModes
	{
		Default = 0,
		SingleLine = 1,
		Overwrite = 2,
		EnsureNew = 4,
		NoCreate = 8,
		NoBOM = 16,
		Silent = 32
	}
}
