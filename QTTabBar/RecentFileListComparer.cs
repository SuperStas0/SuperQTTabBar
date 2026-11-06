using System;
using System.Collections.Generic;

namespace QTTabBarLib
{
	sealed class RecentFileListComparer : EqualityComparer<string[]>
	{
		RecentFileListComparer()
		{
		}

		public override bool Equals(string[] x, string[] y)
		{
			if (x != null && y != null && x.Length == y.Length)
			{
				for (int i = 0; i < x.Length; i++)
				{
					if (i != 3 && i != 4 && !string.Equals(x[i], y[i], StringComparison.OrdinalIgnoreCase))
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}

		public override int GetHashCode(string[] obj)
		{
			return obj.GetHashCode();
		}

		public static RecentFileListComparer CaseInsensitiveComparer
		{
			get
			{
				if (RecentFileListComparer.rflc == null)
				{
					RecentFileListComparer.rflc = new RecentFileListComparer();
				}
				return RecentFileListComparer.rflc;
			}
		}

		static RecentFileListComparer rflc;
	}
}
