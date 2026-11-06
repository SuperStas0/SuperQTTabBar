using System;

namespace QTTabBarLib
{
	[Flags]
	enum ScriptingDialogOptions
	{
		Multiple = 1,
		NoCheckFileExists = 2,
		NoCheckPathExists = 4,
		NoOverwirtePrompt = 8,
		NoShowNewFolderButton = 16
	}
}
