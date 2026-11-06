using System;

namespace QTTabBarLib.Interop
{
	struct SORTCOLUMN
	{
		public void Reverse()
		{
			this.direction = (SORTDIRECTION)(-(int)this.direction);
		}

		public PROPERTYKEY propkey;

		public SORTDIRECTION direction;
	}
}
