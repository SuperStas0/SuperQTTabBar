using System;
using System.Collections.Generic;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class ModifiedDateComparer : IComparer<QMenuItem>
	{
		public ModifiedDateComparer(bool fDescending)
		{
			this.Descending = fDescending;
		}

		public int Compare(QMenuItem x, QMenuItem y)
		{
			int num = DateTime.Compare(x.ModifiedDate, y.ModifiedDate);
			if (num == 0)
			{
				return PInvoke.StrCmpLogicalW(x.Text, y.Text);
			}
			if (!this.Descending)
			{
				return -num;
			}
			return num;
		}

		public bool Descending { get; set; }
	}
}
