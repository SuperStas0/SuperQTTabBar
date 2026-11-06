using System;

namespace QTTabBarLib
{
	[Flags]
	enum ScriptingFileOperations
	{
		RenameCollision = 0,
		IgnoreReadOnly = 0,
		NoOpForIfCollision = 1,
		ConfirmCollision = 1,
		NoOpForReadOnly = 2,
		PreserveExtension = 4
	}
}
