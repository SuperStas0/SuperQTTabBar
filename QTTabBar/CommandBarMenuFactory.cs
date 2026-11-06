using System;
using System.Collections.Generic;

namespace QTTabBarLib
{
	sealed class CommandBarMenuFactory : PopupMenuFactory
	{
		public CommandBarMenuFactory(CommandBarType barType, IList<PopupMenuNode> nodes = null)
		{
			this.popupMenu = new CommandBarPopupMenu(barType, nodes);
		}

		public override PopupMenu Create()
		{
			return this.popupMenu;
		}

		CommandBarPopupMenu popupMenu;
	}
}
