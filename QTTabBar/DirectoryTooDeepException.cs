using System;

namespace QTTabBarLib
{
	sealed class DirectoryTooDeepException : Exception
	{
		public DirectoryTooDeepException() : base("Directory is too deep.")
		{
		}
	}
}
