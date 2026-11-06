using System;

namespace QTTabBarLib.Interop
{
	[Flags]
	enum RDW
	{
		INVALIDATE = 1,
		INTERNALPAINT = 2,
		ERASE = 4,
		VALIDATE = 8,
		NOINTERNALPAINT = 16,
		NOERASE = 32,
		NOCHILDREN = 64,
		ALLCHILDREN = 128,
		UPDATENOW = 256,
		ERASENOW = 512,
		FRAME = 1024,
		NOFRAME = 2048
	}
}
