using System;
using System.Collections.Generic;

namespace QTTabBarLib
{
	static class FileRenamerHelper
	{
		public static bool NamesContainExtension(IList<string> names)
		{
			int count = names.Count;
			int num = 0;
			int num2 = count / 2;
			using (IEnumerator<string> enumerator = names.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!string.IsNullOrEmpty(PathString.GetExtension(enumerator.Current)) && ++num > num2)
					{
						return true;
					}
				}
			}
			return false;
		}
	}
}
