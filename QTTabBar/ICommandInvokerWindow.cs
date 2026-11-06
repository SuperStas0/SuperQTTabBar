using System;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	interface ICommandInvokerWindow
	{
		bool InvokeCommand(CommandInfo info);

		CustomViewBase GetView(TargetView targetView);

		IntPtr CommandWindowHandle { get; }
	}
}
