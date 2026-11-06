using System;

namespace QTTabBarLib
{
	sealed class RegularExpressionException : Exception
	{
		public RegularExpressionException(string pattern)
		{
			this.Pattern = this.Pattern;
		}

		public string Pattern { get; set; }
	}
}
