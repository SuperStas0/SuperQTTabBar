using System;

namespace QTTabBarLib
{
	sealed class BrowserBusyException : Exception
	{
		public BrowserBusyException() : base("The explorer is busy. Try to add a 'Sleep' command before this call in your script.")
		{
		}
	}
}
