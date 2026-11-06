using System;

namespace QTTabBarLib
{
	[Flags]
	enum ContextmenuItemFlags
	{
		None = 0,
		RemoveThis = 1,
		OpenParent = 2,
		OpenInPlace = 4,
		Rename = 8,
		ForceRename = 16,
		SetIcon = 32,
		ResetIcon = 64,
		OpenIn2nd = 256,
		OpenIn3rd = 512,
		OpenInPriorty = 1024
	}
}
