using System;

namespace QTTabBarLib
{
	[Flags]
	enum BarCommandOptions
	{
		Window = 1,
		NoActivate = 2,
		Activate = 4,
		New = 8,
		IgnoreModKeys = 16,
		NoFocusView = 32,
		MousePosition = 64,
		Nuke = 128,
		Cut = 256,
		Async = 1024,
		StartUpSelection = 2048,
		OtherView = 4096,
		DoNothing = -1
	}
}
