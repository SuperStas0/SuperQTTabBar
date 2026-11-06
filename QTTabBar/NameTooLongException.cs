using System;

namespace QTTabBarLib
{
	sealed class NameTooLongException : Exception
	{
		public NameTooLongException() : base("Name is too long.")
		{
		}
	}
}
