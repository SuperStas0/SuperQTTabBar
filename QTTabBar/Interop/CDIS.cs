using System;

namespace QTTabBarLib.Interop
{
	[Flags]
	enum CDIS
	{
		SELECTED = 1,
		GRAYED = 2,
		DISABLED = 4,
		CHECKED = 8,
		FOCUS = 16,
		DEFAULT = 32,
		HOT = 64,
		MARKED = 128,
		INDETERMINATE = 256,
		SHOWKEYBOARDCUES = 512,
		NEARHOT = 1024,
		OTHERSIDEHOT = 2048,
		DROPHILITED = 4096
	}
}
