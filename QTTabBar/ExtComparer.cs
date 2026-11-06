using System;
using System.Collections.Generic;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class ExtComparer : IComparer<QMenuItem>
	{
		public int Compare(QMenuItem x, QMenuItem y)
		{
			if (x.Extension.Length == 0)
			{
				if (y.Extension.Length == 0)
				{
					return PInvoke.StrCmpLogicalW(x.Name, y.Name);
				}
				return 1;
			}
			else
			{
				if (y.Extension.Length == 0)
				{
					return -1;
				}
				int num = string.Compare(x.Extension, y.Extension);
				if (num == 0)
				{
					return PInvoke.StrCmpLogicalW(ExtComparer.GetFileNameWithoutExtension(x.Name), ExtComparer.GetFileNameWithoutExtension(y.Name));
				}
				return num;
			}
		}

		static string GetFileNameWithoutExtension(string path)
		{
			int num = path.LastIndexOf('.');
			if (num == -1)
			{
				return path;
			}
			return path.Substring(0, num);
		}
	}
}
