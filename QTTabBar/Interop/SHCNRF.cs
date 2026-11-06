using System;

namespace QTTabBarLib.Interop
{
	[Flags]
	enum SHCNRF
	{
		InterruptLevel = 1,
		ShellLevel = 2,
		RecursiveInterrupt = 4096,
		NewDelivery = 32768
	}
}
