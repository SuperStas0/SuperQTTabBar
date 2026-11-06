using System;

namespace QTTabBarLib
{
	sealed class TabLayoutChnagedEventArgs : EventArgs
	{
		public TabLayoutChnagedEventArgs(TabLayoutChanges changes)
		{
			this.Changes = changes;
		}

		public TabLayoutChanges Changes { get; set; }
	}
}
