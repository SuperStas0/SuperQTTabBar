using System;

namespace QTTabBarLib
{
	sealed class NavigationFailedEventArgs : EventArgs
	{
		public ShellItem ShellItem { get; set; }

		public int HResult { get; set; }

		public string Path { get; set; }
	}
}
