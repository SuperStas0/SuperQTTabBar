using System;

namespace QTTabBarLib.Interop
{
	struct SORTCOLUMN
	{
		public void Reverse()
		{
			this.direction *= SORTDIRECTION.DESCENDING;
		}

		public PROPERTYKEY propkey;

		public SORTDIRECTION direction;
	}
}
