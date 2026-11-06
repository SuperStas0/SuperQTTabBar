using System;
using System.Collections.Generic;

namespace QTTabBarLib
{
	sealed class PopupMenuNode
	{
		public PopupMenuNode(PopupMenuCommand popupMenuCommand)
		{
			this.PopupMenuCommand = popupMenuCommand;
		}

		public PopupMenuNode(string subMenuText, string subStatuText = null)
		{
			this.DisplayText = subMenuText;
			this.StatusText = subStatuText;
			this.PopupMenuCommand = PopupMenuCommand.SubMenu;
			this.SubItems = new List<PopupMenuNode>();
		}

		public PopupMenuCommand PopupMenuCommand { get; set; }

		public IList<PopupMenuNode> SubItems { get; set; }

		public string DisplayText { get; set; }

		public string StatusText { get; set; }
	}
}
