using System;
using System.Collections.Generic;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class ShellFileNameComparer : IComparer<object>
	{
		public int Compare(object x, object y)
		{
			if (x == null || x.ToString().Length == 0)
			{
				if (y == null || y.ToString().Length == 0)
				{
					return 0;
				}
				return -1;
			}
			else
			{
				if (y == null || y.ToString().Length == 0)
				{
					return 1;
				}
				return PInvoke.StrCmpLogicalW(x.ToString(), y.ToString());
			}
		}
	}
}
