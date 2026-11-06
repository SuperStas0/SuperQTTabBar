using System;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	delegate void ThreadMessageEventHandler(ref MSG msg, ref bool handled);
}
