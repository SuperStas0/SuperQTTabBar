using System;

namespace QTTabBarLib
{
	interface IDpiAwareObject
	{
		void NotifyDpiChanged(int oldDpi, int newDpi);
	}
}
