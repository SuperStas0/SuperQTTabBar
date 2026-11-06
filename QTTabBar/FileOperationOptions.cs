using System;

namespace QTTabBarLib
{
	[Flags]
	enum FileOperationOptions
	{
		Normal = 0,
		Nuke = 1,
		Silent = 2,
		CopyCreationTime = 16,
		NoCopyCreationTime = 32,
		PlaySound = 64,
		NoPlaySound = 128,
		Verify = 256,
		NoVerify = 512
	}
}
