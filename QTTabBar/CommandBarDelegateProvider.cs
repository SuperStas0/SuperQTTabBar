using System;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class CommandBarDelegateProvider : DelegateProvider
	{
		public CommandBarDelegateProvider(ToolStripItemClickedEventHandler[] handlers, ExplorerManager explorerManager)
		{
			this.handlers = handlers;
			this.explorerManager = explorerManager;
		}

		public override ToolStripItemClickedEventHandler DefaultEvent
		{
			get
			{
				return this.handlers[0];
			}
		}

		public Action<ToolStripItem> OnToolbarMenuItemClicked
		{
			get
			{
				return new Action<ToolStripItem>(this.explorerManager.OnToolbarMenuItemClicked);
			}
		}

		public Action<ToolStripItemCollection> OnToolbarMenuOpening
		{
			get
			{
				return new Action<ToolStripItemCollection>(this.explorerManager.OnToolbarMenuOpening);
			}
		}

		public ToolStripItemClickedEventHandler AddGroupItemClicked
		{
			get
			{
				return this.handlers[1];
			}
		}

		public ToolStripItemClickedEventHandler AddAppLauncherItemClicked
		{
			get
			{
				return this.handlers[2];
			}
		}

		ExplorerManager explorerManager;

		ToolStripItemClickedEventHandler[] handlers;
	}
}
