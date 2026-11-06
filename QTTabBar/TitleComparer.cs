using System;
using System.Collections.Generic;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class TitleComparer : IComparer<QMenuItem>
	{
		public int Compare(QMenuItem x, QMenuItem y)
		{
			return PInvoke.StrCmpLogicalW(x.Text, y.Text);
		}
	}
}
