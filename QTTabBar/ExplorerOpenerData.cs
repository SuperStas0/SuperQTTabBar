using System;
using System.Collections.Generic;

namespace QTTabBarLib
{
	sealed class ExplorerOpenerData
	{
		public IList<ItemIDList> IDLs;

		public IList<GroupItemInfo> Groups;

		public int ActiveIndex;

		public int ActiveGroupIndex;

		public int ActiveGroupItemIndex;
	}
}
