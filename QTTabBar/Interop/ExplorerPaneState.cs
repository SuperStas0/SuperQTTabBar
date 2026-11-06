using System;

namespace QTTabBarLib.Interop
{
	enum ExplorerPaneState
	{
		DoNotCare,
		DefaultOn,
		DefaultOff,
		StateMask = 65535,
		InitialState,
		Force = 131072
	}
}
